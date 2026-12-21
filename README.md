# PGLite.Net

PGLite.Net is a .NET library that embeds PostgreSQL in your application. It runs
PostgreSQL compiled to WebAssembly inside the
[Wasmtime](https://github.com/bytecodealliance/wasmtime-dotnet) runtime. No separate
PostgreSQL server, Docker container, or native PostgreSQL installation is needed.

The project is inspired by ElectricSQL's [PGlite](https://github.com/electric-sql/pglite).
The PostgreSQL WebAssembly build is produced with this repository's own
[build toolchain](wasm-build/README.md).

> **Status:** early development. The API is small and may change.

Read the [PGLite.Net documentation](https://mnemonic-bit.github.io/PGLite.Net/)
for installation, storage, integrations, and build guides.

## Requirements

- .NET 10 SDK

## Installation

Install the .NET runtime library and one PostgreSQL engine in your app project:

```sh
dotnet add package PGLite.Net
dotnet add package PGLite.Net.Engine.Postgres17 --version 17.5.0
```

The engine package reference in your `.csproj` selects the PostgreSQL major;
your C# code stays the same.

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

## Importing from SQLite

Use [PGLite.Net.DataPump](PGLite.Net.DataPump/README.md) to copy SQLite tables
into a PGLite.Net database or write a PGDATA archive directly.

## Entity Framework Core and Npgsql

Reference `PGLite.Net.EntityFrameworkCore` for EF Core, or just
`PGLite.Net.Npgsql` for ADO.NET. Both use the stock Npgsql provider and a private,
password-protected loopback endpoint owned by the `PGLite` instance.

```csharp
using Microsoft.EntityFrameworkCore;
using PGLiteNet;

using var db = new PGLite(PGLiteStorage.Hybrid("./database.tar.gz"));
var options = new DbContextOptionsBuilder<AppDbContext>().UsePGLite(db).Options;
using (var context = new AppDbContext(options))
{
    await context.Database.EnsureCreatedAsync();
    // Use the context and call SaveChangesAsync as with PostgreSQL.
}
db.SaveToDisk(); // Hybrid mode only; all transactions must be finished.
```

For ADO.NET, call `db.GetNpgsqlDataSource()` and open an Npgsql connection.
Getting the data source (including through `UsePGLite`) starts the embedded
database if it isn't running yet.
Dispose contexts and connections normally; dispose `db` to stop the endpoint
and dispose its data source.

Only one physical connection can use the embedded session at a time, so
pooling is disabled and another connection waits until the first closes
(subject to Npgsql's connection timeout). Don't hold a connection open while
waiting for another. Close it before using the direct `db.Query()` API.
Ambient transactions (`TransactionScope`) can reuse the same connection
sequentially; distributed transactions aren't supported.
The bridge resets session state between clients. It serves only the embedded
database, uses no TLS, and doesn't support server-side cancellation or
streaming COPY. A client timeout does not guarantee PostgreSQL stopped the
statement.

## Limitations

- Disk and hybrid storage do not support tablespaces outside PGDATA.
- The direct `Query` API uses PostgreSQL's simple query protocol: no parameter
  binding, and all values are returned as text. Use Npgsql for typed parameters.
- PostgreSQL runs in single-user mode, so an instance serves one caller at a time.

## Building and testing

```sh
dotnet build PGLite.Net.sln
dotnet test PGLite.Net.Tests
```

### EF Core provider specifications

`PGLite.Net.EFCore.SpecificationTests` inherits Microsoft's canonical relational
specifications at the EF Core version used by Npgsql. The tests run against
temporary PGLite instances through the embedded Npgsql bridge; no external
PostgreSQL server is needed. The project is part of the solution and can be
run locally.

```sh
dotnet test PGLite.Net.EFCore.SpecificationTests
```

The default set covers `DbSet.Find`, EF's concurrency detector (on and off),
converted keys, field mapping, property values, relational updates/CRUD, store
value generation, migrations, core Northwind queries (`Where`, `Select`,
`Join`, set operations, keyless entities), and `RelationalComplianceTestBase`
accounting for the full upstream suite. Suites blocked by single-user PGLite
constraints or remaining provider gaps (such as `TransactionTestBase` and
`FromSqlQueryTestBase`) are wired with `[DeferredSpecification]` reasons, and
remaining upstream `*TestBase` classes are tracked in
`RelationalComplianceSpecificationTests.IgnoredTestBases` for staged rollout.

To advance the rollout:

1. Run one deferred class without changing the default test set:
   ```sh
   PGLITE_RUN_DEFERRED_EF_SPECS=1 dotnet test PGLite.Net.EFCore.SpecificationTests --filter 'FullyQualifiedName~TransactionSpecificationTests'
   ```
   Omit the filter to run all wired classes. Skips defined by Microsoft still apply.
2. Fix any compatibility failures and remove the class's
   `[DeferredSpecification]` marker once it's ready. For a new area, remove its
   base class from `RelationalComplianceSpecificationTests.IgnoredTestBases`,
   inherit its canonical base class, use the PGLite test-store factory in the
   fixture, and start with a `[DeferredSpecification]` marker that explains
   what is deferred.
3. Run the default specification project again to check the new test set.

## Project layout

| Path | Contents |
| --- | --- |
| `PGLite.Net/PGLite.cs` | Public `PGLite` class |
| `PGLite.Net/Protocol/` | PostgreSQL wire protocol encoding and result types |
| `PGLite.Net/Binding/` | Wasmtime host: Emscripten syscalls, virtual file system, module linking |
| `PGLite.Net.Engine.Postgres17/WASM/` | PostgreSQL 17.5 WASM, filesystem image, and matching manifest |
| `PGLite.Net.Npgsql/` | In-process wire bridge and Npgsql data source |
| `PGLite.Net.EntityFrameworkCore/` | EF Core `UsePGLite` options extension |
| `PGLite.Net.Tests/` | xUnit tests |
| `PGLite.Net.EFCore.SpecificationTests/` | Microsoft's relational EF Core specifications backed by PGLite |
| [`wasm-build/`](wasm-build/README.md) | PostgreSQL WASM build toolchain image |

## Acknowledgements

PGLite.Net is inspired by [PGlite](https://github.com/electric-sql/pglite) from
[ElectricSQL](https://electric-sql.com), which showed that PostgreSQL can run as an
embedded WebAssembly database.

## License

[MIT](LICENSE)
