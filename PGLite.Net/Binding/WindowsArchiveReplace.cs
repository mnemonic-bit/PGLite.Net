using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace PGLiteNet.Binding;

internal static class WindowsArchiveReplace
{
    private const uint DeleteAccess = 0x00010000;
    private const uint ReplaceIfExists = 0x1, PosixSemantics = 0x2;
    private const int FileRenameInfoEx = 22;
    private const int AccessDenied = 5, SharingViolation = 32, LockViolation = 33;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct RenameInfo
    {
        public uint Flags;
        public IntPtr RootDirectory;
        public uint FileNameLength;
        public char FileName;
    }

    [DllImport("kernel32.dll", EntryPoint = "CreateFileW", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
    private static extern SafeFileHandle Open(string path, uint access, FileShare share,
        IntPtr securityAttributes, FileMode creation, uint flags, IntPtr template);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetFileInformationByHandle(SafeFileHandle handle, int informationClass,
        byte[] information, uint size);

    public static void Replace(string temporaryPath, string path)
    {
        var name = Encoding.Unicode.GetBytes(path);
        var info = new byte[Marshal.SizeOf<RenameInfo>() + name.Length];
        BitConverter.TryWriteBytes(info, ReplaceIfExists | PosixSemantics);
        BitConverter.TryWriteBytes(info.AsSpan(Marshal.OffsetOf<RenameInfo>(nameof(RenameInfo.FileNameLength)).ToInt32()),
            (uint)name.Length);
        name.CopyTo(info.AsSpan(Marshal.OffsetOf<RenameInfo>(nameof(RenameInfo.FileName)).ToInt32()));

        for (var attempt = 0; ; attempt++)
        {
            var error = TryReplace(temporaryPath, path, info);
            if (error is null) return;
            if (attempt == 3 || error.NativeErrorCode is not (AccessDenied or SharingViolation or LockViolation))
                throw new IOException($"Could not replace the PGLite archive '{path}'. The previous archive was not replaced. "
                    + "If another process is locking the archive, close it and retry.", error);
            Thread.Sleep(50);
        }
    }

    private static Win32Exception? TryReplace(string temporaryPath, string path, byte[] info)
    {
        using (var handle = Open(temporaryPath, DeleteAccess, FileShare.ReadWrite | FileShare.Delete,
                   IntPtr.Zero, FileMode.Open, 0, IntPtr.Zero))
        {
            if (handle.IsInvalid) return new(Marshal.GetLastPInvokeError());
            if (SetFileInformationByHandle(handle, FileRenameInfoEx, info, (uint)info.Length)) return null;
            var error = Marshal.GetLastPInvokeError();
            if (error is not (1 or 50 or 87)) return new(error);
        }

        try
        {
            File.Move(temporaryPath, path, overwrite: true);
            return null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return new(e.HResult & 0xffff);
        }
    }
}
