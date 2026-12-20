using AwesomeAssertions;
using Microsoft.Data.Sqlite;
using PGLiteNet.Protocol;

namespace PGLiteNet.DataPump.Tests;

public sealed class SqlitePgLiteDataPumpTests : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("pglite-pump-tests-");

    [Fact]
    public async Task PumpToArchiveCopiesRowsAndSchemaAndResumesIdentity()
    {
        var source = CreateSource("""
            CREATE TABLE "z People" ("Person""Id" INTEGER PRIMARY KEY AUTOINCREMENT, email TEXT NOT NULL UNIQUE);
            CREATE TABLE "a Orders" (
                person INT NOT NULL REFERENCES "z people" ON DELETE CASCADE,
                number INT NOT NULL,
                label TEXT NOT NULL DEFAULT 'it''s \ café',
                payload BLOB DEFAULT X'00FF',
                amount DECIMAL DEFAULT (2.5),
                ratio REAL,
                enabled BOOLEAN DEFAULT TRUE,
                placed DATETIME DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (person, number)
            );
            CREATE INDEX order_by_number ON "a Orders" (number DESC);
            INSERT INTO "z People" VALUES (2, 'a@example.test'), (50, 'removed@example.test');
            DELETE FROM "z People" WHERE "Person""Id" = 50;
            INSERT INTO "a Orders" (person, number, ratio) VALUES (2, 1, 1.25);
            INSERT INTO "a Orders" (person, number, label, payload) VALUES (2, 2, 'other', NULL);
            """);
        var archive = Path.Combine(_directory.FullName, "pglite.tar.gz");
        var progress = new List<SqlitePgLiteDataPumpProgress>();
        var pump = new SqlitePgLiteDataPump(new() { BatchSize = 1, Progress = progress.Add });

        await pump.PumpToArchiveAsync(source, archive);

        progress.Should().Equal(new SqlitePgLiteDataPumpProgress("z People", 1),
            new SqlitePgLiteDataPumpProgress("a Orders", 1), new SqlitePgLiteDataPumpProgress("a Orders", 2));
        using var reopened = new PGLite(PGLiteStorage.Hybrid(archive));
        var rows = reopened.Query("""
            SELECT label, encode(payload, 'hex'), amount, ratio, enabled
            FROM public."a Orders" ORDER BY number
            """).Rows;
        rows[0].Should().Equal("it's \\ café", "00ff", "2.5", "1.25", "t");
        rows[1].Should().Equal("other", null, "2.5", null, "t");
        reopened.Query("""
            SELECT data_type, is_nullable FROM information_schema.columns
            WHERE table_name = 'a Orders' AND column_name = 'person'
            """).Rows.Should().ContainSingle().Which.Should().Equal("bigint", "NO");
        reopened.Query("""
            SELECT indexdef FROM pg_indexes WHERE tablename = 'a Orders' AND indexdef LIKE '%number DESC%'
            """).Rows.Should().ContainSingle();
        reopened.Query("""
            INSERT INTO public."z People" (email) VALUES ('new@example.test') RETURNING "Person""Id"
            """).Rows.Should().ContainSingle().Which.Should().Equal("51");
        reopened.Query("""
            INSERT INTO public."a Orders" (person, number) VALUES (51, 1)
            RETURNING label, encode(payload, 'hex'), amount, enabled,
                      placed ~ '^[0-9]{4}-[0-9]{2}-[0-9]{2} [0-9]{2}:[0-9]{2}:[0-9]{2}$'
            """).Rows.Should().ContainSingle().Which.Should().Equal("it's \\ café", "00ff", "2.5", "t", "t");

        Action duplicateOrder = () => reopened.Query("""INSERT INTO public."a Orders" (person, number) VALUES (51, 1)""");
        duplicateOrder.Should().Throw<PGLiteException>().Which.SqlState.Should().Be("23505");
        Action duplicateEmail = () => reopened.Query("""INSERT INTO public."z People" (email) VALUES ('new@example.test')""");
        duplicateEmail.Should().Throw<PGLiteException>().Which.SqlState.Should().Be("23505");
        reopened.Query("""DELETE FROM public."z People" WHERE "Person""Id" = 2""");
        reopened.Query("""SELECT person FROM public."a Orders" """).Rows.Should().ContainSingle().Which.Should().Equal("51");
        Func<Task> replaceArchive = () => pump.PumpToArchiveAsync(source, archive);
        await replaceArchive.Should().ThrowAsync<IOException>();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task PumpHandlesCyclesAndOmitsReferencesToFilteredTables(bool filter)
    {
        var source = CreateSource("""
            CREATE TABLE a (id INTEGER PRIMARY KEY, peer BIGINT REFERENCES b(id));
            CREATE TABLE b (id INTEGER PRIMARY KEY, peer BIGINT REFERENCES a(id));
            INSERT INTO a VALUES (11, 12);
            INSERT INTO b VALUES (12, 11);
            """);
        using var database = new PGLite();
        var pump = new SqlitePgLiteDataPump(new() { TableFilter = filter ? table => table == "a" : null });
        await pump.PumpAsync(source, database);

        database.Query("SELECT peer FROM a").Rows.Should().ContainSingle().Which.Should().Equal("12");
        database.Query("""
            SELECT count(*) FROM pg_constraint WHERE conrelid = 'a'::regclass AND contype = 'f'
            """).Rows.Should().ContainSingle().Which.Should().Equal(filter ? "0" : "1");
        database.Query("SELECT to_regclass('public.b')").Rows.Should().ContainSingle().Which[0].Should().Be(filter ? null : "b");
    }

    [Fact]
    public async Task PumpSkipsForeignKeysBetweenIncompatibleMappedTypes()
    {
        var source = CreateSource("""
            CREATE TABLE parent (id INTEGER PRIMARY KEY);
            CREATE TABLE child (
                parent_as_text TEXT REFERENCES parent,
                parent_as_integer INTEGER REFERENCES parent
            );
            INSERT INTO parent VALUES (1);
            INSERT INTO child VALUES ('1', 1);
            """);
        using var database = new PGLite();

        await new SqlitePgLiteDataPump().PumpAsync(source, database);

        database.Query("SELECT parent_as_text, parent_as_integer FROM child").Rows.Should().ContainSingle()
            .Which.Should().Equal("1", "1");
        database.Query("INSERT INTO child VALUES ('99', 1)");
        Action invalidIntegerKey = () => database.Query("INSERT INTO child VALUES ('1', 99)");
        invalidIntegerKey.Should().Throw<PGLiteException>().Which.SqlState.Should().Be("23503");
    }

    [Theory]
    [InlineData("BIGINT", "NUMERIC", true)]
    [InlineData("REAL", "REAL", true)]
    [InlineData("BIGINT", "REAL", false)]
    [InlineData("NUMERIC", "REAL", false)]
    [InlineData("NUMERIC", "BIGINT", false)]
    [InlineData("REAL", "BIGINT", false)]
    [InlineData("REAL", "NUMERIC", false)]
    public async Task PumpPreservesOnlyExactNumericForeignKeyPairs(
        string childType, string parentType, bool supported)
    {
        var source = CreateSource($"""
            CREATE TABLE parent (id {parentType} PRIMARY KEY);
            CREATE TABLE child (parent_id {childType} REFERENCES parent(id));
            INSERT INTO parent VALUES (1);
            INSERT INTO child VALUES (1);
            """);
        using var database = new PGLite();

        await new SqlitePgLiteDataPump().PumpAsync(source, database);

        database.Query("SELECT parent_id FROM child").Rows.Should().ContainSingle().Which.Should().Equal("1");
        Action insertOrphan = () => database.Query("INSERT INTO child VALUES (99)");
        if (supported)
            insertOrphan.Should().Throw<PGLiteException>().Which.SqlState.Should().Be("23503");
        else
            insertOrphan.Should().NotThrow();
    }

    [Fact]
    public async Task PumpPreservesNumericDefaultsAfterSqliteAffinityConversion()
    {
        var source = CreateSource("""
            CREATE TABLE items (
                id INTEGER PRIMARY KEY,
                text_value TEXT DEFAULT 1e3,
                integer_value INTEGER DEFAULT 1.0,
                boolean_value BOOLEAN DEFAULT 1.0,
                numeric_value NUMERIC DEFAULT 1.0
            );
            INSERT INTO items DEFAULT VALUES;
            """);
        using var database = new PGLite();

        await new SqlitePgLiteDataPump().PumpAsync(source, database);

        database.Query("SELECT text_value, integer_value, boolean_value, numeric_value FROM items")
            .Rows.Should().ContainSingle().Which.Should().Equal("1000.0", "1", "t", "1");
        database.Query("""
            INSERT INTO items DEFAULT VALUES RETURNING text_value, integer_value, boolean_value, numeric_value
            """).Rows.Should().ContainSingle().Which.Should().Equal("1000.0", "1", "t", "1");
    }

    [Fact]
    public async Task InvalidForeignKeyRollsBackAllTargetChanges()
    {
        var source = CreateSource("""
            CREATE TABLE parent (id INTEGER PRIMARY KEY);
            CREATE TABLE child (parent_id INTEGER REFERENCES parent);
            INSERT INTO child VALUES (99);
            """);
        using var database = new PGLite();
        database.Query("CREATE TABLE unrelated (id bigint); INSERT INTO unrelated VALUES (7)");

        Func<Task> pump = () => new SqlitePgLiteDataPump().PumpAsync(source, database);
        var failure = await pump.Should().ThrowAsync<PGLiteException>();
        failure.Which.SqlState.Should().Be("23503");
        database.Query("SELECT to_regclass('public.parent'), to_regclass('public.child')")
            .Rows.Should().ContainSingle().Which.Should().Equal(null, null);
        database.Query("SELECT id FROM unrelated").Rows.Should().ContainSingle().Which.Should().Equal("7");
    }

    private string CreateSource(string sql)
    {
        var path = Path.Combine(_directory.FullName, "source.sqlite");
        using var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = path,
            ForeignKeys = false,
            Pooling = false
        }.ToString());
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
        return path;
    }

    public void Dispose() => _directory.Delete(recursive: true);
}
