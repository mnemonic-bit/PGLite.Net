---
title: PGLite.Net documentation
---

# PGLite.Net documentation

PGLite.Net runs PostgreSQL inside a .NET application using WebAssembly and
Wasmtime. You get PostgreSQL's SQL engine without installing or running a
separate PostgreSQL server or starting a container. The project is in early
development; APIs may change.

- [Get started]({{ '/getting-started.html' | relative_url }}): install the runtime and an engine,
  run your first query, and choose where data lives.
- [Architecture]({{ '/architecture.html' | relative_url }}): how the host, WASM
  bundle, and optional Npgsql bridge fit together.
- [Build PostgreSQL WASM]({{ '/wasm-build.html' | relative_url }}): build a
  matching set of assets from upstream PostgreSQL and find the patch series.
- [EF Core and Npgsql]({{ '/ef-core.html' | relative_url }}): use a context or
  a parameterized ADO.NET command with an embedded database.
- [Import from SQLite]({{ '/datapump.html' | relative_url }}): migrate data into
  PGLite.Net or create an archive with the DataPump package.
- [Benchmarks]({{ '/benchmarks.html' | relative_url }}): compare local workloads
  and understand what the measurements include.
- [Contributing]({{ '/contributing.html' | relative_url }}): build and run the
  tests locally, and see when GitHub Actions runs.
