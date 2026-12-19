namespace PGLiteNet;

/// <summary>Selects the storage for a <see cref="PGLite"/> instance. Paths are resolved when configured.</summary>
public sealed class PGLiteStorage
{
    internal enum Mode { Temporary, Disk, Hybrid }
    internal Mode Kind { get; }
    internal string? Path { get; }

    private PGLiteStorage(Mode kind, string? path = null)
    {
        Kind = kind;
        Path = path is null ? null : System.IO.Path.GetFullPath(path);
    }

    /// <summary>Runs against a dedicated host directory and reopens the same database on restart.</summary>
    public static PGLiteStorage Disk(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        return new(Mode.Disk, directory);
    }

    /// <summary>Loads a PGlite PGDATA tar archive (optionally gzip-compressed) into memory at startup.
    /// A missing file starts a new database. Changes are only published by <see cref="PGLite.SaveToDisk"/>.</summary>
    public static PGLiteStorage Hybrid(string file)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(file);
        return new(Mode.Hybrid, file);
    }

    internal static PGLiteStorage Temporary { get; } = new(Mode.Temporary);
}
