---
title: NuGet packages
---

# NuGet packages

| Package | Purpose |
| --- | --- |
| `PGLite.Net` | Managed API and Wasmtime host. Does not contain a PostgreSQL engine. |
| `PGLite.Net.Engine.Postgres17` | WASM engine for PostgreSQL 17. |
| `PGLite.Net.Engine.Postgres18` | WASM engine for PostgreSQL 18. |
| `PGLite.Net.Engine.Postgres19` | WASM engine for PostgreSQL 19. |
| `PGLite.Net.Engine.Postgres20` | Preview WASM engine for PostgreSQL 20. |
| `PGLite.Net.Npgsql` | ADO.NET access through an Npgsql data source and a private loopback endpoint. |
| `PGLite.Net.EntityFrameworkCore` | EF Core integration via `UsePGLite`. |
| `PGLite.Net.DataPump` | Imports SQLite tables into a PGLite.Net database or a PostgreSQL data archive. |

Add [one engine package](postgres-versions.md) to the application project
regardless of whether you access PostgreSQL directly, through Npgsql, or
through EF Core.

[Back to getting started](index.md)
