# PGLite.Net.DataPump

Convert a SQLite database file into an embedded PostgreSQL database or a
gzip-compressed PGDATA archive that PGLite.Net can reopen. Requires .NET 10.

    dotnet add package PGLite.Net.DataPump

~~~csharp
using PGLiteNet;
using PGLiteNet.DataPump;

var pump = new SqlitePgLiteDataPump(new()
{
    BatchSize = 500,
    Progress = batch => Console.WriteLine($"{batch.TableName}: {batch.RowsCopied} rows")
});

await pump.PumpToArchiveAsync("source.sqlite", "database.tar.gz");

using var database = new PGLiteNet.PGLite(PGLiteStorage.Hybrid("database.tar.gz"));
var result = database.Query("""SELECT * FROM public."items" """);
~~~

To use a temporary or disk-backed PGLite instance instead, configure it as usual
and call `PumpAsync("source.sqlite", database)`. The pump reads a consistent,
read-only snapshot and creates the selected tables in the target's `public`
schema in one transaction. Use an idle target exclusively for the duration of
the operation. The archive method requires an existing destination directory and
will not overwrite an existing file. Progress counts are per table and are
reported before commit. Cancellation is checked between reads and batches; it
does not interrupt a PostgreSQL statement already running.

### What is migrated

- Ordinary tables, rows, column names and nullability, primary keys, and
  compatible literal defaults. SQLite's `CURRENT_DATE`, `CURRENT_TIME` and
  `CURRENT_TIMESTAMP` defaults are supported for text columns.
- Ordinary and unique column indexes (PostgreSQL generates the index names).
  Foreign keys and their update/delete actions are added after loading, including
  cyclic relationships. If a `TableFilter` excludes a referenced table, its
  foreign keys from included tables are omitted.
- SQLite `INTEGER PRIMARY KEY` rowid aliases become `bigint` identities.
  Sequences are initialized from the copied IDs and SQLite's AUTOINCREMENT
  high-water mark where present.

SQLite INTEGER, TEXT, BLOB (including no declared type), REAL and NUMERIC
affinities map to PostgreSQL `bigint`, `text`, `bytea`, `double precision`
and `numeric`. Explicit BOOL/BOOLEAN declarations map to `boolean` (0/1 and
true/false); DATE/DATETIME/TIME/TIMESTAMP declarations map to `text` to avoid
assuming how SQLite represents dates. PostgreSQL uses a fixed type per column:
incompatible SQLite storage classes (for example, text in an integer or
untyped column) cause conversion to fail and roll back. PostgreSQL also
requires all primary-key columns to be non-null and cannot store NUL in text.

Views, virtual tables, triggers, CHECK constraints, and foreign-key deferral
settings are not migrated. Generated columns, expression defaults other than
the supported time keywords, partial/expression indexes, and indexes using
non-BINARY collations are rejected. Custom column collations and SQLite-specific
conflict algorithms are not reproduced.
Foreign keys are omitted if PostgreSQL cannot enforce a constraint between the
mapped types. Across numeric types, a `bigint` child can reference `numeric` or
`double precision`, and a `numeric` child can reference `double precision`.
PostgreSQL does not support the reverse directions for foreign keys.
