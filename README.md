# PGLite.Net

PGLite.Net is a .NET library that embeds PostgreSQL in your application. It runs
[PGlite](https://github.com/electric-sql/pglite), ElectricSQL's build of PostgreSQL
compiled to WebAssembly, inside the [Wasmtime](https://github.com/bytecodealliance/wasmtime-dotnet)
runtime. No PostgreSQL server, Docker container or native binaries are needed.

> **Status:** early development. The API is small and may change.

## Requirements

- .NET 10 SDK

## Usage

```csharp
using PGLiteNet;

using var db = new PGLite();

db.Query("CREATE TABLE items (id integer PRIMARY KEY, label text)");
db.Query("INSERT INTO items VALUES (1, 'café'), (2, NULL)");

var result = db.Query("SELECT id, label FROM items ORDER BY id");

foreach (var row in result.Rows)
    Console.WriteLine($"{row[0]}: {row[1] ?? "NULL"}");

Console.WriteLine(result.CommandTag); // SELECT 2
```

- `Query` starts PostgreSQL on first use. Call `LoadWasm()` to start it earlier.
- A SQL string may hold several statements; `Query` returns the result of the last one.
- `QueryResult` holds the column metadata (`Fields`), rows as text values (`Rows`, `null`
  for SQL `NULL`), `CommandTag`, server `Notices`, and `CopyData` for `COPY ... TO STDOUT`.
- PostgreSQL errors are thrown as `PGLiteException` with `Severity`, `SqlState` and `Detail`.
  The instance stays usable after an error.

```csharp
try
{
    db.Query("INSERT INTO items VALUES (1, 'duplicate')");
}
catch (PGLiteException ex) when (ex.SqlState == "23505")
{
    Console.WriteLine(ex.Detail); // Key (id)=(1) already exists.
}
```

## Storage

By default, each instance starts a fresh database in a temporary filesystem;
disposing the instance discards it. Select a persistent mode before startup:

```csharp
using var disk = new PGLite(PGLiteStorage.Disk("./database"));
disk.Query("CREATE TABLE IF NOT EXISTS items (id integer PRIMARY KEY)");
// Queries use ./database/pgdata directly. Reopen the same path to resume.

using var hybrid = new PGLite(PGLiteStorage.Hybrid("./database.tar.gz"));
hybrid.Query("CREATE TABLE IF NOT EXISTS items (id integer PRIMARY KEY)");
hybrid.SaveToDisk(); // Updates the archive at the configured path.
```

Disk mode uses a dedicated directory. Only one PGLite.Net instance may open
it at a time. WAL-backed changes persist without a separate save; PostgreSQL
can use its WAL to recover after an unclean stop. Disk files use write-through;
Linux and macOS also sync changes to directory entries. Do not edit the
directory or open it with another PostgreSQL process while PGLite.Net owns it.

Hybrid mode loads a PGlite PGDATA tar archive (plain or gzip-compressed) into
memory at startup, or initializes a fresh database if the file is missing.
It never writes the database back implicitly, including on disposal.
`SaveToDisk()` refuses to run inside an open or failed transaction. It runs a
PostgreSQL checkpoint and excludes other queries until the snapshot is
written, so the archive is a recoverable copy of committed WAL-backed data.
It flushes a temporary archive and atomically replaces the previous archive on
the same filesystem. The destination directory must already exist; on Linux
and macOS it is also synced before the save returns.
On Windows, readers should open archives with `FileShare.Delete` to permit
replacement. If a lock still blocks replacement after a brief retry, saving
throws and leaves the previous archive unchanged.
Temporary tables and other session state are not part of the persistence guarantee.

## Limitations

- Disk and hybrid storage do not support tablespaces outside PGDATA.
- Queries use PostgreSQL's simple query protocol: no parameter binding, and all values
  are returned as text.
- PostgreSQL runs in single-user mode, so an instance serves one caller at a time.

## Building and testing

```sh
dotnet build PGLite.Net.sln
dotnet test PGLite.Net.Tests
```

## Project layout

| Path | Contents |
| --- | --- |
| `PGLite.Net/PGLite.cs` | Public `PGLite` class |
| `PGLite.Net/Protocol/` | PostgreSQL wire protocol encoding and result types |
| `PGLite.Net/Binding/` | Wasmtime host: Emscripten syscalls, virtual file system, module linking |
| `PGLite.Net/WASM/` | `pglite.wasm` and its file system image `pglite.data` |
| `PGLite.Net.Tests/` | xUnit tests |

## License

[MIT](LICENSE)
