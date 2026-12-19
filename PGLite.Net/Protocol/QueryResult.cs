namespace PGLiteNet;

public sealed record QueryField(
    string Name,
    uint TableOid,
    short ColumnAttributeNumber,
    uint TypeOid,
    short TypeSize,
    int TypeModifier,
    short FormatCode);

public sealed record PostgresNotice(string? Severity, string? SqlState, string Message, string? Detail);

/// <summary>The final statement's result and metadata received during the query.</summary>
public sealed record QueryResult(
    IReadOnlyList<QueryField> Fields,
    IReadOnlyList<string?[]> Rows,
    string? CommandTag,
    bool IsEmptyQuery,
    char TransactionStatus,
    IReadOnlyList<PostgresNotice> Notices,
    IReadOnlyDictionary<string, string> ParameterStatus)
{
    /// <summary>Raw COPY TO STDOUT payloads in the order PostgreSQL sent them.</summary>
    public IReadOnlyList<byte[]> CopyData { get; init; } = [];
}
