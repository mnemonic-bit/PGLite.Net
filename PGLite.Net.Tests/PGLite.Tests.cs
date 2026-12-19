namespace PGLiteNet.Tests
{
    public partial class PGLiteTests
    {

        [Fact]
        public void Test1()
        {
            using var pgLite = new PGLite();
            pgLite.LoadWasm();
        }

        [Fact]
        public void CanDisposeBeforeLoading()
        {
            using var pgLite = new PGLite();
            pgLite.Dispose();
        }

        [Fact]
        public void LoadWasmAfterDisposalThrows()
        {
            using var pgLite = new PGLite();
            pgLite.Dispose();

            Assert.Throws<ObjectDisposedException>(pgLite.LoadWasm);
        }

        [Fact]
        public void QueryReturnsPostgresColumnAndValue()
        {
            using var pgLite = new PGLite();
            pgLite.LoadWasm();

            var result = pgLite.Query("SELECT 1 AS num");

            var field = Assert.Single(result.Fields);
            Assert.Equal("num", field.Name);
            Assert.Equal(23u, field.TypeOid);
            Assert.Equal("1", Assert.Single(Assert.Single(result.Rows)));
            Assert.Equal("SELECT 1", result.CommandTag);
            Assert.Equal('I', result.TransactionStatus);
        }

        [Fact]
        public void QueryReturnsPostgresVersion()
        {
            using var pgLite = new PGLite();

            var result = pgLite.Query("SELECT version()");

            Assert.Contains("PostgreSQL 17.5", Assert.Single(Assert.Single(result.Rows)));
        }

        [Fact]
        public void QuerySupportsMultipleRowsColumnsAndNulls()
        {
            using var pgLite = new PGLite();
            var create = pgLite.Query("CREATE TABLE items (id integer PRIMARY KEY, label text)");
            var insert = pgLite.Query("INSERT INTO items VALUES (1, 'café'), (2, NULL)");

            var result = pgLite.Query("SELECT 999 AS ignored; SELECT id, label FROM items ORDER BY id");

            Assert.Equal("CREATE TABLE", create.CommandTag);
            Assert.Empty(create.Rows);
            Assert.Equal("INSERT 0 2", insert.CommandTag);
            Assert.Equal(new[] { "id", "label" }, result.Fields.Select(field => field.Name));
            Assert.Collection(result.Rows,
                row => Assert.Equal(new string?[] { "1", "café" }, row),
                row => Assert.Equal(new string?[] { "2", null }, row));
            Assert.Equal("SELECT 2", result.CommandTag);

            var duplicate = Assert.Throws<PGLiteException>(() => pgLite.Query("INSERT INTO items VALUES (1, '')"));
            Assert.Equal("23505", duplicate.SqlState);
            Assert.Contains("Key (id)=(1) already exists", duplicate.Detail);
        }

        [Fact]
        public void QueryThrowsPostgresErrorAndRemainsUsable()
        {
            using var pgLite = new PGLite();

            var error = Assert.Throws<PGLiteException>(() => pgLite.Query("SELEC 1"));

            Assert.Equal("ERROR", error.Severity);
            Assert.Equal("42601", error.SqlState);
            Assert.Contains("syntax error", error.Message);
            Assert.Equal("2", Assert.Single(Assert.Single(pgLite.Query("SELECT 2").Rows)));
        }

        [Fact]
        public void QuerySucceedsWithStatementTimeoutConfigured()
        {
            using var pgLite = new PGLite();

            var result = pgLite.Query("SET statement_timeout = '5s'; SELECT 1");

            Assert.Equal("1", Assert.Single(Assert.Single(result.Rows)));
            Assert.Equal("5s", Assert.Single(Assert.Single(pgLite.Query("SHOW statement_timeout").Rows)));
        }

        [Fact]
        public void QueryReturnsCopyToStdoutData()
        {
            using var pgLite = new PGLite();

            var result = pgLite.Query("COPY (SELECT 1) TO STDOUT");

            Assert.Equal("COPY 1", result.CommandTag);
            Assert.Equal("1\n"u8.ToArray(), Assert.Single(result.CopyData));
            Assert.Empty(pgLite.Query("COPY (SELECT 1 WHERE false) TO STDOUT").CopyData);
        }

        [Fact]
        public void QueryReturnsCopyDataOnlyForFinalStatement()
        {
            using var pgLite = new PGLite();

            var emptyCopy = pgLite.Query("COPY (SELECT 1) TO STDOUT; COPY (SELECT 1 WHERE false) TO STDOUT");
            Assert.Equal("COPY 0", emptyCopy.CommandTag);
            Assert.Empty(emptyCopy.CopyData);

            var nonemptyCopy = pgLite.Query("COPY (SELECT 1) TO STDOUT; COPY (SELECT 2) TO STDOUT");
            Assert.Equal("COPY 1", nonemptyCopy.CommandTag);
            Assert.Equal("2\n"u8.ToArray(), Assert.Single(nonemptyCopy.CopyData));

            var select = pgLite.Query("COPY (SELECT 1) TO STDOUT; SELECT 2");
            Assert.Equal("SELECT 1", select.CommandTag);
            Assert.Equal("2", Assert.Single(Assert.Single(select.Rows)));
            Assert.Empty(select.CopyData);

            var error = Assert.Throws<PGLiteException>(() => pgLite.Query("COPY (SELECT 1) TO STDOUT; SELECT 1 / 0"));
            Assert.Equal("22012", error.SqlState);
        }

        [Fact]
        public void QueryUsesBundledLatin1Conversion()
        {
            using var pgLite = new PGLite();

            var result = pgLite.Query("SELECT convert_to('hello', 'LATIN1'), convert_to('café', 'LATIN1'), convert_from(decode('e9', 'hex'), 'LATIN1')");

            Assert.Equal(new[] { "\\x68656c6c6f", "\\x636166e9", "é" }, Assert.Single(result.Rows));
            Assert.Equal("\\x", Assert.Single(Assert.Single(pgLite.Query("SELECT convert_to('', 'LATIN1')").Rows)));
            var error = Assert.Throws<PGLiteException>(() => pgLite.Query("SELECT convert_to('☃', 'LATIN1')"));
            Assert.Equal("22P05", error.SqlState);
            Assert.Equal("1", Assert.Single(Assert.Single(pgLite.Query("SELECT 1").Rows)));
        }

        [Fact]
        public void QueryHandlesEmptyInputAndServerNotices()
        {
            using var pgLite = new PGLite();

            var empty = pgLite.Query("");
            Assert.True(empty.IsEmptyQuery);
            Assert.Null(empty.CommandTag);
            Assert.Empty(empty.Fields);
            Assert.Empty(empty.Rows);

            var notices = pgLite.Query("DROP TABLE IF EXISTS missing_table").Notices;
            var notice = Assert.Single(notices, item => item.Severity == "NOTICE");
            Assert.Contains("does not exist", notice.Message);
        }

    }
}