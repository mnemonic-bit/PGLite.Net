namespace PGLiteNet.DataPump;

public sealed class SqlitePgLiteDataPumpOptions
{
    /// <summary>Receives each source table name. Null includes all ordinary tables.</summary>
    public Func<string, bool>? TableFilter { get; init; }

    /// <summary>Maximum number of rows per INSERT statement.</summary>
    public int BatchSize { get; init; } = 500;

    /// <summary>Called after each inserted batch, before the transaction is committed.</summary>
    public Action<SqlitePgLiteDataPumpProgress>? Progress { get; init; }
}

public sealed record SqlitePgLiteDataPumpProgress(string TableName, long RowsCopied);
