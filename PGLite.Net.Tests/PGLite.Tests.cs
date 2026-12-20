using AwesomeAssertions;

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

            Action loadWasm = pgLite.LoadWasm;
            loadWasm.Should().ThrowExactly<ObjectDisposedException>();
        }

        [Fact]
        public void QueryReturnsPostgresColumnAndValue()
        {
            using var pgLite = new PGLite();
            pgLite.LoadWasm();

            var result = pgLite.Query("SELECT 1 AS num");

            var field = result.Fields.Should().ContainSingle().Which;
            field.Name.Should().Be("num");
            field.TypeOid.Should().Be(23u);
            result.Rows.Should().ContainSingle().Which.Should().Equal("1");
            result.CommandTag.Should().Be("SELECT 1");
            result.TransactionStatus.Should().Be('I');
        }

        [Fact]
        public void QueryReturnsPostgresVersion()
        {
            using var pgLite = new PGLite();

            var result = pgLite.Query("SELECT version()");

            var version = result.Rows.Should().ContainSingle().Which.Should().ContainSingle().Which;
            var expectedVersion = Environment.GetEnvironmentVariable("PGLITE_EXPECTED_POSTGRES_VERSION") ?? "17.5";
            version.Should().StartWith($"PostgreSQL {expectedVersion} on ");
        }

        [Fact]
        public void NewDatabaseUsesDefaultDataChecksums()
        {
            using var pgLite = new PGLite();

            var version = pgLite.Query("SHOW server_version_num").Rows.Should().ContainSingle().Which.Should().ContainSingle().Which;

            pgLite.Query("SHOW data_checksums").Rows.Should().ContainSingle().Which.Should().Equal(
                int.Parse(version!) >= 180000 ? "on" : "off");
        }

        [Fact]
        public void QuerySupportsMultipleRowsColumnsAndNulls()
        {
            using var pgLite = new PGLite();
            var create = pgLite.Query("CREATE TABLE items (id integer PRIMARY KEY, label text)");
            var insert = pgLite.Query("INSERT INTO items VALUES (1, 'café'), (2, NULL)");

            var result = pgLite.Query("SELECT 999 AS ignored; SELECT id, label FROM items ORDER BY id");

            create.CommandTag.Should().Be("CREATE TABLE");
            create.Rows.Should().BeEmpty();
            insert.CommandTag.Should().Be("INSERT 0 2");
            result.Fields.Select(field => field.Name).Should().Equal("id", "label");
            result.Rows.Should().SatisfyRespectively(
                row => row.Should().Equal("1", "café"),
                row => row.Should().Equal("2", null));
            result.CommandTag.Should().Be("SELECT 2");

            var insertDuplicate = () => pgLite.Query("INSERT INTO items VALUES (1, '')");
            var duplicate = insertDuplicate.Should().ThrowExactly<PGLiteException>().Which;
            duplicate.SqlState.Should().Be("23505");
            duplicate.Detail.Should().Contain("Key (id)=(1) already exists");
        }

        [Fact]
        public void QueryThrowsPostgresErrorAndRemainsUsable()
        {
            using var pgLite = new PGLite();

            var invalidQuery = () => pgLite.Query("SELEC 1");
            var error = invalidQuery.Should().ThrowExactly<PGLiteException>().Which;

            error.Severity.Should().Be("ERROR");
            error.SqlState.Should().Be("42601");
            error.Message.Should().Contain("syntax error");
            pgLite.Query("SELECT 2").Rows.Should().ContainSingle().Which.Should().Equal("2");
        }

        [Fact]
        public void QuerySucceedsWithStatementTimeoutConfigured()
        {
            using var pgLite = new PGLite();

            var result = pgLite.Query("SET statement_timeout = '5s'; SELECT 1");

            result.Rows.Should().ContainSingle().Which.Should().Equal("1");
            pgLite.Query("SHOW statement_timeout").Rows.Should().ContainSingle().Which.Should().Equal("5s");
        }

        [Fact]
        public void QueryReturnsCopyToStdoutData()
        {
            using var pgLite = new PGLite();

            var result = pgLite.Query("COPY (SELECT 1) TO STDOUT");

            result.CommandTag.Should().Be("COPY 1");
            result.CopyData.Should().ContainSingle().Which.Should().Equal("1\n"u8.ToArray());
            pgLite.Query("COPY (SELECT 1 WHERE false) TO STDOUT").CopyData.Should().BeEmpty();
        }

        [Fact]
        public void QueryReturnsCopyDataOnlyForFinalStatement()
        {
            using var pgLite = new PGLite();

            var emptyCopy = pgLite.Query("COPY (SELECT 1) TO STDOUT; COPY (SELECT 1 WHERE false) TO STDOUT");
            emptyCopy.CommandTag.Should().Be("COPY 0");
            emptyCopy.CopyData.Should().BeEmpty();

            var nonemptyCopy = pgLite.Query("COPY (SELECT 1) TO STDOUT; COPY (SELECT 2) TO STDOUT");
            nonemptyCopy.CommandTag.Should().Be("COPY 1");
            nonemptyCopy.CopyData.Should().ContainSingle().Which.Should().Equal("2\n"u8.ToArray());

            var select = pgLite.Query("COPY (SELECT 1) TO STDOUT; SELECT 2");
            select.CommandTag.Should().Be("SELECT 1");
            select.Rows.Should().ContainSingle().Which.Should().Equal("2");
            select.CopyData.Should().BeEmpty();

            var divideByZero = () => pgLite.Query("COPY (SELECT 1) TO STDOUT; SELECT 1 / 0");
            var error = divideByZero.Should().ThrowExactly<PGLiteException>().Which;
            error.SqlState.Should().Be("22012");
        }

        [Fact]
        public void QueryUsesBundledLatin1Conversion()
        {
            using var pgLite = new PGLite();

            var result = pgLite.Query("SELECT convert_to('hello', 'LATIN1'), convert_to('café', 'LATIN1'), convert_from(decode('e9', 'hex'), 'LATIN1')");

            result.Rows.Should().ContainSingle().Which.Should().Equal("\\x68656c6c6f", "\\x636166e9", "é");
            pgLite.Query("SELECT convert_to('', 'LATIN1')").Rows.Should().ContainSingle().Which.Should().Equal("\\x");
            var unsupportedConversion = () => pgLite.Query("SELECT convert_to('☃', 'LATIN1')");
            var error = unsupportedConversion.Should().ThrowExactly<PGLiteException>().Which;
            error.SqlState.Should().Be("22P05");
            pgLite.Query("SELECT 1").Rows.Should().ContainSingle().Which.Should().Equal("1");
        }

        [Fact]
        public void QueryHandlesEmptyInputAndServerNotices()
        {
            using var pgLite = new PGLite();

            var empty = pgLite.Query("");
            empty.IsEmptyQuery.Should().BeTrue();
            empty.CommandTag.Should().BeNull();
            empty.Fields.Should().BeEmpty();
            empty.Rows.Should().BeEmpty();

            var notices = pgLite.Query("DROP TABLE IF EXISTS missing_table").Notices;
            var notice = notices.Should().ContainSingle(item => item.Severity == "NOTICE").Which;
            notice.Message.Should().Contain("does not exist");
        }

    }
}