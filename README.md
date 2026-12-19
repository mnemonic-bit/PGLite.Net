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

## Limitations

- Each `PGLite` instance creates a fresh database in memory; nothing is written to disk.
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
