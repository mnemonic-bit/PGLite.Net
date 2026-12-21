---
title: Get started
---

[Documentation home]({{ '/' | relative_url }})

# Get started

Use the .NET 10 SDK. From your application directory, install the core package
and one PostgreSQL engine from a NuGet source that carries them:

```sh
dotnet add package PGLite.Net
dotnet add package PGLite.Net.Engine.Postgres17 --version 17.5.0
```

The engine reference in your `.csproj` selects the PostgreSQL major, not your
C# code. Add one engine even when using EF Core, Npgsql, or DataPump.

The repository does not currently publish its packages to NuGet.org. To create
both packages locally, run this from a clone of the repository:

```sh
dotnet pack PGLite.Net/PGLite.Net.csproj -c Release -o ./packages
dotnet pack PGLite.Net.Engine.Postgres17/PGLite.Net.Engine.Postgres17.csproj -c Release -o ./packages
```

Add the resulting `packages` directory to your application's NuGet sources
(or reference both projects directly with `dotnet add reference`).

## Run a query

```csharp
using PGLiteNet;

using var db = new PGLite();
db.Query("CREATE TABLE items (id integer PRIMARY KEY, label text)");
db.Query("INSERT INTO items VALUES (1, 'café'), (2, NULL)");

var result = db.Query("SELECT id, label FROM items ORDER BY id");
foreach (var row in result.Rows)
    Console.WriteLine($"{row[0]}: {row[1] ?? "NULL"}");
```

`Query` starts PostgreSQL on first use; call `LoadWasm()` to start it
explicitly. `QueryResult` includes column metadata, text rows (`null` for SQL
`NULL`), a command tag, notices, and any `COPY ... TO STDOUT` data. If you send
several statements in one string, you get the final statement's result.
PostgreSQL errors are reported as `PGLiteException`, with details such as
`SqlState`. Use the direct API for fixed SQL; for user inputs, bind parameters
with [Npgsql]({{ '/ef-core.html#use-npgsql-directly' | relative_url }}).

## Keep your data

| Storage | How to use it | What persists |
| --- | --- | --- |
| Temporary | `new PGLite()` | Nothing after disposal. Each instance starts fresh. |
| Disk | `new PGLite(PGLiteStorage.Disk("./database"))` | PostgreSQL uses `./database/pgdata` directly; no separate save is needed. |
| Hybrid | `new PGLite(PGLiteStorage.Hybrid("./database.tar.gz"))` | The database loads from the archive (or starts fresh if it is missing) and changes persist only when you call `SaveToDisk()`. |

Only one instance may open a disk directory at a time. Don't edit its files
or open them in another PostgreSQL process. For hybrid storage, create the
archive's parent directory first and commit or roll back any transaction
before saving. Disposing a hybrid instance does not update its archive.
Neither persistent mode supports tablespaces outside PGDATA.
