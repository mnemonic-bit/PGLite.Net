using System.Text.Json;
using System.Text.Json.Serialization;

namespace PGLiteNet.Binding;

internal sealed class EmscriptenVfs : IDisposable
{
    internal const string DataDirectory = "/tmp/pglite/base";
    internal const int BadFd = 8, Exists = 20, Invalid = 28, Io = 29, IsDirectory = 31,
        NoEntry = 44, NotImplemented = 52, NotDirectory = 54, NotEmpty = 55,
        NotTty = 59, Overflow = 61, IllegalSeek = 70, CrossDevice = 75, NotSocket = 57;
    internal const int CurrentDirectory = -100;
    internal const int DirectoryMode = 0x4000, RegularMode = 0x8000,
        CharacterMode = 0x2000, LinkMode = 0xa000, PipeMode = 0x1000;

    internal sealed class Error(int errno) : Exception
    {
        public int Errno { get; } = errno;
    }

    internal sealed class Descriptor(string path, int flags, int type, Stream? stream = null)
    {
        public string Path { get; set; } = path;
        public int Flags { get; set; } = flags;
        public int Type { get; } = type;
        public Stream? Stream { get; } = stream;
        public int References { get; set; } = 1;
        public long DirectoryPosition { get; set; }
        public string[]? Entries { get; set; }
    }

    internal record FileStat(int Mode, int Inode, long Size, DateTimeOffset Access, DateTimeOffset Modification, DateTimeOffset Change);

    private sealed record Manifest(
        [property: JsonPropertyName("files")] Entry[] Files,
        [property: JsonPropertyName("remote_package_size")] int Size);
    private sealed record Entry(
        [property: JsonPropertyName("filename")] string Path,
        [property: JsonPropertyName("start")] int Start,
        [property: JsonPropertyName("end")] int End);

    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("pglite-");
    private readonly string? _diskData;
    private readonly FileStream? _diskLock;
    private readonly MemoryDataDirectory? _memoryData;
    private readonly Dictionary<int, Descriptor> _descriptors = [];
    private readonly Dictionary<string, string> _links = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _permissions = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _inodes = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Func<Stream>> _devices = new(StringComparer.Ordinal)
    {
        ["/dev/null"] = () => Stream.Null,
        ["/dev/random"] = () => new RandomDevice(),
        ["/dev/urandom"] = () => new RandomDevice(),
    };
    private readonly MemoryStream _diagnostics = new();
    public string WorkingDirectory { get; private set; } = "/";
    public string Diagnostics => System.Text.Encoding.UTF8.GetString(_diagnostics.ToArray());

    public bool HasDatabase => FileExists(DataDirectory + "/PG_VERSION");

