using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using Npgsql;

namespace PGLiteNet;

internal sealed class PGLiteWireBridge : IDisposable
{
    private const string DatabaseName = "template1";
    private const string UserName = "postgres";
    private const int MaxFrameLength = 64 * 1024 * 1024;
    private const int MaxAuthenticatingClients = 16;
    private readonly PGLite _database;
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource _stopping = new();
    private readonly SemaphoreSlim _sessionSlot = new(1);
    private readonly SemaphoreSlim _authenticationSlots = new(MaxAuthenticatingClients, MaxAuthenticatingClients);
    private readonly string _password = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    private readonly Task _server;

    internal PGLiteWireBridge(PGLite database)
    {
        _database = database;
        try
        {
            database.LoadWasm();
            _listener.Start();
            var settings = new NpgsqlConnectionStringBuilder
            {
                Host = IPAddress.Loopback.ToString(),
                Port = ((IPEndPoint)_listener.LocalEndpoint).Port,
                Database = DatabaseName,
                Username = UserName,
                Password = _password,
                SslMode = SslMode.Disable,
                GssEncryptionMode = GssEncryptionMode.Disable,
                Pooling = false,
                CancellationTimeout = -1,
            };
            DataSource = NpgsqlDataSource.Create(settings.ConnectionString);
            _server = Task.Run(ServeAsync);
        }
        catch
        {
            _listener.Stop();
            _stopping.Dispose();
            _sessionSlot.Dispose();
            _authenticationSlots.Dispose();
            throw;
        }
    }

    internal NpgsqlDataSource DataSource { get; }

    private async Task ServeAsync()
    {
        var stopping = _stopping.Token;
        var clients = new HashSet<Task>();
        try
        {
            while (!stopping.IsCancellationRequested)
            {
                var client = await _listener.AcceptTcpClientAsync(stopping).ConfigureAwait(false);
                if (!_authenticationSlots.Wait(0))
                {
                    client.Dispose();
                    continue;
                }
                clients.RemoveWhere(task => task.IsCompletedSuccessfully);
                clients.Add(Task.Run(() => HandleClientAsync(client, stopping)));
            }
        }
        catch (OperationCanceledException) when (stopping.IsCancellationRequested)
        {
        }
        finally
        {
            await Task.WhenAll(clients).ConfigureAwait(false);
        }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken stopping)
    {
        using (client)
        {
            try
            {
                NetworkStream stream;
                try
                {
                    client.NoDelay = true;
                    stream = client.GetStream();
                    using var startup = CancellationTokenSource.CreateLinkedTokenSource(stopping);
                    startup.CancelAfter(TimeSpan.FromSeconds(15));
                    if (!await AuthenticateAsync(stream, startup.Token).ConfigureAwait(false)) return;
                }
                finally
                {
                    _authenticationSlots.Release();
                }

                using var queued = CancellationTokenSource.CreateLinkedTokenSource(stopping);
                var available = _sessionSlot.WaitAsync(queued.Token);
                var monitor = available.IsCompleted ? Task.CompletedTask : WatchQueuedClientAsync(client.Client, queued);
                try
                {
                    await available.ConfigureAwait(false);
                }
                finally
                {
                    await queued.CancelAsync().ConfigureAwait(false);
                    await monitor.ConfigureAwait(false);
                }

                try
                {
                    await ServeSessionAsync(stream, stopping).ConfigureAwait(false);
                }
                finally
                {
                    _sessionSlot.Release();
                }
            }
            catch (Exception error) when (error is InvalidDataException or IOException or SocketException or
                OperationCanceledException or ObjectDisposedException)
            {
            }
        }
    }

