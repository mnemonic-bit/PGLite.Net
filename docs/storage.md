---
title: Storage modes
---

# Storage modes

Choose the storage mode when you construct `PGLite`, before PostgreSQL starts.

| Mode | Use it when | How data persists |
| --- | --- | --- |
| Temporary | Tests and short-lived databases | `new PGLite()` starts a fresh database; disposal discards it. |
| Disk | A database should reopen directly from a host directory | `PGLiteStorage.Disk("./database")` stores WAL-backed changes without an explicit save. Only one instance may own the directory at a time. |
| Hybrid | You want in-memory execution with explicit snapshots | `PGLiteStorage.Hybrid("./database.tar.gz")` loads an existing archive or starts fresh. Only `SaveToDisk()` updates the archive. |

```csharp
using PGLiteNet;

using var db = new PGLite(PGLiteStorage.Hybrid("./database.tar.gz"));
db.Query("CREATE TABLE IF NOT EXISTS items (id integer PRIMARY KEY)");
db.SaveToDisk();
```

For a hybrid save, create the destination's parent directory first and finish
any open transaction before calling `SaveToDisk()`. It checkpoints PostgreSQL
and atomically replaces the archive with committed data. Disposal does not save.
Disk and hybrid databases should be reopened with a compatible PostgreSQL major.

[Back to getting started](index.md)
