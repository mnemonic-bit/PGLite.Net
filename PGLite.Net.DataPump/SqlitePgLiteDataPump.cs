using System.Globalization;
using System.Text;
using Microsoft.Data.Sqlite;
using static PGLiteNet.DataPump.PostgresSql;

namespace PGLiteNet.DataPump;

public sealed class SqlitePgLiteDataPump(SqlitePgLiteDataPumpOptions? options = null)
{
    private readonly SqlitePgLiteDataPumpOptions _options = options ?? new();

    /// <summary>Copies selected tables into the target's public schema in one transaction.</summary>
    /// <remarks>The caller must have exclusive use of the target during the pump. The target
    /// must be idle and may not already contain the tables being copied.</remarks>
    public async Task PumpAsync(string sqlitePath, PGLite target, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sqlitePath);
        ArgumentNullException.ThrowIfNull(target);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(_options.BatchSize);

        await using var source = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = Path.GetFullPath(sqlitePath),
            Mode = SqliteOpenMode.ReadOnly,
            Pooling = false
        }.ToString());
        await source.OpenAsync(cancellationToken);
        using var sourceTransaction = source.BeginTransaction(deferred: true);
        var tables = await SqliteTable.ReadAsync(sourceTransaction, _options.TableFilter, cancellationToken);
        var byName = tables.ToDictionary(table => SqliteName(table.Name));
        var ordered = DependencyOrder(tables, byName);

        cancellationToken.ThrowIfCancellationRequested();
        if (target.Query("").TransactionStatus != 'I')
            throw new InvalidOperationException("Commit or roll back the target's open transaction before pumping.");
        target.Query("BEGIN");
        try
        {
            foreach (var table in ordered)
            {
                cancellationToken.ThrowIfCancellationRequested();
                CreateTable(table, sourceTransaction, target);
                await CopyRowsAsync(table, sourceTransaction, target, cancellationToken);
            }

            foreach (var table in ordered)
            {
                cancellationToken.ThrowIfCancellationRequested();
                CreateIndexes(table, target);
            }
            foreach (var table in ordered)
            {
                cancellationToken.ThrowIfCancellationRequested();
                AddForeignKeys(table, byName, target);
                ResetIdentity(table, target);
            }
            cancellationToken.ThrowIfCancellationRequested();
            target.Query("COMMIT");
        }
        catch (Exception failure)
        {
            try
            {
                target.Query("ROLLBACK");
            }
            catch (Exception rollbackFailure)
            {
                throw new AggregateException("Pumping and rolling back the target both failed.", failure, rollbackFailure);
            }
            throw;
        }
    }

    /// <summary>Creates a gzip-compressed PGLite archive. An existing destination is never overwritten.</summary>
    public async Task PumpToArchiveAsync(string sqlitePath, string archivePath, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(archivePath);
        var destination = Path.GetFullPath(archivePath);
        if (File.Exists(destination) || Directory.Exists(destination))
            throw new IOException($"Archive destination already exists: '{destination}'.");
        var directory = Path.GetDirectoryName(destination)!;
        if (!Directory.Exists(directory))
            throw new DirectoryNotFoundException($"Archive destination directory does not exist: '{directory}'.");
        var staging = Path.Combine(directory, $".pglite-pump-{Guid.NewGuid():N}.tar.gz");
        try
        {
            using (var target = new PGLite(PGLiteStorage.Hybrid(staging)))
            {
                await PumpAsync(sqlitePath, target, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                target.SaveToDisk();
            }
            cancellationToken.ThrowIfCancellationRequested();
            File.Move(staging, destination, overwrite: false);
        }
        finally
        {
            if (File.Exists(staging))
                File.Delete(staging);
        }
    }

    private static List<SqliteTable> DependencyOrder(
        IReadOnlyList<SqliteTable> tables, Dictionary<string, SqliteTable> byName)
    {
        var visited = new HashSet<SqliteTable>();
        var ordered = new List<SqliteTable>();
        foreach (var table in tables)
            Visit(table);
        return ordered;

        void Visit(SqliteTable table)
        {
            if (!visited.Add(table))
                return;
            foreach (var key in table.ForeignKeys)
            {
                if (byName.TryGetValue(SqliteName(key.ParentTable), out var parent))
                    Visit(parent);
            }
            ordered.Add(table);
        }
    }

    private static void CreateTable(SqliteTable table, SqliteTransaction source, PGLite target)
    {
        var definitions = new List<string>();
        foreach (var column in table.Columns)
        {
            var type = column.TargetType;
            var definition = Identifier(column.Name) + " " + type;
            if (type == "text")
                definition += " COLLATE pg_catalog.\"C\"";
            if (column == table.Identity)
                definition += " GENERATED BY DEFAULT AS IDENTITY";
            else if (column.Default is not null)
            {
                try
                {
                    definition += " DEFAULT " + Default(column.Default, type, source);
                }
                catch (NotSupportedException ex)
                {
                    throw new NotSupportedException($"Cannot migrate the default for '{table.Name}.{column.Name}'. {ex.Message}", ex);
                }
            }
            if (column.NotNull)
                definition += " NOT NULL";
            definitions.Add(definition);
        }
        if (table.PrimaryKey.Length > 0)
            definitions.Add($"PRIMARY KEY ({Identifiers(table.PrimaryKey.Select(column => column.Name))})");
        target.Query($"CREATE TABLE {Table(table.Name)} ({string.Join(", ", definitions)})");
    }

    private async Task CopyRowsAsync(
        SqliteTable table, SqliteTransaction source, PGLite target, CancellationToken cancellationToken)
    {
        var columns = Identifiers(table.Columns.Select(column => column.Name));
        using var command = SqliteTable.Command(source, $"SELECT {columns} FROM main.{Identifier(table.Name)}");
        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var insert = $"INSERT INTO {Table(table.Name)} ({columns}) VALUES ";
        var batch = new StringBuilder(insert);
        var types = table.Columns.Select(column => column.TargetType).ToArray();
        var batchRows = 0;
        long copiedRows = 0;

        while (await reader.ReadAsync(cancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();
            batch.Append(batchRows == 0 ? "(" : ", (");
            for (var i = 0; i < types.Length; i++)
            {
                if (i != 0)
                    batch.Append(", ");
                try
                {
                    batch.Append(Value(reader.GetValue(i), types[i]));
                }
                catch (NotSupportedException ex)
                {
                    throw new NotSupportedException($"Cannot migrate a value in '{table.Name}.{table.Columns[i].Name}'. {ex.Message}", ex);
                }
            }
            batch.Append(')');
            if (++batchRows == _options.BatchSize)
                Flush();
        }
        if (batchRows > 0)
            Flush();

        void Flush()
        {
            cancellationToken.ThrowIfCancellationRequested();
            target.Query(batch.ToString());
            copiedRows += batchRows;
            _options.Progress?.Invoke(new(table.Name, copiedRows));
            batchRows = 0;
            batch.Clear().Append(insert);
        }
    }

    private static void CreateIndexes(SqliteTable table, PGLite target)
    {
        foreach (var index in table.Indexes.Where(index => !index.PrimaryKey))
        {
            var unique = index.Unique ? "UNIQUE " : "";
            var columns = string.Join(", ", index.Columns.Select(column =>
                Identifier(column.Name) + (column.Descending ? " DESC NULLS LAST" : " ASC NULLS FIRST")));
            target.Query($"CREATE {unique}INDEX ON {Table(table.Name)} ({columns})");
        }
    }

    private void AddForeignKeys(SqliteTable table, Dictionary<string, SqliteTable> byName, PGLite target)
    {
        foreach (var key in table.ForeignKeys)
        {
            if (!byName.TryGetValue(SqliteName(key.ParentTable), out var parent))
            {
                if (_options.TableFilter is not null)
                    continue;
                throw new NotSupportedException($"Foreign key on '{table.Name}' references missing table '{key.ParentTable}'.");
            }

            var children = key.Columns.Select(column => ResolveColumn(table, column.Child)).ToArray();
            var implicitParentKey = key.Columns.All(column => column.Parent is null);
            var parents = implicitParentKey
                ? parent.PrimaryKey
                : key.Columns.Select(column => ResolveColumn(parent, column.Parent!)).ToArray();
            if (children.Length == parents.Length &&
                children.Zip(parents).Any(pair => !ForeignKeyTypesAreCompatible(pair.First.TargetType, pair.Second.TargetType)))
                continue;

            var parentColumns = implicitParentKey ? "" : $" ({Identifiers(parents.Select(column => column.Name))})";
            target.Query($"ALTER TABLE {Table(table.Name)} ADD FOREIGN KEY ({Identifiers(children.Select(column => column.Name))}) " +
                $"REFERENCES {Table(parent.Name)}{parentColumns} ON UPDATE {Action(key.OnUpdate)} ON DELETE {Action(key.OnDelete)}");
        }
    }

    private static bool ForeignKeyTypesAreCompatible(string child, string parent) =>
        child == parent || (child, parent) is
            ("bigint", "numeric" or "double precision") or ("numeric", "double precision");

    private static void ResetIdentity(SqliteTable table, PGLite target)
    {
        if (table.Identity is not { } identity)
            return;
        var tableName = Table(table.Name);
        var column = Identifier(identity.Name);
        var sequence = $"pg_catalog.pg_get_serial_sequence({Literal(tableName)}, {Literal(identity.Name)})";
        var highWater = table.Sequence.ToString(CultureInfo.InvariantCulture);
        target.Query($"SELECT pg_catalog.setval({sequence}, GREATEST(1, high), high >= 1) " +
            $"FROM (SELECT GREATEST(MAX({column}), {highWater}::bigint) AS high FROM {tableName}) AS state");
    }

    private static string Identifiers(IEnumerable<string> names) => string.Join(", ", names.Select(Identifier));

    private static string SqliteName(string name) =>
        string.Concat(name.Select(c => c is >= 'A' and <= 'Z' ? char.ToLowerInvariant(c) : c));

    private static SqliteColumn ResolveColumn(SqliteTable table, string name) =>
        table.Columns.FirstOrDefault(column => SqliteName(column.Name) == SqliteName(name))
        ?? throw new NotSupportedException($"Column '{name}' not found in referenced table '{table.Name}'.");

    private static string Action(string action) => action switch
    {
        "NO ACTION" or "RESTRICT" or "SET NULL" or "SET DEFAULT" or "CASCADE" => action,
        _ => throw new NotSupportedException($"Unsupported SQLite foreign key action: {action}")
    };
}
