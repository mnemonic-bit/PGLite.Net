# PGLite.Net benchmarks

Requires the .NET 10 SDK and a running PostgreSQL server. For a disposable local
server, run:

```sh
docker run --rm -d --name pglite-bench-pg -e POSTGRES_PASSWORD=postgres \
  -p 127.0.0.1:5432:5432 postgres:17-alpine
docker exec pglite-bench-pg pg_isready -h 127.0.0.1 -U postgres
```

Wait until PostgreSQL reports that it accepts connections. To use a different
server, set `PGLITE_BENCH_PG_CONN`. The default is equivalent to:

```sh
export PGLITE_BENCH_PG_CONN='Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=postgres'
```

Run from the repository root:

```sh
dotnet run -c Release --project PGLite.Net.Benchmarks -- --filter '*'
dotnet run -c Release --project PGLite.Net.Benchmarks -- --filter '*StartupBenchmarks*'
dotnet run -c Release --project PGLite.Net.Benchmarks -- --job short --filter '*QueryBenchmarks*'
docker stop pglite-bench-pg
```

Startup times cover creation or an unpooled connection, `SELECT 1`, and disposal.
PGLite startup includes Wasmtime compilation, instantiation, and PostgreSQL boot;
native PostgreSQL is already running, so its result measures connecting, not
server startup. These benchmarks do not isolate the cost of WASM compilation.

Query benchmarks reuse open sessions with identical temporary tables (10
categories and 5,000 items). They measure a primary-key lookup, a filtered
aggregate, a join aggregate, and a 100-row insert rolled back after each
invocation. Results include client and protocol costs; the PGLite direct API
materializes text, while the ADO.NET providers read typed values. The insert
does not measure commit or durable write performance.
