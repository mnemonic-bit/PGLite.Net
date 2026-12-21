---
title: Build the PostgreSQL WASM engine
---

# Build the PostgreSQL WASM engine

From the repository root, build the Docker toolchain image. It targets Linux
amd64; Docker needs amd64 emulation on ARM hosts.

```sh
docker build --platform linux/amd64 -t pglite-net-wasm-builder:3.1.74 wasm-build
```

Choose a tested ref from [upstream PostgreSQL](https://github.com/postgres/postgres).
The build script fetches the source, selects the matching patch series, and
compiles it with Emscripten.

| Engine major | Source ref |
| --- | --- |
| 17 | `REL_17_5` |
| 18 | `REL_18_7` |
| 19 | `REL_19_0` |
| 20 preview | `5c6276d533ed519c615c5d60692c95888f171340` |

For example, to build and pack PostgreSQL 18.7:

```sh
mkdir -p artifacts/pg18
docker run --rm --platform linux/amd64 \
  --mount "type=bind,src=$PWD/wasm-build,dst=/builder,readonly" \
  --mount "type=bind,src=$PWD/artifacts/pg18,dst=/out" \
  pglite-net-wasm-builder:3.1.74 bash /builder/build.sh REL_18_7

dotnet pack PGLite.Net.Engine.Postgres18 -c Release \
  -p:PGLiteWasmDir="$PWD/artifacts/pg18"
```

Alternatively, put `pglite.wasm`, `pglite.data`, and
`pglite.data.manifest.json` in the matching engine project's `WASM/` directory.
Keep all three files from the same build. Use only assets for the PostgreSQL
release identified by the engine package version.

[Back to getting started](index.md)
