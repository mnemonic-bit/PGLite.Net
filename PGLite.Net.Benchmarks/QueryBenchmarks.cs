using System.Data.Common;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace PGLiteNet.Benchmarks;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class QueryBenchmarks
{
    private const string PointSelect = "SELECT id, value FROM bench_items WHERE id = 2500";
    private const string RangeAggregate = """
        SELECT category_id, COUNT(*), AVG(value)
        FROM bench_items WHERE id BETWEEN 1001 AND 2000
        GROUP BY category_id
        """;
    private const string JoinAggregate = """
        SELECT c.id, c.name, COUNT(*), AVG(i.value)
        FROM bench_items i JOIN bench_categories c ON i.category_id = c.id
        GROUP BY c.id, c.name ORDER BY c.id
        """;
    private static readonly string BulkInsert100 = InsertItems(5001, 100);

    private PGLite? _direct;
    private PGLite? _embedded;
    private DbConnection? _embeddedConnection;
    private DbConnection? _sqlite;
    private DbConnection? _postgres;

    [GlobalSetup]
    public void Setup()
    {
        try
        {
            _postgres = BenchmarkConnections.CreatePostgres();
            _postgres.Open();
            _sqlite = BenchmarkConnections.CreateSqlite();
            _sqlite.Open();
            _direct = new PGLite();
            _embedded = new PGLite();
            _embeddedConnection = _embedded.GetNpgsqlDataSource().OpenConnection();

            foreach (var sql in SeedStatements())
            {
                _direct.Query(sql);
                ExecuteNonQuery(_embeddedConnection, sql);
                ExecuteNonQuery(_sqlite, sql);
                ExecuteNonQuery(_postgres, sql);
            }
        }
        catch
        {
            Cleanup();
            throw;
        }
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _embeddedConnection?.Dispose();
        _embedded?.Dispose();
        _direct?.Dispose();
        _sqlite?.Dispose();
        _postgres?.Dispose();
    }

    [Benchmark(Baseline = true), BenchmarkCategory(nameof(PointSelect))]
    public int PointSelect_PGLiteDirect() => _direct!.Query(PointSelect).Rows.Count;

    [Benchmark, BenchmarkCategory(nameof(PointSelect))]
    public int PointSelect_PGLiteNpgsql() => ReadRows(_embeddedConnection!, PointSelect);

    [Benchmark, BenchmarkCategory(nameof(PointSelect))]
    public int PointSelect_SQLite() => ReadRows(_sqlite!, PointSelect);

    [Benchmark, BenchmarkCategory(nameof(PointSelect))]
    public int PointSelect_NativePostgres() => ReadRows(_postgres!, PointSelect);

    [Benchmark(Baseline = true), BenchmarkCategory(nameof(RangeAggregate))]
    public int RangeAggregate_PGLiteDirect() => _direct!.Query(RangeAggregate).Rows.Count;

    [Benchmark, BenchmarkCategory(nameof(RangeAggregate))]
    public int RangeAggregate_PGLiteNpgsql() => ReadRows(_embeddedConnection!, RangeAggregate);

    [Benchmark, BenchmarkCategory(nameof(RangeAggregate))]
    public int RangeAggregate_SQLite() => ReadRows(_sqlite!, RangeAggregate);

    [Benchmark, BenchmarkCategory(nameof(RangeAggregate))]
    public int RangeAggregate_NativePostgres() => ReadRows(_postgres!, RangeAggregate);

    [Benchmark(Baseline = true), BenchmarkCategory(nameof(JoinAggregate))]
    public int JoinAggregate_PGLiteDirect() => _direct!.Query(JoinAggregate).Rows.Count;

    [Benchmark, BenchmarkCategory(nameof(JoinAggregate))]
    public int JoinAggregate_PGLiteNpgsql() => ReadRows(_embeddedConnection!, JoinAggregate);

    [Benchmark, BenchmarkCategory(nameof(JoinAggregate))]
    public int JoinAggregate_SQLite() => ReadRows(_sqlite!, JoinAggregate);

    [Benchmark, BenchmarkCategory(nameof(JoinAggregate))]
    public int JoinAggregate_NativePostgres() => ReadRows(_postgres!, JoinAggregate);

    [Benchmark(Baseline = true), BenchmarkCategory(nameof(BulkInsert100))]
    public void BulkInsert100_PGLiteDirect()
    {
        _direct!.Query("BEGIN");
        try
        {
            _direct.Query(BulkInsert100);
        }
        finally
        {
            _direct.Query("ROLLBACK");
        }
    }

    [Benchmark, BenchmarkCategory(nameof(BulkInsert100))]
    public void BulkInsert100_PGLiteNpgsql() => BulkInsert(_embeddedConnection!);

    [Benchmark, BenchmarkCategory(nameof(BulkInsert100))]
    public void BulkInsert100_SQLite() => BulkInsert(_sqlite!);

    [Benchmark, BenchmarkCategory(nameof(BulkInsert100))]
    public void BulkInsert100_NativePostgres() => BulkInsert(_postgres!);

    private static IEnumerable<string> SeedStatements()
    {
        yield return "CREATE TEMP TABLE bench_categories (id INTEGER PRIMARY KEY, name TEXT NOT NULL)";
        yield return "CREATE TEMP TABLE bench_items (id INTEGER PRIMARY KEY, category_id INTEGER NOT NULL, value INTEGER NOT NULL)";
        yield return "INSERT INTO bench_categories (id, name) VALUES " +
            string.Join(", ", Enumerable.Range(1, 10).Select(id => FormattableString.Invariant($"({id}, 'Category {id}')")));

        for (var start = 1; start <= 5000; start += 500)
            yield return InsertItems(start, 500);

        yield return "CREATE INDEX bench_items_category_idx ON bench_items (category_id)";
        yield return "ANALYZE bench_items";
        yield return "ANALYZE bench_categories";
    }

    private static string InsertItems(int start, int count) =>
        "INSERT INTO bench_items (id, category_id, value) VALUES " +
        string.Join(", ", Enumerable.Range(start, count)
            .Select(id => FormattableString.Invariant($"({id}, {(id - 1) % 10 + 1}, {id % 97})")));

    private static int ReadRows(DbConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();

        var count = 0;
        while (reader.Read())
        {
            for (var column = 0; column < reader.FieldCount; column++)
                _ = reader.GetValue(column);
            count++;
        }
        return count;
    }

    private static void BulkInsert(DbConnection connection)
    {
        using var transaction = connection.BeginTransaction();
        ExecuteNonQuery(connection, BulkInsert100, transaction);
        transaction.Rollback();
    }

    private static void ExecuteNonQuery(DbConnection connection, string sql, DbTransaction? transaction = null)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Transaction = transaction;
        command.ExecuteNonQuery();
    }
}
