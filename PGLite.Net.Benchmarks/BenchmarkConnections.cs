using Microsoft.Data.Sqlite;
using Npgsql;

namespace PGLiteNet.Benchmarks;

internal static class BenchmarkConnections
{
    public static SqliteConnection CreateSqlite() => new("Data Source=:memory:;Pooling=False");

    public static NpgsqlConnection CreatePostgres()
    {
        var connectionString = Environment.GetEnvironmentVariable("PGLITE_BENCH_PG_CONN")
            ?? "Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=postgres";
        var settings = new NpgsqlConnectionStringBuilder(connectionString) { Pooling = false };
        return new NpgsqlConnection(settings.ConnectionString);
    }
}
