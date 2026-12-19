using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Text;

[assembly: InternalsVisibleTo("PGLite.Net.Npgsql")]

namespace PGLiteNet;

public sealed partial class PGLite
{
    private IDisposable? _wireBridge;
    private WireSession? _wireSession;
    private Exception? _wireFailure;

    internal T GetOrCreateWireBridge<T>(Func<T> create) where T : class, IDisposable
    {
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            return (T)(_wireBridge ??= create());
        }
    }

    internal WireSession OpenWireSession()
    {
        lock (_gate)
        {
            if (_wireSession is not null)
                throw new InvalidOperationException("The PostgreSQL session already has an active client.");
            if (QueryCore("").TransactionStatus != 'I')
                throw new InvalidOperationException("Commit or roll back the open transaction before opening an Npgsql connection.");

            var searchPath = QueryCore("SHOW search_path").Rows[0][0]!;
            // A freshly initialized temporary backend is left in information_schema.
            if (_storage.Kind == PGLiteStorage.Mode.Temporary && searchPath == "information_schema")
                QueryCore("SET search_path TO public");
            QueryCore("SET client_min_messages TO notice");
            var parameters = QueryCore("""
                SELECT name, setting FROM pg_catalog.pg_settings WHERE name IN (
                    'server_version', 'server_encoding', 'client_encoding', 'DateStyle',
                    'IntervalStyle', 'TimeZone', 'integer_datetimes', 'standard_conforming_strings'
                )
                """);
            return _wireSession = new(this, searchPath, parameters.Rows);
        }
    }

    internal sealed class WireSession(PGLite database, string searchPath, IReadOnlyList<string?[]> parameters) : IDisposable
    {
        private char? _status = 'I';
        internal bool IsIdle => _status == 'I';
        internal IReadOnlyList<string?[]> Parameters => parameters;

        internal byte[] Execute(ReadOnlySpan<byte> frame)
        {
            lock (database._gate)
            {
                ObjectDisposedException.ThrowIf(database._disposed || database._wireSession != this, this);
                _status = null;
                var response = database._binding!.ExecProtocol(frame);
                ReadOnlySpan<byte> remaining = response;
                while (remaining.Length >= 5)
                {
                    var length = BinaryPrimitives.ReadInt32BigEndian(remaining[1..]);
                    if (length < 4 || length >= remaining.Length)
                        throw new InvalidDataException("Invalid PostgreSQL response frame length.");
                    if (remaining[0] == 'Z' && length == 5)
                        _status = (char)remaining[5];
                    remaining = remaining[(1 + length)..];
                }
                if (!remaining.IsEmpty)
                    throw new InvalidDataException("Incomplete PostgreSQL response frame.");
                return response;
            }
        }

        public void Dispose()
        {
            lock (database._gate)
            {
                if (database._wireSession != this) return;
                try
                {
                    if (database._disposed) return;
                    if (_status is null)
                        Execute([(byte)'S', 0, 0, 0, 4]);
                    if (_status is 'T' or 'E')
                        database.QueryCore("ROLLBACK");
                    else if (!IsIdle)
                        throw new InvalidOperationException("PostgreSQL did not return to a synchronized state.");
                    database.QueryCore("DISCARD ALL");
                    var encoded = Convert.ToHexString(Encoding.UTF8.GetBytes(searchPath));
                    database.QueryCore($"SELECT pg_catalog.set_config('search_path', pg_catalog.convert_from(pg_catalog.decode('{encoded}', 'hex'), 'UTF8'), false)");
                }
                catch (Exception error)
                {
                    database._wireFailure = error;
                }
                finally
                {
                    database._wireSession = null;
                }
            }
        }
    }
}
