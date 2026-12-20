using Microsoft.Data.Sqlite;

namespace PGLiteNet.DataPump;

internal sealed record SqliteColumn(string Name, string DeclaredType, bool NotNull, string? Default, int PrimaryKeyOrder)
{
    public string TargetType => PostgresSql.TargetType(DeclaredType);
}

internal sealed record SqliteIndex(string Name, bool Unique, bool PrimaryKey, bool Partial)
{
    public List<(string Name, bool Descending)> Columns { get; } = [];
}

internal sealed record SqliteForeignKey(string ParentTable, string OnUpdate, string OnDelete)
{
    public List<(string Child, string? Parent)> Columns { get; } = [];
}

internal sealed class SqliteTable(string name)
{
    public string Name { get; } = name;
    public List<SqliteColumn> Columns { get; } = [];
    public List<SqliteIndex> Indexes { get; } = [];
    public List<SqliteForeignKey> ForeignKeys { get; } = [];
    public SqliteColumn[] PrimaryKey { get; private set; } = [];
    public SqliteColumn? Identity { get; private set; }
    public long Sequence { get; private set; }

    public static async Task<IReadOnlyList<SqliteTable>> ReadAsync(
        SqliteTransaction transaction, Func<string, bool>? filter, CancellationToken cancellationToken)
    {
        var tables = new List<SqliteTable>();
        var hasSequence = false;
        using (var command = Command(transaction,
            """
            SELECT name FROM pragma_table_list
            WHERE schema = 'main' AND type = 'table' ORDER BY name
            """))
        using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                var name = reader.GetString(0);
                hasSequence |= name == "sqlite_sequence";
                if (!name.StartsWith("sqlite_", StringComparison.Ordinal) && (filter is null || filter(name)))
                    tables.Add(new(name));
            }
        }

        foreach (var table in tables)
            await table.ReadDetailsAsync(transaction, hasSequence, cancellationToken);

        return tables;
    }

    private async Task ReadDetailsAsync(SqliteTransaction transaction, bool hasSequence, CancellationToken cancellationToken)
    {
        using (var command = Command(transaction,
            """
            SELECT name, type, "notnull", dflt_value, pk, hidden
            FROM pragma_table_xinfo($name, 'main') ORDER BY cid
            """, Name))
        using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                if (reader.GetInt32(5) != 0)
                    throw new NotSupportedException($"Generated or hidden column '{Name}.{reader.GetString(0)}' is not supported.");
                Columns.Add(new(reader.GetString(0), reader.GetString(1), reader.GetBoolean(2),
                    reader.IsDBNull(3) ? null : reader.GetString(3), reader.GetInt32(4)));
            }
        }

        using (var command = Command(transaction,
            """
            SELECT name, "unique", origin, partial FROM pragma_index_list($name, 'main') ORDER BY seq
            """, Name))
        using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
                Indexes.Add(new(reader.GetString(0), reader.GetBoolean(1), reader.GetString(2) == "pk", reader.GetBoolean(3)));
        }

        foreach (var index in Indexes)
        {
            if (index.Partial)
                throw new NotSupportedException($"Partial index '{index.Name}' is not supported.");
            using var command = Command(transaction,
                """
                SELECT name, "desc", coll FROM pragma_index_xinfo($name, 'main')
                WHERE "key" = 1 ORDER BY seqno
                """, index.Name);
            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                if (reader.IsDBNull(0) || !reader.GetString(2).Equals("BINARY", StringComparison.OrdinalIgnoreCase))
                    throw new NotSupportedException($"Index '{index.Name}' uses an unsupported expression or collation.");
                index.Columns.Add((reader.GetString(0), reader.GetBoolean(1)));
            }
        }

        PrimaryKey = Columns.Where(column => column.PrimaryKeyOrder > 0).OrderBy(column => column.PrimaryKeyOrder).ToArray();
        if (PrimaryKey is [var key] && key.DeclaredType.Equals("INTEGER", StringComparison.OrdinalIgnoreCase)
            && !Indexes.Any(index => index.PrimaryKey))
        {
            Identity = key;
            if (hasSequence)
            {
                using var command = Command(transaction,
                    "SELECT seq FROM main.sqlite_sequence WHERE name = $name", Name);
                Sequence = (long?)await command.ExecuteScalarAsync(cancellationToken) ?? 0;
            }
        }

        using (var command = Command(transaction,
            """
            SELECT id, "table", "from", "to", on_update, on_delete
            FROM pragma_foreign_key_list($name, 'main') ORDER BY id, seq
            """, Name))
        using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            var previousId = -1;
            while (await reader.ReadAsync(cancellationToken))
            {
                var id = reader.GetInt32(0);
                if (id != previousId)
                {
                    ForeignKeys.Add(new(reader.GetString(1), reader.GetString(4), reader.GetString(5)));
                    previousId = id;
                }
                ForeignKeys[^1].Columns.Add((reader.GetString(2), reader.IsDBNull(3) ? null : reader.GetString(3)));
            }
        }
    }

    internal static SqliteCommand Command(SqliteTransaction transaction, string sql, string? name = null)
    {
        var command = transaction.Connection!.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        if (name is not null)
            command.Parameters.AddWithValue("$name", name);
        return command;
    }
}
