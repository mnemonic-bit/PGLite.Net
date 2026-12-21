---
title: Getting started
---

# PGLite.Net

PGLite.Net embeds PostgreSQL in a .NET application. It runs PostgreSQL compiled
to WebAssembly in Wasmtime, without a separate database server.
ElectricSQL's PGlite inspired the project; the engine is built from upstream
PostgreSQL with this repository's [WASM toolchain](wasm-build.md).

## Install

In your .NET 10 application project, add the runtime and one engine package:

```sh
dotnet add package PGLite.Net
dotnet add package PGLite.Net.Engine.Postgres17 --version 17.5.0
```

## Run a query

```csharp
using PGLiteNet;

using var db = new PGLite();
var result = db.Query("SELECT current_setting('server_version')");
Console.WriteLine(result.Rows[0][0]);
```

The first query starts PostgreSQL. The default database is temporary and is
discarded when you dispose the instance.

- [Choose a PostgreSQL version](postgres-versions.md)
- [Browse the packages](packages.md)
- [Choose a storage mode](storage.md)
- [Build and pack PostgreSQL WASM](wasm-build.md)
