---
title: Benchmarks
---

[Documentation home]({{ '/' | relative_url }})

# Benchmarks

The BenchmarkDotNet suite compares PGLite.Net's direct API, in-memory
SQLite, and an already-running native PostgreSQL server. Use the .NET 10
SDK and a disposable local PostgreSQL server, or set
`PGLITE_BENCH_PG_CONN` to an existing test server.

```sh
docker run --rm -d --name pglite-bench-pg -e POSTGRES_PASSWORD=postgres \
  -p 127.0.0.1:5432:5432 postgres:17-alpine
docker exec pglite-bench-pg pg_isready -h 127.0.0.1 -U postgres
```

Once the server accepts connections, run from the repository root:

```sh
dotnet run -c Release --project PGLite.Net.Benchmarks -- --filter '*'
docker stop pglite-bench-pg
```

Startup measures opening or creating an unpooled session, running `SELECT 1`,
and disposing it. PGLite.Net includes Wasmtime compilation, instantiation, and
PostgreSQL startup. The native result measures a connection to an already-running
server, not its boot time.

Query benchmarks reuse open sessions and measure a primary-key lookup, a
filtered aggregate, a join aggregate, and a 100-row insert rolled back
after each invocation. The results include client and protocol costs:
PGLite.Net returns text, while the ADO.NET providers read typed values.
The insert doesn't measure commit or durable writes.

See the [benchmark README](https://github.com/mnemonic-bit/PGLite.Net/blob/HEAD/PGLite.Net.Benchmarks/README.md)
for the default connection string and filters for running subsets.
