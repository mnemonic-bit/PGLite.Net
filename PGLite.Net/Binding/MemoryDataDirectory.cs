using System.Formats.Tar;
using System.IO.Compression;

namespace PGLiteNet.Binding;

internal sealed class MemoryDataDirectory(string root)
{
    internal sealed class Node(bool directory)
    {
        public MemoryStream? Data { get; } = directory ? null : new();
        public DateTimeOffset Modified { get; set; } = DateTimeOffset.UtcNow;
    }

    private readonly Dictionary<string, Node> _nodes = new(StringComparer.Ordinal);

    public Node? Find(string path) => _nodes.GetValueOrDefault(path);
    public IEnumerable<string> Entries(string path) => _nodes.Keys.Where(p => p != root && Parent(p) == path);
    public void Add(string path, bool directory) => _nodes.Add(path, new(directory));
    public void Remove(string path) => _nodes.Remove(path);

    public void Rename(string oldPath, string newPath)
    {
        foreach (var path in _nodes.Keys.Where(p => p == oldPath || p.StartsWith(oldPath + "/", StringComparison.Ordinal)).ToArray())
        {
            _nodes.Remove(path, out var node);
            _nodes.Add(newPath + path[oldPath.Length..], node!);
        }
    }

    public Stream Open(string path, FileAccess access) => new OpenFile(_nodes[path], access);

    private static string Parent(string path) => path[..path.LastIndexOf('/')];

    public void Load(string path)
    {
        FileStream file;
        try
        {
            file = OperatingSystem.IsWindows()
                ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete)
                : File.OpenRead(path);
        }
        catch (FileNotFoundException) { return; }
        catch (DirectoryNotFoundException) { return; }

        using (file)
        {
            var gzip = file.ReadByte() == 0x1f && file.ReadByte() == 0x8b;
            file.Position = 0;
            using var decompressed = gzip ? new GZipStream(file, CompressionMode.Decompress) : null;
            using var reader = new TarReader(decompressed ?? (Stream)file);
            Add(root, directory: true);
            while (reader.GetNextEntry() is { } entry)
            {
                var parts = entry.Name.TrimStart('/').Split('/', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Any(p => p == ".." || p.IndexOfAny(['\\', ':', '\0']) >= 0))
                    throw new InvalidDataException($"Invalid PGlite archive path: {entry.Name}");
                var name = root + "/" + string.Join('/', parts.Where(p => p != "."));
                if (name == root + "/") name = root;
                if (entry.EntryType is TarEntryType.Directory)
                {
                    EnsureDirectory(name);
                    continue;
                }
                if (entry.EntryType is not (TarEntryType.RegularFile or TarEntryType.V7RegularFile) || name == root)
                    throw new InvalidDataException($"Unsupported PGlite archive entry: {entry.Name}");
                if (name == root + "/postmaster.pid") continue;
                EnsureDirectory(Parent(name));
                if (_nodes.ContainsKey(name))
                    throw new InvalidDataException($"Duplicate PGlite archive entry: {entry.Name}");
                var node = new Node(directory: false) { Modified = entry.ModificationTime };
                entry.DataStream?.CopyTo(node.Data!);
                _nodes.Add(name, node);
            }
            if (Find(root + "/PG_VERSION")?.Data is null)
                throw new InvalidDataException("The PGlite archive does not contain PG_VERSION.");
        }
    }

    private void EnsureDirectory(string path)
    {
        if (_nodes.TryGetValue(path, out var node))
        {
            if (node.Data is not null) throw new InvalidDataException($"Expected a PGlite archive directory at {path}.");
            return;
        }
        EnsureDirectory(Parent(path));
        Add(path, directory: true);
    }

    public void Save(string path)
    {
        var parent = Path.GetDirectoryName(path)!;
        var temporaryPath = Path.Combine(parent, $".pglite-{Guid.NewGuid():N}.tmp");
        using var file = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        try
        {
            using (var gzip = new GZipStream(file, CompressionLevel.Fastest, leaveOpen: true))
            using (var writer = new TarWriter(gzip, TarEntryFormat.Ustar))
            {
                foreach (var (name, node) in _nodes)
                {
                    if (name == root || name == root + "/postmaster.pid") continue;
                    var entry = new UstarTarEntry(node.Data is null ? TarEntryType.Directory : TarEntryType.RegularFile,
                        name[(root.Length + 1)..]) { ModificationTime = node.Modified };
                    using var contents = node.Data is null ? null : new OpenFile(node, FileAccess.Read);
                    if (contents is not null) entry.DataStream = contents;
                    writer.WriteEntry(entry);
                }
            }
            file.Flush(flushToDisk: true);
            file.Dispose();
            if (OperatingSystem.IsWindows()) WindowsArchiveReplace.Replace(temporaryPath, path);
            else File.Move(temporaryPath, path, overwrite: true);
            HostDirectorySync.Flush(parent);
        }
        finally
        {
            file.Dispose();
            File.Delete(temporaryPath);
        }
    }

    private sealed class OpenFile(Node node, FileAccess access) : Stream
    {
        private MemoryStream Data => node.Data!;

        public override bool CanRead => access != FileAccess.Write;
        public override bool CanSeek => true;
        public override bool CanWrite => access != FileAccess.Read;
        public override long Length => Data.Length;
        public override long Position { get; set; }
        public override void Flush() { }
        public override int Read(byte[] buffer, int offset, int count) => Read(buffer.AsSpan(offset, count));
        public override int Read(Span<byte> buffer)
        {
            Data.Position = Position;
            var count = Data.Read(buffer);
            Position = Data.Position;
            return count;
        }
        public override void Write(byte[] buffer, int offset, int count) => Write(buffer.AsSpan(offset, count));
        public override void Write(ReadOnlySpan<byte> buffer)
        {
            Data.Position = Position;
            Data.Write(buffer);
            Position = Data.Position;
            node.Modified = DateTimeOffset.UtcNow;
        }
        public override long Seek(long offset, SeekOrigin origin)
        {
            Data.Position = Position;
            return Position = Data.Seek(offset, origin);
        }
        public override void SetLength(long length)
        {
            Data.SetLength(length);
            Position = Math.Min(Position, length);
            node.Modified = DateTimeOffset.UtcNow;
        }
    }
}
