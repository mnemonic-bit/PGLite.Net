using Npgsql;

namespace PGLiteNet;

public static class PGLiteNpgsqlExtensions
{
    /// <summary>Starts PostgreSQL if needed and gets the instance-owned Npgsql data source.
    /// Dispose its connections, not the data source.</summary>
    public static NpgsqlDataSource GetNpgsqlDataSource(this PGLite database)
    {
        ArgumentNullException.ThrowIfNull(database);
        return database.GetOrCreateWireBridge(() => new PGLiteWireBridge(database)).DataSource;
    }
}
