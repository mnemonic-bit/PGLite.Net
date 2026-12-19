using System.Diagnostics;
using System.Text;
using Wasmtime;
using static PGLiteNet.Binding.EmscriptenVfs;

namespace PGLiteNet.Binding;

internal sealed class EmscriptenSyscalls(
    Memory memory, EmscriptenVfs vfs, Func<string, ValueBox[], int> invokeInt, Action<string, ValueBox[]> invokeVoid)
{
    private static readonly string[] Environment =
    [
        "USER=web_user", "LOGNAME=web_user", "PATH=/", "PWD=/", "HOME=/home/web_user",
        "LANG=C.UTF-8", "_=/tmp/pglite/bin/postgres", "TZ=UTC",
    ];
    private readonly Stopwatch _clock = Stopwatch.StartNew();

    public void Dispatch(FunctionImport import, ReadOnlySpan<ValueBox> args, Span<ValueBox> result)
    {
        var (ns, name) = (import.ModuleName, import.Name);
        try
        {
            if (result.IsEmpty)
            {
                switch (name)
                {
                    case "_tzset_js":
                        memory.WriteInt32(args[0].AsInt32(), 0);
                        memory.WriteInt32(args[1].AsInt32(), 0);
                        WriteString(args[2].AsInt32(), "UTC+0000", 17);
                        WriteString(args[3].AsInt32(), "UTC+0000", 17);
                        return;
                    case "_localtime_js":
                    case "_gmtime_js":
                        WriteTime(args[0].AsInt64(), args[1].AsInt32(), name == "_localtime_js");
                        return;
                    default: throw new NotSupportedException($"Unknown runtime import {ns}.{name}.");
                }
            }

            if (name == "emscripten_date_now")
                result[0] = (double)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            else if (name == "emscripten_get_now")
                result[0] = _clock.Elapsed.TotalMilliseconds;
            else
                result[0] = DispatchInt(name, import.Parameters, args);
        }
        catch (Exception e) when (!result.IsEmpty && GetErrno(e) != 0)
        {
            result[0] = ns == "wasi_snapshot_preview1" ? GetErrno(e) : -GetErrno(e);
        }
    }

    private int DispatchInt(string name, IReadOnlyList<ValueKind> parameters, ReadOnlySpan<ValueBox> a)
    {
        var a0 = a.Length > 0 && parameters[0] == ValueKind.Int32 ? a[0].AsInt32() : 0;
        var a1 = a.Length > 1 && parameters[1] == ValueKind.Int32 ? a[1].AsInt32() : 0;
        var a2 = a.Length > 2 && parameters[2] == ValueKind.Int32 ? a[2].AsInt32() : 0;
        switch (name)
        {
            case "environ_sizes_get":
                memory.WriteInt32(a0, Environment.Length);
                memory.WriteInt32(a1, Environment.Sum(value => Encoding.UTF8.GetByteCount(value) + 1));
                return 0;
            case "environ_get":
                foreach (var value in Environment)
                {
                    memory.WriteInt32(a0, a1);
                    var length = Encoding.UTF8.GetByteCount(value) + 1;
                    WriteString(a1, value, length);
                    a0 += 4;
                    a1 += length;
                }
                return 0;
            case "clock_time_get":
                if (a0 is < 0 or > 3) return Invalid;
                memory.WriteInt64(a2, (a0 == 0 ? (DateTimeOffset.UtcNow - DateTimeOffset.UnixEpoch).Ticks : _clock.Elapsed.Ticks) * 100);
                return 0;
            case "fd_close":
                vfs.Close(a0);
                return 0;
            case "fd_write":
            case "fd_read":
                return VectorIo(a0, a1, a2, a[3].AsInt32(), write: name == "fd_write", offset: null);
            case "fd_pwrite":
            case "fd_pread":
                return VectorIo(a0, a1, a2, a[4].AsInt32(), write: name == "fd_pwrite", offset: a[3].AsInt64());
            case "fd_sync":
            case "__syscall_fdatasync":
                vfs.Sync(a0);
                return 0;
            case "fd_seek":
                memory.WriteInt64(a[3].AsInt32(), vfs.Seek(a0, a[1].AsInt64(), a2));
                return 0;
            case "fd_fdstat_get":
                var descriptor = vfs.Get(a0);
                memory.GetSpan(a1, 24).Clear();
                memory.WriteByte(a1, descriptor.Type switch { DirectoryMode => 3, RegularMode => 4, CharacterMode => 2, _ => 0 });
                memory.WriteInt16(a1 + 2, (short)((descriptor.Flags & 1024) == 0 ? 0 : 1));
                return 0;
            case "__syscall_openat":
                return vfs.Open(String(a1), a0, a2, a[3].AsInt32() != 0 ? memory.ReadInt32(a[3].AsInt32()) : 0);
            case "__syscall_faccessat":
                _ = vfs.Stat(vfs.Resolve(String(a1), a0, (a[3].AsInt32() & 256) == 0));
                return 0;
            case "__syscall_stat64":
            case "__syscall_lstat64":
                WriteStat(a1, vfs.Stat(vfs.Resolve(String(a0), followLast: name == "__syscall_stat64")));
                return 0;
            case "__syscall_fstat64":
                WriteStat(a1, vfs.Stat(a0));
                return 0;
            case "__syscall_newfstatat":
                WriteStat(a2, vfs.Stat(vfs.Resolve(String(a1), a0, (a[3].AsInt32() & 256) == 0)));
                return 0;
            case "__syscall_mkdirat":
                vfs.Mkdir(vfs.Resolve(String(a1), a0, false), a2);
                return 0;
            case "__syscall_chdir":
                vfs.Chdir(vfs.Resolve(String(a0)));
                return 0;
            case "__syscall_chmod":
                vfs.Chmod(vfs.Resolve(String(a0)), a1);
                return 0;
            case "__syscall_getcwd":
                var bytes = Encoding.UTF8.GetByteCount(vfs.WorkingDirectory) + 1;
                if (a1 == 0) return -Invalid;
                if (bytes > a1) return -68;
                WriteString(a0, vfs.WorkingDirectory, a1);
                return bytes;
            case "__syscall_unlinkat":
                if ((a2 & ~512) != 0) return -Invalid;
                vfs.Remove(vfs.Resolve(String(a1), a0, false), (a2 & 512) != 0);
                return 0;
            case "__syscall_rmdir":
                vfs.Remove(vfs.Resolve(String(a0), followLast: false), true);
                return 0;
            case "__syscall_renameat":
                vfs.Rename(vfs.Resolve(String(a1), a0, false), vfs.Resolve(String(a[3].AsInt32()), a2, false));
                return 0;
            case "__syscall_symlinkat":
                vfs.Symlink(vfs.Resolve(String(a2), a1, false), String(a0));
                return 0;
            case "__syscall_readlinkat":
                if (a[3].AsInt32() <= 0) return -Invalid;
                var target = Encoding.UTF8.GetBytes(vfs.Readlink(vfs.Resolve(String(a1), a0, false)));
                var count = Math.Min(a[3].AsInt32(), target.Length);
                target.AsSpan(0, count).CopyTo(memory.GetSpan(a2, count));
                return count;
            case "__syscall_ftruncate64":
                vfs.Truncate(a0, a[1].AsInt64());
                return 0;
            case "__syscall_truncate64":
                var fd = vfs.Open(String(a0), CurrentDirectory, 1, 0);
                try { vfs.Truncate(fd, a[1].AsInt64()); }
                finally { vfs.Close(fd); }
                return 0;
            case "__syscall_fallocate":
                if (a1 != 0) return -NotImplemented;
                if (a[2].AsInt64() < 0 || a[3].AsInt64() <= 0) return -Invalid;
                vfs.Truncate(a0, checked(a[2].AsInt64() + a[3].AsInt64()), extendOnly: true);
                return 0;
            case "__syscall_fadvise64":
                _ = vfs.Get(a0);
                return 0;
            case "__syscall_dup":
                return vfs.Duplicate(a0, 0);
            case "__syscall_dup3":
                if ((a2 & ~524288) != 0) return -Invalid;
                return vfs.Duplicate(a0, a1, exact: true);
            case "__syscall_fcntl64":
                return Fcntl(a0, a1, a2);
            case "__syscall_ioctl":
                _ = vfs.Get(a0);
                return -NotTty;
            case "__syscall_pipe":
                var pipe = vfs.Pipe();
                memory.WriteInt32(a0, pipe.Read);
                memory.WriteInt32(a0 + 4, pipe.Write);
                return 0;
            case "__syscall_getdents64":
                return GetDirectoryEntries(a0, a1, a2);
            case "__syscall__newselect":
                return Select(a0, a1, a2, a[3].AsInt32());
            case "_mmap_js":
                return Map(a0, a2, a[3].AsInt32(), a[4].AsInt64(), a[5].AsInt32(), a[6].AsInt32());
            case "_munmap_js":
                if ((a2 & 2) != 0 && (a[3].AsInt32() & 2) == 0) vfs.Write(a[4].AsInt32(), memory.GetSpan(a0, a1), a[5].AsInt64());
                return 0;
            case "_setitimer_js":
                // Wasmtime is driven synchronously; a disarm needs no scheduled callback.
                return a[1].AsDouble() == 0 ? 0 : -NotImplemented;
            case "_emscripten_system":
                // Never run host processes on behalf of the guest.
                return a0 == 0 || String(a0).Length == 0 ? 0 : -NotImplemented;
            case "getaddrinfo":
                return -2; // EAI_NONAME: this single-user host has no network resolver.
            case "getnameinfo":
                return -2;
            case "__syscall_socket":
                return -NotImplemented;
            case "__syscall_bind":
            case "__syscall_recvfrom":
            case "__syscall_sendto":
                _ = vfs.Get(a0);
                return -NotSocket;
            default:
                throw new NotSupportedException($"Unknown Emscripten runtime import: {name}.");
        }
    }

    private int VectorIo(int fd, int iov, int count, int result, bool write, long? offset)
    {
        if (count < 0 || offset < 0) return Invalid;
        var total = 0;
        for (var i = 0; i < count; i++)
        {
            var address = memory.ReadInt32(iov + i * 8);
            var length = memory.ReadInt32(iov + i * 8 + 4);
            var data = memory.GetSpan(address, length);
            if (write)
            {
                vfs.Write(fd, data, offset + total);
                total += length;
            }
            else
            {
                var read = vfs.Read(fd, data, offset + total);
                total += read;
                if (read < length) break;
            }
        }
        memory.WriteInt32(result, total);
        return 0;
    }

    private int Fcntl(int fd, int command, int args)
    {
        var descriptor = vfs.Get(fd);
        switch (command)
        {
            case 0: case 1030:
                return vfs.Duplicate(fd, memory.ReadInt32(args));
            case 1: case 2: case 13: case 14:
                return 0;
            case 3:
                return descriptor.Flags;
            case 4:
                descriptor.Flags = (descriptor.Flags & ~(1024 | 2048)) | (memory.ReadInt32(args) & (1024 | 2048));
                return 0;
            case 12:
                memory.WriteInt16(memory.ReadInt32(args), 2);
                return 0;
            default:
                return -Invalid;
        }
    }

    private int GetDirectoryEntries(int fd, int pointer, int count)
    {
        const int recordSize = 280;
        var directory = vfs.Get(fd);
        var entries = vfs.Entries(fd);
        var index = directory.DirectoryPosition / recordSize;
        var written = 0;
        for (; index < entries.Length && count - written >= recordSize; index++)
        {
            var name = entries[index];
            FileStat stat;
            try { stat = vfs.Stat(vfs.Resolve(directory.Path + "/" + name, followLast: false)); }
            catch (Error e) when (e.Errno == NoEntry) { continue; }
            var record = pointer + written;
            memory.GetSpan(record, recordSize).Clear();
            memory.WriteInt64(record, stat.Inode);
            memory.WriteInt64(record + 8, (index + 1) * recordSize);
            memory.WriteInt16(record + 16, recordSize);
            memory.WriteByte(record + 18, (byte)(stat.Mode >> 12));
            WriteString(record + 19, name, 256);
            written += recordSize;
        }
        directory.DirectoryPosition = index * recordSize;
        return written;
    }

    private int Select(int count, int read, int write, int except)
    {
        if (count is < 0 or > 64) return -Invalid;
        if (except != 0) memory.WriteInt64(except, 0);
        var ready = 0;
        if (read != 0) ready += Poll(read, count, false);
        if (write != 0) ready += Poll(write, count, true);
        return ready;
    }

    private int Poll(int pointer, int count, bool write)
    {
        var requested = (ulong)memory.ReadInt64(pointer);
        ulong ready = 0;
        for (var fd = 0; fd < count; fd++)
        {
            var bit = 1UL << fd;
            if ((requested & bit) == 0) continue;
            var descriptor = vfs.Get(fd);
            if (write ? descriptor.Stream?.CanWrite == true : descriptor.Stream?.CanRead == true)
                ready |= bit;
        }
        memory.WriteInt64(pointer, (long)ready);
        return System.Numerics.BitOperations.PopCount(ready);
    }

    private int Map(int length, int flags, int fd, long offset, int allocated, int address)
    {
        if (length <= 0 || offset < 0) return -Invalid;
        _ = vfs.Get(fd);
        var pointer = invokeInt("emscripten_builtin_memalign", [65536, length]);
        if (pointer == 0) return -48;
        try
        {
            var buffer = memory.GetSpan(pointer, length);
            buffer.Clear();
            _ = vfs.Read(fd, buffer, offset);
            memory.WriteInt32(allocated, 1);
            memory.WriteInt32(address, pointer);
            return 0;
        }
        catch
        {
            invokeVoid("free", [pointer]);
            throw;
        }
    }

    private void WriteStat(int pointer, FileStat stat)
    {
        memory.GetSpan(pointer, 96).Clear();
        memory.WriteInt32(pointer, 1);
        memory.WriteInt32(pointer + 4, stat.Mode);
        memory.WriteInt32(pointer + 8, 1);
        memory.WriteInt64(pointer + 24, stat.Size);
        memory.WriteInt32(pointer + 32, 4096);
        memory.WriteInt32(pointer + 36, (int)((stat.Size + 4095) / 4096));
        WriteTimespec(pointer + 40, stat.Access);
        WriteTimespec(pointer + 56, stat.Modification);
        WriteTimespec(pointer + 72, stat.Change);
        memory.WriteInt64(pointer + 88, stat.Inode);
    }

    private void WriteTimespec(int pointer, DateTimeOffset date)
    {
        memory.WriteInt64(pointer, date.ToUnixTimeSeconds());
        memory.WriteInt32(pointer + 8, (int)(date.Ticks % TimeSpan.TicksPerSecond * 100));
    }

    private void WriteTime(long seconds, int pointer, bool local)
    {
        var date = DateTimeOffset.FromUnixTimeSeconds(seconds);
        memory.WriteInt32(pointer, date.Second);
        memory.WriteInt32(pointer + 4, date.Minute);
        memory.WriteInt32(pointer + 8, date.Hour);
        memory.WriteInt32(pointer + 12, date.Day);
        memory.WriteInt32(pointer + 16, date.Month - 1);
        memory.WriteInt32(pointer + 20, date.Year - 1900);
        memory.WriteInt32(pointer + 24, (int)date.DayOfWeek);
        memory.WriteInt32(pointer + 28, date.DayOfYear - 1);
        if (local)
        {
            memory.WriteInt32(pointer + 32, 0);
            memory.WriteInt32(pointer + 36, 0);
        }
    }

    private string String(int pointer) => memory.ReadNullTerminatedString(pointer);

    private void WriteString(int pointer, string value, int capacity)
    {
        if (capacity <= 0) return;
        var buffer = memory.GetSpan(pointer, capacity);
        Encoding.UTF8.GetEncoder().Convert(value, buffer[..^1], true, out _, out var count, out _);
        buffer[count] = 0;
    }

    private static int GetErrno(Exception e) => e switch
    {
        Error error => error.Errno,
        FileNotFoundException or DirectoryNotFoundException => NoEntry,
        UnauthorizedAccessException => 2,
        OverflowException => Overflow,
        IOException => Io,
        _ => 0,
    };
}
