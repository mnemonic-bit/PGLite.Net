using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace PGLiteNet.Binding;

internal static class HostDirectorySync
{
    [DllImport("libc", EntryPoint = "open", SetLastError = true)]
    private static extern SafeFileHandle Open([MarshalAs(UnmanagedType.LPUTF8Str)] string path, int flags);

    [DllImport("libc", EntryPoint = "fsync", SetLastError = true)]
    private static extern int Sync(SafeFileHandle handle);

    public static void Flush(string path)
    {
        if (!OperatingSystem.IsLinux() && !OperatingSystem.IsMacOS()) return;
        using var handle = Open(path, 0);
        if (handle.IsInvalid || Sync(handle) != 0)
            throw new IOException($"Could not sync directory '{path}' (errno {Marshal.GetLastPInvokeError()}).");
    }
}
