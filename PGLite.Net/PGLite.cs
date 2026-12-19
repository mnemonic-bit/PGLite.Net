using PGLiteNet.Binding;
using PGLiteNet.Protocol;

namespace PGLiteNet;

public sealed partial class PGLite : IDisposable
{
    private readonly PGLiteStorage _storage;
    private readonly object _gate = new();
    private PgLiteWasmBinding? _binding;
    private bool _disposed;

    public PGLite() : this(PGLiteStorage.Temporary) { }

    /// <summary>Configures storage before PostgreSQL starts.</summary>
    public PGLite(PGLiteStorage storage)
    {
        ArgumentNullException.ThrowIfNull(storage);
        _storage = storage;
    }

    /// <summary>Executes SQL and returns the final statement's result, starting PostgreSQL if needed.</summary>
    public QueryResult Query(string sql)
    {
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_wireSession is not null)
                throw new InvalidOperationException("Close the Npgsql connection before calling Query.");
            return QueryCore(sql);
        }
    }

    private QueryResult QueryCore(string sql)
    {
        var message = SimpleQueryProtocol.Encode(sql);
        LoadWasm();
        return SimpleQueryProtocol.Parse(_binding!.ExecProtocol(message));
    }

    public void LoadWasm()
    {
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_wireFailure is not null)
                throw new InvalidOperationException("The PostgreSQL session could not be reset. Dispose this PGLite instance.", _wireFailure);
            if (_binding is not null) return;

            var binding = new PgLiteWasmBinding(Path.Combine(AppContext.BaseDirectory, "WASM"), _storage);
            try
            {
                binding.Boot();
                if (_storage.Kind == PGLiteStorage.Mode.Temporary)
                {
                    SimpleQueryProtocol.Parse(binding.ExecProtocol(SimpleQueryProtocol.Encode("SET search_path TO public")));
                }
                else
                {
                    // PostgreSQL skips database and role settings in single-user mode.
                    SimpleQueryProtocol.Parse(binding.ExecProtocol(SimpleQueryProtocol.Encode("""
                        SELECT pg_catalog.set_config('search_path', COALESCE((
                            SELECT pg_catalog.substr(config, 13)
                            FROM pg_catalog.pg_db_role_setting
                            CROSS JOIN LATERAL pg_catalog.unnest(setconfig) AS guc(config)
                            WHERE setdatabase IN (0, (SELECT oid FROM pg_catalog.pg_database WHERE datname = current_database()))
                              AND setrole IN (0, (SELECT oid FROM pg_catalog.pg_roles WHERE rolname = session_user))
                              AND pg_catalog.starts_with(config, 'search_path=')
                            ORDER BY setrole <> 0 DESC, setdatabase <> 0 DESC
                            LIMIT 1
                        ), 'public'), false)
                        """)));
                }
                _binding = binding;
            }
            catch
            {
                binding.Dispose();
                throw;
            }
        }
    }

    /// <summary>Writes a gzip-compressed PGDATA tar archive to the configured hybrid path.</summary>
    /// <remarks>
    /// Saving requires an idle transaction state and checkpoints PostgreSQL while excluding other queries.
    /// The archive contains committed, WAL-backed data. It is flushed before atomically replacing the
    /// previous archive on the same filesystem. The destination directory must already exist.
    /// Changes made after saving are not included.
    /// </remarks>
    /// <exception cref="InvalidOperationException">This is not a hybrid instance, or a transaction is open
    /// (including a failed transaction awaiting rollback).</exception>
    /// <exception cref="IOException">Saving failed, for example because a Windows reader holds an
    /// incompatible lock. If replacement fails, the existing archive remains unchanged.</exception>
    public void SaveToDisk()
    {
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_storage.Kind != PGLiteStorage.Mode.Hybrid)
                throw new InvalidOperationException("Saving is only available in hybrid storage mode.");
            if (!(_wireSession?.IsIdle ?? (QueryCore("").TransactionStatus == 'I')))
                throw new InvalidOperationException("Commit or roll back the open transaction before saving.");
            QueryCore("CHECKPOINT");
            _binding!.Save(_storage.Path!);
        }
    }

    public void Dispose()
    {
        IDisposable? wireBridge = null;
        try
        {
            lock (_gate)
            {
                if (_disposed) return;
                _disposed = true;
                wireBridge = _wireBridge;
                _binding?.Dispose();
                _binding = null;
            }
        }
        finally
        {
            wireBridge?.Dispose();
        }
    }
}