    public EmscriptenVfs(string data, string manifest, PGLiteStorage storage)
    {
        try
        {
            if (storage.Kind == PGLiteStorage.Mode.Disk)
            {
                var directory = CreateDiskDirectory(storage.Path!);
                _diskLock = new FileStream(Path.Combine(directory.FullName, ".pglite.lock"),
                    FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                _diskData = Path.Combine(directory.FullName, "pgdata");
                if (Directory.Exists(_diskData))
                {
                    RejectHostLinks(new DirectoryInfo(_diskData));
                    // A reused WASM instance has no live guest processes. The host lock owns PGDATA.
                    File.Delete(Path.Combine(_diskData, "postmaster.pid"));
                    _permissions[DataDirectory] = 0x1c0;
                }
            }
            else if (storage.Kind == PGLiteStorage.Mode.Hybrid)
            {
                _memoryData = new(DataDirectory);
                _memoryData.Load(storage.Path!);
                if (HasDatabase) _permissions[DataDirectory] = 0x1c0;
            }
            foreach (var directory in new[] { "/tmp", "/home/web_user", "/dev/shm/tmp", "/proc/self/fd" })
                Directory.CreateDirectory(HostPath(directory));

            _descriptors.Add(0, new("/dev/stdin", 0, CharacterMode, Stream.Null));
            _descriptors.Add(1, new("/dev/stdout", 1, CharacterMode, _diagnostics));
            _descriptors.Add(2, new("/dev/stderr", 1, CharacterMode, _diagnostics));

            var archive = File.ReadAllBytes(data);
            var entries = JsonSerializer.Deserialize<Manifest>(File.ReadAllBytes(manifest));
            if (entries is null || entries.Size != archive.Length)
                throw new InvalidDataException("Invalid PGlite filesystem bundle size.");
            var offset = 0;
            foreach (var entry in entries.Files)
            {
                if (!entry.Path.StartsWith('/') || entry.Start != offset || entry.End < offset || entry.End > archive.Length)
                    throw new InvalidDataException("Invalid PGlite filesystem bundle entry.");
                var path = HostPath(Resolve(entry.Path, followLast: false));
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                using var file = new FileStream(path, FileMode.CreateNew);
                file.Write(archive.AsSpan(offset, entry.End - offset));
                offset = entry.End;
            }
            if (offset != archive.Length)
                throw new InvalidDataException("PGlite filesystem bundle contains unlisted data.");
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    public string Resolve(string path, int dirFd = CurrentDirectory, bool followLast = true)
    {
        if (path.Length == 0) throw new Error(NoEntry);
        if (!path.StartsWith('/'))
        {
            var directory = dirFd == CurrentDirectory ? WorkingDirectory : GetDirectory(dirFd).Path;
            path = directory + "/" + path;
        }
        for (var depth = 0; depth < 40; depth++)
        {
            if (path.IndexOfAny(['\\', ':', '\0']) >= 0) throw new Error(Invalid);
            var names = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var parts = new List<string>();
            var followed = false;
            for (var i = 0; i < names.Length; i++)
            {
                var name = names[i];
                if (name == ".") continue;
                if (name == "..")
                {
                    if (parts.Count > 0) parts.RemoveAt(parts.Count - 1);
                    continue;
                }
                if (OperatingSystem.IsWindows() && (name.EndsWith('.') || name.EndsWith(' ') ||
                    name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0))
                    throw new Error(Invalid);
                var prefix = "/" + string.Join('/', parts.Append(name));
                if ((followLast || i < names.Length - 1) && _links.TryGetValue(prefix, out var target))
                {
                    path = (target.StartsWith('/') ? target : "/" + string.Join('/', parts) + "/" + target)
                        + "/" + string.Join('/', names.Skip(i + 1));
                    followed = true;
                    break;
                }
                parts.Add(name);
            }
            if (!followed) return "/" + string.Join('/', parts);
        }
        throw new Error(32);
    }

    private static bool InDataDirectory(string path) =>
        path == DataDirectory || path.StartsWith(DataDirectory + "/", StringComparison.Ordinal);

    private bool InMemory(string path) => _memoryData is not null && InDataDirectory(path);
    private bool DirectoryExists(string path) => InMemory(path)
        ? _memoryData!.Find(path) is { Data: null } : Directory.Exists(HostPath(path));
    private bool FileExists(string path) => InMemory(path)
        ? _memoryData!.Find(path) is { Data: not null } : File.Exists(HostPath(path));

    private string HostPath(string virtualPath) => _diskData is not null && InDataDirectory(virtualPath)
        ? Path.Combine(_diskData, virtualPath[DataDirectory.Length..].TrimStart('/').Replace('/', Path.DirectorySeparatorChar))
        : Path.Combine(_root.FullName, virtualPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

    private static void RejectHostLinks(FileSystemInfo entry)
    {
        if ((entry.Attributes & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("The PGLite data directory cannot contain host links.");
        if (entry is DirectoryInfo directory)
            foreach (var child in directory.EnumerateFileSystemInfos())
                RejectHostLinks(child);
    }

    private static DirectoryInfo CreateDiskDirectory(string path)
    {
        var directory = new DirectoryInfo(path);
        var parents = new Stack<string>();
        for (var candidate = directory; !candidate.Exists && candidate.Parent is { } parent; candidate = parent)
            parents.Push(parent.FullName);
        directory.Create();
        foreach (var parent in parents) HostDirectorySync.Flush(parent);
        return directory;
    }

    private void SyncDiskParent(string path)
    {
        if (_diskData is not null && InDataDirectory(path))
            HostDirectorySync.Flush(Path.GetDirectoryName(HostPath(path))!);
    }

    public Descriptor Get(int fd) => _descriptors.TryGetValue(fd, out var descriptor) ? descriptor : throw new Error(BadFd);

    private Descriptor GetDirectory(int fd)
    {
        var descriptor = Get(fd);
        return descriptor.Type == DirectoryMode ? descriptor : throw new Error(NotDirectory);
    }

    private int Add(Descriptor descriptor, int minimum = 0)
    {
        if (minimum < 0) throw new Error(Invalid);
        var fd = minimum;
        while (_descriptors.ContainsKey(fd)) fd++;
        _descriptors.Add(fd, descriptor);
        return fd;
    }

    public int Open(string path, int dirFd, int flags, int permissions)
    {
        const int create = 64, exclusive = 128, truncate = 512, append = 1024, directory = 65536, noFollow = 131072;
        path = Resolve(path, dirFd, (flags & noFollow) == 0);
        if (_links.ContainsKey(path)) throw new Error(32);
        if (_devices.TryGetValue(path, out var device)) return Add(new(path, flags, CharacterMode, device()));
        if (DirectoryExists(path))
        {
            if ((flags & (3 | create | truncate)) != 0) throw new Error(IsDirectory);
            return Add(new(path, flags, DirectoryMode));
        }
        var fileExists = FileExists(path);
        if ((flags & directory) != 0) throw new Error(fileExists ? NotDirectory : NoEntry);
        var access = (flags & 3) switch { 0 => FileAccess.Read, 1 => FileAccess.Write, 2 => FileAccess.ReadWrite, _ => throw new Error(Invalid) };
        if (!fileExists && (flags & create) == 0) throw new Error(NoEntry);
        if (fileExists && (flags & (create | exclusive)) == (create | exclusive)) throw new Error(Exists);
        Stream stream;
        if (InMemory(path))
        {
            if (!fileExists)
            {
                RequireDirectory(Parent(path));
                _memoryData!.Add(path, directory: false);
            }
            stream = _memoryData!.Open(path, access);
        }
        else
        {
            var fileMode = fileExists ? FileMode.Open : FileMode.CreateNew;
            var hostAccess = !fileExists && access == FileAccess.Read ? FileAccess.ReadWrite : access;
            var options = _diskData is not null && InDataDirectory(path) && hostAccess != FileAccess.Read
                ? FileOptions.WriteThrough : FileOptions.None;
            stream = new FileStream(HostPath(path), fileMode, hostAccess, FileShare.ReadWrite | FileShare.Delete, 1, options);
        }
        if (!fileExists) _permissions[path] = permissions & 0xfff;
        if ((flags & truncate) != 0 && stream.CanWrite) stream.SetLength(0);
        if ((flags & append) != 0) stream.Position = stream.Length;
        if (!fileExists)
        {
            try { SyncDiskParent(path); }
            catch
            {
                stream.Dispose();
                throw;
            }
        }
        return Add(new(path, flags, RegularMode, stream));
    }

    public void Close(int fd)
    {
        var descriptor = Get(fd);
        _descriptors.Remove(fd);
        if (--descriptor.References == 0 && descriptor.Stream != _diagnostics) descriptor.Stream?.Dispose();
    }

    public int Duplicate(int fd, int minimum, bool exact = false)
    {
        var descriptor = Get(fd);
        if (exact)
        {
            if (fd == minimum || minimum < 0) throw new Error(Invalid);
            if (_descriptors.ContainsKey(minimum)) Close(minimum);
        }
        var copy = Add(descriptor, minimum);
        descriptor.References++;
        return copy;
    }

    public int Read(int fd, Span<byte> buffer, long? offset)
    {
        var d = Get(fd);
        if (d.Type == DirectoryMode) throw new Error(IsDirectory);
        var stream = d.Stream!;
        if ((d.Flags & 3) == 1 || !stream.CanRead) throw new Error(BadFd);
        if (offset is null) return stream.Read(buffer);
        if (!stream.CanSeek) throw new Error(IllegalSeek);
        var position = stream.Position;
        try { stream.Position = offset.Value; return stream.Read(buffer); }
        finally { stream.Position = position; }
    }

    public void Write(int fd, ReadOnlySpan<byte> buffer, long? offset)
    {
        var d = Get(fd);
        if (d.Type == DirectoryMode) throw new Error(IsDirectory);
        var stream = d.Stream!;
        if ((d.Flags & 3) == 0 || !stream.CanWrite) throw new Error(BadFd);
        if (offset is null)
        {
            if ((d.Flags & 1024) != 0 && stream.CanSeek) stream.Position = stream.Length;
            stream.Write(buffer);
            return;
        }
        if (!stream.CanSeek) throw new Error(IllegalSeek);
        var position = stream.Position;
        try { stream.Position = offset.Value; stream.Write(buffer); }
        finally { stream.Position = position; }
    }

    public long Seek(int fd, long offset, int whence)
    {
        var d = Get(fd);
        if (whence is < 0 or > 2) throw new Error(Invalid);
        if (d.Type != DirectoryMode)
        {
            if (d.Stream?.CanSeek != true || d.Type == CharacterMode) throw new Error(IllegalSeek);
            return d.Stream.Seek(offset, (SeekOrigin)whence);
        }
        var position = offset + (whence switch { 1 => d.DirectoryPosition, 2 => Entries(fd).Length * 280L, _ => 0 });
        if (position < 0) throw new Error(Invalid);
        return d.DirectoryPosition = position;
    }

    public void Truncate(int fd, long length, bool extendOnly = false)
    {
        if (length < 0) throw new Error(Invalid);
        var d = Get(fd);
        if (d.Stream?.CanWrite != true || d.Type != RegularMode) throw new Error(Invalid);
        if (!extendOnly || d.Stream.Length < length) d.Stream.SetLength(length);
    }

    public void Sync(int fd)
    {
        var descriptor = Get(fd);
        if (descriptor.Stream is FileStream stream) stream.Flush(flushToDisk: true);
        else if (descriptor.Type == DirectoryMode && _diskData is not null && InDataDirectory(descriptor.Path))
            HostDirectorySync.Flush(HostPath(descriptor.Path));
    }

    public string[] Entries(int fd)
    {
        var descriptor = GetDirectory(fd);
        return descriptor.Entries ??= [".", "..", .. PhysicalEntries(descriptor.Path).Select(x => Path.GetFileName(x)),
            .. ((_diskData is not null || _memoryData is not null) && descriptor.Path == Parent(DataDirectory) && DirectoryExists(DataDirectory)
                ? new[] { Path.GetFileName(DataDirectory) } : []),
            .. _links.Keys.Where(x => Parent(x) == descriptor.Path).Select(x => Path.GetFileName(x))];
    }

    private IEnumerable<string> PhysicalEntries(string path) => InMemory(path)
        ? _memoryData!.Entries(path) : Directory.EnumerateFileSystemEntries(HostPath(path));

    private static string Parent(string path) => path[..Math.Max(1, path.LastIndexOf('/'))];

    public FileStat Stat(string path)
    {
        var host = HostPath(path);
        if (_links.TryGetValue(path, out var target)) return SpecialStat(path, LinkMode, target.Length);
        if (_devices.ContainsKey(path) || path is "/dev/stdin" or "/dev/stdout" or "/dev/stderr")
            return SpecialStat(path, CharacterMode);
        if (InMemory(path))
        {
            var node = _memoryData!.Find(path) ?? throw new Error(NoEntry);
            var mode = node.Data is null ? DirectoryMode | 0x1ff : RegularMode | 0x1b6;
            return new((mode & 0xf000) | _permissions.GetValueOrDefault(path, mode & 0xfff),
                Inode(path), node.Data?.Length ?? 4096, node.Modified, node.Modified, node.Modified);
        }
        FileSystemInfo info = new FileInfo(host);
        var type = RegularMode;
        if (!info.Exists)
        {
            info = new DirectoryInfo(host);
            type = DirectoryMode;
            if (!info.Exists) throw new Error(NoEntry);
        }
        return new(type | _permissions.GetValueOrDefault(path, type == DirectoryMode ? 0x1ff : 0x1b6),
            Inode(path), info is FileInfo file ? file.Length : 4096, info.LastAccessTimeUtc, info.LastWriteTimeUtc, info.CreationTimeUtc);
    }

    private int Inode(string path)
    {
        if (!_inodes.TryGetValue(path, out var id)) _inodes.Add(path, id = _inodes.Count + 1);
        return id;
    }

    private FileStat SpecialStat(string path, int type, int size = 0) =>
        new(type | 0x1ff, Inode(path), size, DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch);

    public FileStat Stat(int fd)
    {
        var d = Get(fd);
        if (d.Type is CharacterMode or PipeMode) return SpecialStat(d.Path, d.Type);
        try { return Stat(d.Path); }
        catch (Error e) when (e.Errno == NoEntry && d.Type == RegularMode)
        {
            return SpecialStat(d.Path, RegularMode) with { Size = d.Stream!.Length };
        }
    }

    public void Mkdir(string path, int mode)
    {
        if (DirectoryExists(path) || FileExists(path) || _links.ContainsKey(path)) throw new Error(Exists);
        RequireDirectory(Parent(path));
        if (InMemory(path)) _memoryData!.Add(path, directory: true);
        else Directory.CreateDirectory(HostPath(path));
        _permissions[path] = mode & 0xfff;
        SyncDiskParent(path);
    }

    public void Chdir(string path)
    {
        RequireDirectory(path);
        WorkingDirectory = path;
    }

    private void RequireDirectory(string path)
    {
        if ((Stat(path).Mode & 0xf000) != DirectoryMode) throw new Error(NotDirectory);
    }

    public void Chmod(string path, int mode)
    {
        _ = Stat(path);
        _permissions[path] = mode & 0xfff;
    }

    public void Remove(string path, bool directory)
    {
        var type = Stat(path).Mode & 0xf000;
        if (directory && type != DirectoryMode) throw new Error(NotDirectory);
        if (!directory && type == DirectoryMode) throw new Error(IsDirectory);
        if (directory)
        {
            if (PhysicalEntries(path).Any() || _links.Keys.Any(p => Parent(p) == path))
                throw new Error(NotEmpty);
            if (InMemory(path)) _memoryData!.Remove(path);
            else Directory.Delete(HostPath(path));
        }
        else if (!_links.Remove(path))
        {
            if (InMemory(path)) _memoryData!.Remove(path);
            else File.Delete(HostPath(path));
        }
        _permissions.Remove(path);
        SyncDiskParent(path);
    }

    public void Rename(string oldPath, string newPath)
    {
        var type = Stat(oldPath).Mode & 0xf000;
        if (oldPath == newPath) return;
        if ((_diskData is not null || _memoryData is not null) && InDataDirectory(oldPath) != InDataDirectory(newPath))
            throw new Error(CrossDevice);
        RequireDirectory(Parent(newPath));
        if (InMemory(oldPath))
        {
            if (FileExists(newPath) || DirectoryExists(newPath)) Remove(newPath, type == DirectoryMode);
            _memoryData!.Rename(oldPath, newPath);
        }
        else if (type == DirectoryMode)
        {
            if (Directory.Exists(HostPath(newPath))) Remove(newPath, true);
            Directory.Move(HostPath(oldPath), HostPath(newPath));
        }
        else
        {
            if (_links.Remove(oldPath, out var target))
            {
                if (_links.ContainsKey(newPath) || File.Exists(HostPath(newPath))) Remove(newPath, false);
                _links[newPath] = target;
            }
            else
            {
                File.Move(HostPath(oldPath), HostPath(newPath), overwrite: true);
                _links.Remove(newPath);
                _permissions.Remove(newPath);
            }
        }
        if (_permissions.Remove(oldPath, out var mode)) _permissions[newPath] = mode;
        foreach (var d in _descriptors.Values.Distinct())
            if (d.Path == oldPath || d.Path.StartsWith(oldPath + "/", StringComparison.Ordinal))
                d.Path = newPath + d.Path[oldPath.Length..];
        SyncDiskParent(newPath);
        if (Parent(oldPath) != Parent(newPath)) SyncDiskParent(oldPath);
    }

    public void Symlink(string path, string target)
    {
        if ((_diskData is not null || _memoryData is not null) && InDataDirectory(path)) throw new Error(NotImplemented);
        RequireDirectory(Parent(path));
        if (File.Exists(HostPath(path)) || Directory.Exists(HostPath(path)) || !_links.TryAdd(path, target))
            throw new Error(Exists);
    }

    public string Readlink(string path) => _links.TryGetValue(path, out var target) ? target : throw new Error(Invalid);

    public byte[] ReadFile(string path)
    {
        path = Resolve(path);
        return InMemory(path)
            ? _memoryData!.Find(path)?.Data?.ToArray() ?? throw new Error(NoEntry)
            : File.ReadAllBytes(HostPath(path));
    }

    public void Save(string path) => _memoryData!.Save(path);

    public (int Read, int Write) Pipe()
    {
        var pipe = new MemoryStream();
        var path = $"/pipe/{Guid.NewGuid():N}";
        return (Add(new(path, 0, PipeMode, new PipeEnd(pipe, true))), Add(new(path, 1, PipeMode, new PipeEnd(pipe, false))));
    }

    public void Dispose()
    {
        foreach (var fd in _descriptors.Keys.ToArray()) Close(fd);
        _diagnostics.Dispose();
        _diskLock?.Dispose();
        _root.Delete(recursive: true);
    }

    private sealed class RandomDevice : Stream
    {
        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override int Read(Span<byte> buffer) { System.Security.Cryptography.RandomNumberGenerator.Fill(buffer); return buffer.Length; }
        public override int Read(byte[] buffer, int offset, int count) => Read(buffer.AsSpan(offset, count));
        public override void Flush() { }
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }

    private sealed class PipeEnd(MemoryStream pipe, bool read) : Stream
    {
        public override bool CanRead => read;
        public override bool CanSeek => false;
        public override bool CanWrite => !read;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override int Read(Span<byte> buffer) => pipe.Read(buffer);
        public override int Read(byte[] buffer, int offset, int count) => Read(buffer.AsSpan(offset, count));
        public override void Write(ReadOnlySpan<byte> buffer)
        {
            var position = pipe.Position;
            pipe.Position = pipe.Length;
            pipe.Write(buffer);
            pipe.Position = position;
        }
        public override void Write(byte[] buffer, int offset, int count) => Write(buffer.AsSpan(offset, count));
        public override void Flush() { }
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
    }
}
