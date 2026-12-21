---
title: Architecture
---

[Documentation home]({{ '/' | relative_url }})

# Architecture

The PostgreSQL engine is compiled to WebAssembly with Emscripten. When an
application starts a `PGLite` instance, the .NET host uses Wasmtime to load
and run the resulting module inside the application's process. PostgreSQL
still expects operating-system services such as file access; the host
implements the Emscripten calls and provides a virtual filesystem backed
by the [selected storage mode]({{ '/getting-started.html#keep-your-data' | relative_url }}).

The engine package copies three assets into the application's output `WASM/`
directory: `pglite.wasm` (the executable module), `pglite.data` (initial
filesystem files), and `pglite.data.manifest.json` (file offsets in the data
bundle). Use all three from the same [build]({{ '/wasm-build.html' | relative_url }}).

PostgreSQL runs in single-user mode, so each instance serves one caller at
a time. For a direct `Query`, the host encodes the SQL in PostgreSQL's simple
query protocol, passes it to the module via callbacks, and parses the returned
messages into a result. No network connection is involved.

The optional [Npgsql bridge]({{ '/ef-core.html' | relative_url }}) exposes that
same session over a private, password-protected loopback connection. This
lets the stock Npgsql and EF Core providers use the embedded engine without
reimplementing a PostgreSQL client or running a separate database service.