    private static async Task WatchQueuedClientAsync(Socket socket, CancellationTokenSource queued)
    {
        try
        {
            // The client must wait for ReadyForQuery before sending more frames.
            await socket.ReceiveAsync(new byte[1].AsMemory(), SocketFlags.Peek, queued.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (queued.IsCancellationRequested)
        {
            return;
        }
        catch (SocketException)
        {
        }

        await queued.CancelAsync().ConfigureAwait(false);
    }

    private async Task ServeSessionAsync(NetworkStream stream, CancellationToken stopping)
    {
        PGLite.WireSession session;
        try
        {
            session = _database.OpenWireSession();
        }
        catch (InvalidOperationException)
        {
            await WriteErrorAsync(stream, "55000", "The embedded PostgreSQL session is unavailable.", stopping)
                .ConfigureAwait(false);
            return;
        }

        using (session)
        {
            await stream.WriteAsync(Message('R', [0, 0, 0, 0]), stopping).ConfigureAwait(false);
            foreach (var parameter in session.Parameters)
                await stream.WriteAsync(Message('S', Encoding.UTF8.GetBytes($"{parameter[0]}\0{parameter[1]}\0")), stopping)
                    .ConfigureAwait(false);
            await stream.WriteAsync(Message('Z', [(byte)'I']), stopping).ConfigureAwait(false);

            while (await ReadMessageAsync(stream, true, MaxFrameLength, stopping).ConfigureAwait(false) is { } frame)
            {
                if (frame[0] == 'X') return;
                if (frame[0] is not ((byte)'Q' or (byte)'P' or (byte)'B' or (byte)'D' or
                    (byte)'E' or (byte)'C' or (byte)'H' or (byte)'S')) return;
                var response = session.Execute(frame);
                if (response.Length > 0)
                    await stream.WriteAsync(response, stopping).ConfigureAwait(false);
            }
        }
    }

    private async Task<bool> AuthenticateAsync(NetworkStream stream, CancellationToken cancellation)
    {
        byte[]? packet;
        while ((packet = await ReadMessageAsync(stream, false, 10_000, cancellation).ConfigureAwait(false)) is { Length: >= 8 })
        {
            var code = BinaryPrimitives.ReadInt32BigEndian(packet.AsSpan(4));
            if (packet.Length == 8 && code is 80877103 or 80877104)
            {
                await stream.WriteAsync(new byte[] { (byte)'N' }, cancellation).ConfigureAwait(false);
                continue;
            }
            if (code != 196608) return false;
            break;
        }
        if (packet is not { Length: > 8 }) return false;

        await stream.WriteAsync(Message('R', [0, 0, 0, 3]), cancellation).ConfigureAwait(false);
        var password = await ReadMessageAsync(stream, true, 1024, cancellation).ConfigureAwait(false);
        if (password is not { Length: > 5 } || password[0] != 'p' ||
            !CryptographicOperations.FixedTimeEquals(password.AsSpan(5), Encoding.ASCII.GetBytes(_password + "\0")))
        {
            await WriteErrorAsync(stream, "28P01", "Invalid PGLite bridge password.", cancellation).ConfigureAwait(false);
            return false;
        }

        var settings = Encoding.UTF8.GetString(packet, 8, packet.Length - 8).Split('\0');
        string? user = null;
        string? database = null;
        for (var i = 0; i + 1 < settings.Length && settings[i].Length > 0; i += 2)
        {
            if (settings[i] == "user") user = settings[i + 1];
            if (settings[i] == "database") database = settings[i + 1];
        }
        if (user != UserName || database != DatabaseName)
        {
            await WriteErrorAsync(stream, "28000", "This PGLite bridge serves only its configured user and database.", cancellation)
                .ConfigureAwait(false);
            return false;
        }
        return true;
    }

    private static async ValueTask<byte[]?> ReadMessageAsync(
        NetworkStream stream, bool tagged, int maxLength, CancellationToken cancellation)
    {
        var offset = tagged ? 1 : 0;
        var header = new byte[4 + offset];
        if (await stream.ReadAsync(header.AsMemory(0, 1), cancellation).ConfigureAwait(false) == 0) return null;
        await stream.ReadExactlyAsync(header.AsMemory(1), cancellation).ConfigureAwait(false);
        var length = BinaryPrimitives.ReadInt32BigEndian(header.AsSpan(offset));
        if (length < 4 || length > maxLength)
            throw new InvalidDataException("Invalid PostgreSQL request frame length.");
        var frame = new byte[offset + length];
        header.CopyTo(frame, 0);
        await stream.ReadExactlyAsync(frame.AsMemory(header.Length), cancellation).ConfigureAwait(false);
        return frame;
    }

    private static byte[] Message(char tag, ReadOnlySpan<byte> body)
    {
        var frame = new byte[5 + body.Length];
        frame[0] = (byte)tag;
        BinaryPrimitives.WriteInt32BigEndian(frame.AsSpan(1), sizeof(int) + body.Length);
        body.CopyTo(frame.AsSpan(5));
        return frame;
    }

    private static ValueTask WriteErrorAsync(NetworkStream stream, string code, string message, CancellationToken cancellation) =>
        stream.WriteAsync(Message('E', Encoding.UTF8.GetBytes($"SFATAL\0VFATAL\0C{code}\0M{message}\0\0")), cancellation);

    public void Dispose()
    {
        _stopping.Cancel();
        try
        {
            _server.GetAwaiter().GetResult();
        }
        finally
        {
            _listener.Stop();
            _stopping.Dispose();
            _sessionSlot.Dispose();
            _authenticationSlots.Dispose();
            DataSource.Dispose();
        }
    }
}
