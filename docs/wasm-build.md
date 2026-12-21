---
title: Build PostgreSQL WASM
---

[Documentation home]({{ '/' | relative_url }})

# Build PostgreSQL WASM

The checked-in bundle uses PostgreSQL 17.5 and Emscripten 3.1.74. You only
need to rebuild it to change or test the embedded PostgreSQL itself.
Run these commands from the repository root with Docker. The builder
targets Linux amd64; ARM hosts need amd64 emulation.

```sh
docker build --platform linux/amd64 -t pglite-net-wasm-builder:3.1.74 wasm-build
mkdir -p artifacts
docker run --rm --platform linux/amd64 \
  --mount "type=bind,src=$PWD/wasm-build,dst=/builder,readonly" \
  --mount "type=bind,src=$PWD/artifacts,dst=/out" \
  pglite-net-wasm-builder:3.1.74 bash /builder/build.sh REL_17_5

cp artifacts/pglite.* PGLite.Net/WASM/
PGLITE_EXPECTED_POSTGRES_VERSION="$(cat artifacts/postgres-version.txt)" \
  dotnet test PGLite.Net.Tests -c Release
```

The script fetches the requested ref from upstream PostgreSQL, applies the port,
and uses Emscripten to compile and package the core server and its built-in
modules. It does not use ElectricSQL's prebuilt WASM or provide all its
extensions. The output includes the three matching `pglite.*` files, source
version and commit, and PostgreSQL license. Replace all three assets together;
the manifest describes the exact data bundle that was generated.

## Source refs and patch series

The builder reads the major version from upstream `configure` and selects
`wasm-build/patches/postgresql-<major>/series`; it does not silently fall back
to another version if a patch fails. Replace `REL_17_5` in the example with
one of these refs:

| PostgreSQL | Upstream ref | Patch list |
| --- | --- | --- |
| 17.5 (default) | `REL_17_5` | [17 series](https://github.com/mnemonic-bit/PGLite.Net/blob/HEAD/wasm-build/patches/postgresql-17/series) |
| 18.7 | `REL_18_7` | [18 series](https://github.com/mnemonic-bit/PGLite.Net/blob/HEAD/wasm-build/patches/postgresql-18/series) |
| 19.0 | `REL_19_0` | [19 series](https://github.com/mnemonic-bit/PGLite.Net/blob/HEAD/wasm-build/patches/postgresql-19/series) |
| 20devel | `5c6276d533ed519c615c5d60692c95888f171340` | [20 series](https://github.com/mnemonic-bit/PGLite.Net/blob/HEAD/wasm-build/patches/postgresql-20/series) |

Each series applies build configuration, single-user startup, wire protocol
hooks, and Emscripten compatibility patches in that order. The 17 series is
based on ElectricSQL's PostgreSQL 17.5 port. The builder applies the shared
`dotnet-initdb.patch` after the selected series.

See the [WASM build README](https://github.com/mnemonic-bit/PGLite.Net/blob/HEAD/wasm-build/README.md)
for toolchain verification and testing the 20devel bundle against the full
solution.
