using Npgsql;

namespace PGLiteNet;

public static class PGLiteNpgsqlExtensions
{
    /// <summary>Gets the Npgsql data source owned by this PGLite instance. Dispose its connections, not the data source.</summary>
    public static NpgsqlDataSource GetNpgsqlDataSource(this PGLite database)
    {
        ArgumentNullException.ThrowIfNull(database);
        return database.GetOrCreateWireBridge(() => new PGLiteWireBridge(database)).DataSource;
    }
}
