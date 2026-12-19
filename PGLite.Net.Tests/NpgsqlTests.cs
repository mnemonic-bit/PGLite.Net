using System.Net;
using System.Net.Sockets;
using System.Transactions;
using AwesomeAssertions;
using Npgsql;

namespace PGLiteNet;

public sealed class NpgsqlTests
{
    [Fact]
    public async Task AuthenticatedClientCanWaitLongerThanTheAuthenticationDeadline()
    {
        using var db = new PGLite();
        var dataSource = db.GetNpgsqlDataSource();
        await using var first = await dataSource.OpenConnectionAsync();
        var settings = new NpgsqlConnectionStringBuilder(dataSource.ConnectionString) { Timeout = 35 };
        await using var second = first.CloneWith(settings.ConnectionString);
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(35));
        var open = second.OpenAsync(deadline.Token);

        var authDeadlinePassed = Task.Delay(TimeSpan.FromSeconds(17), deadline.Token);
        if (await Task.WhenAny(open, authDeadlinePassed) == open)
            await open;
        open.IsCompleted.Should().BeFalse();

        await first.CloseAsync();
        await open;
        await using var command = new NpgsqlCommand("SELECT 1", second);
        (await command.ExecuteScalarAsync(deadline.Token)).Should().Be(1);
    }

    [Fact]
    public void StartsPostgresBeforeOpeningTheFirstConnection()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            using var db = new PGLite(PGLiteStorage.Disk(directory.FullName));
            var versionFile = Path.Combine(directory.FullName, "pgdata", "PG_VERSION");
            File.Exists(versionFile).Should().BeFalse();

            db.GetNpgsqlDataSource();

            File.Exists(versionFile).Should().BeTrue();
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public async Task EnlistsNpgsqlCommandsInTheAmbientTransaction()
    {
        using var db = new PGLite();
        var dataSource = db.GetNpgsqlDataSource();
        await using (var create = dataSource.CreateCommand("CREATE TABLE items (id int)"))
            await create.ExecuteNonQueryAsync();

        using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        {
            await using var insert = dataSource.CreateCommand("INSERT INTO items VALUES (1)");
            await insert.ExecuteNonQueryAsync();
        }

        await using var check = dataSource.CreateCommand("SELECT count(*) FROM items");
        (await check.ExecuteScalarAsync()).Should().Be(0L);
    }

    [Fact]
    public async Task BindsParametersAndCommitsOrRollsBackTransactions()
    {
        using var db = new PGLite();
        var dataSource = db.GetNpgsqlDataSource();
        db.GetNpgsqlDataSource().Should().BeSameAs(dataSource);

        await using (var connection = await dataSource.OpenConnectionAsync())
        {
            await using var create = new NpgsqlCommand("CREATE TABLE items (id int, label text)", connection);
            await create.ExecuteNonQueryAsync();

            await using var insert = new NpgsqlCommand("INSERT INTO items VALUES ($1, $2)", connection);
            insert.Parameters.Add(new() { Value = 42 });
            insert.Parameters.Add(new() { Value = "café'; DROP TABLE items; --" });
            await insert.PrepareAsync();

            await using (var transaction = await connection.BeginTransactionAsync())
            {
                insert.Transaction = transaction;
                (await insert.ExecuteNonQueryAsync()).Should().Be(1);
                await transaction.RollbackAsync();
            }
            await using (var transaction = await connection.BeginTransactionAsync())
            {
                insert.Transaction = transaction;
                (await insert.ExecuteNonQueryAsync()).Should().Be(1);
                await transaction.CommitAsync();
            }

            await using var select = new NpgsqlCommand("SELECT label FROM items WHERE id = @id", connection);
            select.Parameters.AddWithValue("id", 42);
            await using var reader = await select.ExecuteReaderAsync();
            (await reader.ReadAsync()).Should().BeTrue();
            reader.GetString(0).Should().Be("café'; DROP TABLE items; --");
            (await reader.ReadAsync()).Should().BeFalse();
        }
    }

    [Fact]
    public async Task SharesTheDefaultSchemaWithDirectQueries()
    {
        using var db = new PGLite();
        db.Query("CREATE TABLE items (id int); INSERT INTO items VALUES (42)");

        await using var connection = await db.GetNpgsqlDataSource().OpenConnectionAsync();
        await using var command = new NpgsqlCommand("SELECT id FROM items", connection);
        (await command.ExecuteScalarAsync()).Should().Be(42);
    }

    [Fact]
    public async Task WaitsForThePreviousClientAndResetsItsSession()
    {
        using var db = new PGLite();
        var dataSource = db.GetNpgsqlDataSource();
        await using var first = await dataSource.OpenConnectionAsync();
        await using var setup = new NpgsqlCommand("""
            CREATE TABLE items (id int);
            CREATE TEMP TABLE private_items (id int);
            SET search_path TO pg_catalog
            """, first);
        await setup.ExecuteNonQueryAsync();
        setup.CommandText = "BEGIN; INSERT INTO public.items VALUES (1)";
        await setup.ExecuteNonQueryAsync();

        var directQuery = () => db.Query("SELECT 1");
        directQuery.Should().Throw<InvalidOperationException>();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var waiting = dataSource.OpenConnectionAsync(timeout.Token).AsTask();
        (await Task.WhenAny(waiting, Task.Delay(150, timeout.Token))).Should().NotBeSameAs(waiting);

        await first.CloseAsync();
        await using var second = await waiting;
        await using var check = new NpgsqlCommand("""
            SELECT count(*) = 0 AND to_regclass('private_items') IS NULL
            FROM items
            """, second);
        (await check.ExecuteScalarAsync()).Should().Be(true);
    }

    [Fact]
    public async Task MalformedStartupDoesNotStopTheBridge()
    {
        using var db = new PGLite();
        var dataSource = db.GetNpgsqlDataSource();
        var settings = new NpgsqlConnectionStringBuilder(dataSource.ConnectionString);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(12));
        using (var tcp = new TcpClient())
        {
            await tcp.ConnectAsync(IPAddress.Loopback, settings.Port, timeout.Token);
            var stream = tcp.GetStream();
            await stream.WriteAsync(new byte[] { 0, 0, 0, 3 }, timeout.Token);
            (await stream.ReadAsync(new byte[1], timeout.Token)).Should().Be(0);
        }

        await using var connection = await dataSource.OpenConnectionAsync(timeout.Token);
        await using var command = new NpgsqlCommand("SELECT 1", connection);
        (await command.ExecuteScalarAsync(timeout.Token)).Should().Be(1);
    }

    [Fact]
    public async Task UnauthenticatedClientDoesNotBlockAnAuthenticatedClient()
    {
        using var db = new PGLite();
        db.LoadWasm();
        var dataSource = db.GetNpgsqlDataSource();
        var settings = new NpgsqlConnectionStringBuilder(dataSource.ConnectionString);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        using var stalled = new TcpClient();
        await stalled.ConnectAsync(IPAddress.Loopback, settings.Port, timeout.Token);
        var stream = stalled.GetStream();
        await stream.WriteAsync(new byte[] { 0, 0, 0, 8, 4, 210, 22, 47 }, timeout.Token);
        var reply = new byte[1];
        await stream.ReadExactlyAsync(reply, timeout.Token);
        reply[0].Should().Be((byte)'N');

        await using var connection = await dataSource.OpenConnectionAsync(timeout.Token);
        await using var command = new NpgsqlCommand("SELECT 1", connection);
        (await command.ExecuteScalarAsync(timeout.Token)).Should().Be(1);
    }

    [Fact]
    public async Task RefusesConnectionsWhenAuthenticationSlotsAreFull()
    {
        using var db = new PGLite();
        var dataSource = db.GetNpgsqlDataSource();
        var settings = new NpgsqlConnectionStringBuilder(dataSource.ConnectionString);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        var stalled = new List<TcpClient>();
        try
        {
            for (var i = 0; i < 16; i++)
            {
                var tcp = new TcpClient();
                stalled.Add(tcp);
                await tcp.ConnectAsync(IPAddress.Loopback, settings.Port, timeout.Token);
                var stream = tcp.GetStream();
                await stream.WriteAsync(new byte[] { 0, 0, 0, 8, 4, 210, 22, 47 }, timeout.Token);
                var reply = new byte[1];
                await stream.ReadExactlyAsync(reply, timeout.Token);
                reply[0].Should().Be((byte)'N');
            }

            using var overflow = new TcpClient();
            await overflow.ConnectAsync(IPAddress.Loopback, settings.Port, timeout.Token);
            (await overflow.GetStream().ReadAsync(new byte[1], timeout.Token)).Should().Be(0);
        }
        finally
        {
            foreach (var tcp in stalled)
                tcp.Dispose();
        }
    }

    [Fact]
    public async Task RefusesSslAndRejectsUnauthenticatedClients()
    {
        using var db = new PGLite();
        var settings = new NpgsqlConnectionStringBuilder(db.GetNpgsqlDataSource().ConnectionString);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        using (var tcp = new TcpClient())
        {
            await tcp.ConnectAsync(IPAddress.Loopback, settings.Port, timeout.Token);
            var stream = tcp.GetStream();
            await stream.WriteAsync(new byte[] { 0, 0, 0, 8 }, timeout.Token);
            await stream.WriteAsync(new byte[] { 4, 210, 22, 47 }, timeout.Token);
            var reply = new byte[1];
            await stream.ReadExactlyAsync(reply, timeout.Token);
            reply[0].Should().Be((byte)'N');
        }

        settings.Password = "wrong password";
        await using var client = new NpgsqlConnection(settings.ConnectionString);
        var login = () => client.OpenAsync(timeout.Token);
        (await login.Should().ThrowAsync<PostgresException>()).Which.SqlState.Should().Be("28P01");
    }
}
