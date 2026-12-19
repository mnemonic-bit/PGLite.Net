namespace PGLiteNet;

/// <summary>An error reported by PostgreSQL while executing a query.</summary>
public sealed class PGLiteException : Exception
{
    public string? Severity { get; }
    public string? SqlState { get; }
    public string? Detail { get; }

    internal PGLiteException(PostgresNotice error)
        : base(error.Message)
    {
        Severity = error.Severity;
        SqlState = error.SqlState;
        Detail = error.Detail;
    }
}
