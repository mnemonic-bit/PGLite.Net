using PGLiteNet.Binding;
using PGLiteNet.Protocol;

namespace PGLiteNet;

public sealed class PGLite : IDisposable
{
    private PgLiteWasmBinding? _binding;
    private bool _disposed;

    /// <summary>Executes SQL and returns the final statement's result, starting PostgreSQL if needed.</summary>
    public QueryResult Query(string sql)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var message = SimpleQueryProtocol.Encode(sql);
        LoadWasm();
        return SimpleQueryProtocol.Parse(_binding!.ExecProtocol(message));
    }

    public void LoadWasm()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_binding is not null) return;

        var binding = new PgLiteWasmBinding(Path.Combine(AppContext.BaseDirectory, "WASM"));
        try
        {
            binding.Boot();
            _binding = binding;
        }
        catch
        {
            binding.Dispose();
            throw;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _binding?.Dispose();
        _binding = null;
    }
}
