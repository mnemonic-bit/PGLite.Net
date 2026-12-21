---
title: Import from SQLite
---

[Documentation home]({{ '/' | relative_url }})

# Import from SQLite

`PGLite.Net.DataPump` copies tables from a SQLite database file into an
embedded PostgreSQL database. Reference the package from a source that
carries it, or reference its project from a local clone:

```sh
dotnet add package PGLite.Net.DataPump
```

To create a new gzip-compressed PGDATA archive and open it (assuming the
SQLite source contains a table named `items`):

```csharp
using PGLiteNet;
using PGLiteNet.DataPump;

var pump = new SqlitePgLiteDataPump(new()
{
    Progress = batch => Console.WriteLine($"{batch.TableName}: {batch.RowsCopied} rows")
});

await pump.PumpToArchiveAsync("source.sqlite", "database.tar.gz");

using var db = new PGLite(PGLiteStorage.Hybrid("database.tar.gz"));
var result = db.Query("""SELECT * FROM public."items" """);
```

The archive's parent directory must already exist, and the pump won't
overwrite an existing archive. To import into a running PGLite instance,
call `await pump.PumpAsync("source.sqlite", db)` instead. Give the pump
exclusive use of an idle target that doesn't already contain the selected
tables. It reads a consistent, read-only SQLite snapshot and creates the
tables in PostgreSQL's `public` schema in one transaction. Use `TableFilter`
to select tables, and `BatchSize` to configure the number of rows in each
batch. Progress is per table and does not mean the transaction has committed.

The pump copies ordinary tables, rows, primary keys, supported column defaults,
ordinary column indexes, and compatible foreign keys. It does not migrate
views, virtual tables, triggers, or CHECK constraints. SQLite allows values
that PostgreSQL won't accept for a given column type; incompatible values
fail the import and roll back. See the [DataPump README](https://github.com/mnemonic-bit/PGLite.Net/blob/HEAD/PGLite.Net.DataPump/README.md)
for the exact type mappings and schema limitations.
