using System.Data.Common;
using System.Globalization;
using BenchmarkDotNet.Attributes;

namespace PGLiteNet.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(launchCount: 1, warmupCount: 1, iterationCount: 5)]
public class StartupBenchmarks
{
    private const string SelectOne = "SELECT 1";

    [Benchmark(Baseline = true)]
    public int PGLite_ColdStart()
    {
        using var database = new PGLite();
        database.LoadWasm();
        return int.Parse(database.Query(SelectOne).Rows[0][0]!, CultureInfo.InvariantCulture);
    }

    [Benchmark]
    public int SQLite_ColdStart() => OpenAndSelectOne(BenchmarkConnections.CreateSqlite());

    [Benchmark]
    public int NativePostgres_Connect() => OpenAndSelectOne(BenchmarkConnections.CreatePostgres());

    private static int OpenAndSelectOne(DbConnection connection)
    {
        using (connection)
        {
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = SelectOne;
            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        }
    }
}
