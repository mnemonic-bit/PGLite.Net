---
title: EF Core and Npgsql
---

[Documentation home]({{ '/' | relative_url }})

# EF Core and Npgsql

`PGLite.Net.EntityFrameworkCore` adds `UsePGLite` to configure the stock
Npgsql EF Core provider for a `PGLite` instance. Reference the package (or
its project if you're [building from source]({{ '/getting-started.html' | relative_url }})):

```sh
dotnet add package PGLite.Net.EntityFrameworkCore
```

For an application-defined `AppDbContext` that accepts
`DbContextOptions<AppDbContext>`:

```csharp
using Microsoft.EntityFrameworkCore;
using PGLiteNet;

using var db = new PGLite(PGLiteStorage.Hybrid("./database.tar.gz"));
var options = new DbContextOptionsBuilder<AppDbContext>().UsePGLite(db).Options;

await using (var context = new AppDbContext(options))
{
    await context.Database.EnsureCreatedAsync();
    // Use the context as you would with the Npgsql provider.
}

db.SaveToDisk(); // Hybrid storage only.
```

## Use Npgsql directly

If you only need ADO.NET, reference `PGLite.Net.Npgsql` instead. Get a data
source from the database and use Npgsql parameters rather than interpolating
input into SQL:

```csharp
using PGLiteNet;

using var db = new PGLite();
var source = db.GetNpgsqlDataSource();
await using var command = source.CreateCommand("SELECT $1::text");
command.Parameters.Add(new Npgsql.NpgsqlParameter { Value = "café" });
Console.WriteLine(await command.ExecuteScalarAsync());
```

The data source starts the embedded database when requested and is owned by
the `PGLite` instance. Dispose contexts, commands, and connections before
disposing that instance.

## Connection limits

Only one physical connection can use the embedded session at a time.
Pooling is disabled; another connection waits up to its connection timeout.
Close the first connection before opening another or calling `db.Query()`.
The bridge uses a private, password-protected loopback endpoint with no TLS.
It does not support server-side cancellation, streaming COPY, or distributed
transactions. A client timeout does not guarantee the statement stopped.
