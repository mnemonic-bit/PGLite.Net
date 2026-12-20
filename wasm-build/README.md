# PostgreSQL WASM build image

Build the toolchain image from the repository root with Docker:

```sh
docker build --platform linux/amd64 -t pglite-net-wasm-builder:3.1.74 wasm-build
```

The image currently targets Linux amd64; an ARM host needs amd64 emulation.
The base image is pinned by digest and additional build tools are resolved from
the immutable Ubuntu 22.04 snapshot dated 2025-12-06 UTC, rather than a live package mirror.
The base provides Emscripten's `emcc`, `emconfigure`, `emmake`, LLVM, Node.js,
and host tools including GCC, Make, Perl, Python and xz. The Dockerfile adds
Autoconf, Automake, Bison, Flex, Libtool and pkgconf. A separate WASI SDK is not
used by ElectricSQL's Emscripten build and is not installed here.

## Verify the toolchain

```sh
docker run --rm --platform linux/amd64 pglite-net-wasm-builder:3.1.74 sh -ec '
  emcc --version
  bison --version
  flex --version
  perl -V:version
  "$LLVM_NM" --version
  printf "%s\n" "int main(void) { return 0; }" > /tmp/smoke.c
  emcc /tmp/smoke.c -o /tmp/smoke.js
  test -s /tmp/smoke.wasm
  node /tmp/smoke.js
  echo "WASM smoke test passed"
'
```

## Relationship to ElectricSQL's builder

The checked-in `PGLite.Net/WASM/pglite.wasm` identifies itself as PostgreSQL
17.5 compiled with Emscripten 3.1.74. The matching toolchain generation is
documented in ElectricSQL's [PostgreSQL 17.5 builder Dockerfile](https://github.com/electric-sql/postgres-pglite/blob/06c837c6a30335169df786c610ed224bc51d81c0/pglite/builder/Dockerfile)
and [Docker wrapper](https://github.com/electric-sql/postgres-pglite/blob/06c837c6a30335169df786c610ed224bc51d81c0/build-with-docker.sh),
which runs `electricsql/pglite-builder:3.1.74-5-postgis-libicu-min`.

This image recreates the compiler and host tools, not the full ElectricSQL image:
it does not ship ElectricSQL's cross-compiled libraries (such as ICU, libxml2 and
OSSP UUID) or their extension build tooling. It is not a drop-in replacement for
that Docker wrapper. The PostgreSQL WASM port, its target libraries and build
flags, and packaging of the WASM and data assets are separate from this image.
Building the image does not fetch PostgreSQL or modify the checked-in artifacts.

## Build the .NET WASM bundle from upstream PostgreSQL

After building the image above, run this from the repository root:

```sh
mkdir -p artifacts
docker run --rm --platform linux/amd64 \
  --mount "type=bind,src=$PWD/wasm-build,dst=/builder,readonly" \
  --mount "type=bind,src=$PWD/artifacts,dst=/out" \
  pglite-net-wasm-builder:3.1.74 bash /builder/build.sh REL_17_5
```

The script fetches the selected branch, tag, or commit from
[postgres/postgres](https://github.com/postgres/postgres), applies the vendored
port to a fresh checkout, and compiles and packages it with Emscripten. It
does not fetch ElectricSQL's fork, image, extensions, or prebuilt WASM.
The output includes `pglite.wasm`, `pglite.data`, the matching
`pglite.data.manifest.json`, the upstream version and commit ID, and the PostgreSQL license.
Use the three `pglite.*` files together; the manifest records offsets into
that exact data bundle.

```sh
cp artifacts/pglite.* PGLite.Net/WASM/
dotnet test PGLite.Net.Tests --configuration Release
```

This builds the core server and its built-in modules, not full feature parity
with ElectricSQL's distribution (for example, ICU, XML/XSLT and separately
packaged contrib or third-party extensions are not included).

`patches/postgresql-17/` carries the port and callback-based guest ABI
from ElectricSQL's [0.3.14 PostgreSQL source revision](https://github.com/electric-sql/postgres-pglite/tree/1195d5388bd5529e0013c45fa816cfcd953d84e0)
relative to the pristine upstream `REL_17_5` tag. It includes the PostgreSQL
source changes and the embedded PGlite entry point, not the fork's build
infrastructure. The .NET build skips JavaScript-only worker initialization and
does not set a bundled default password on the embedded PostgreSQL role.

The builder reads the major version from the fetched source's `configure`
file and requires a matching `patches/postgresql-<major>/series`. To
build another version of the existing .NET guest ABI, replace `REL_17_5` in
the Docker command with one of these targets:

| PostgreSQL | Upstream target |
| --- | --- |
| 17.5 (default) | [`REL_17_5`](https://github.com/postgres/postgres/tree/REL_17_5) |
| 18.7 | [`REL_18_7`](https://github.com/postgres/postgres/tree/REL_18_7) |
| 19.0 | [`REL_19_0`](https://github.com/postgres/postgres/tree/REL_19_0) |
| 20devel | [`5c6276d533ed519c615c5d60692c95888f171340`](https://github.com/postgres/postgres/commit/5c6276d533ed519c615c5d60692c95888f171340) |

PostgreSQL 18 and later use the compiler's spinlock support because upstream
removed `--disable-spinlocks`. The default build and checked-in assets stay
at PostgreSQL 17.5.

After building the pinned 20devel revision, run the full .NET suite (including
the EF Core specifications) against the generated bundle:

```sh
cp artifacts/pglite.* PGLite.Net/WASM/
PGLITE_EXPECTED_POSTGRES_VERSION=20devel dotnet test PGLite.Net.sln --configuration Release
```

The version assertion defaults to 17.5 for the checked-in bundle.

Each directory's `series` lists its patches in application order:

1. `01-configure-build.patch`: platform templates, build rules, and build tooling.
2. `02-single-user-entry-point.patch`: embedded startup, initdb, and backend lifecycle.
3. `03-wire-hooks.patch`: wire protocol dispatch and callback transport.
4. `04-emscripten-shims.patch`: WASM platform compatibility and stubs, including
   the port's existing WASI adaptations.

The build checks each patch before applying it and reports the failing patch
and upstream commit on drift. The shared `patches/dotnet-initdb.patch` is
applied after the selected series.

The **PostgreSQL WASM** Actions workflow accepts an upstream ref on manual
dispatch (default: `REL_17_5`), smoke-tests the generated files with the .NET
host (including checking the server version against the fetched source), and
uploads them as an artifact. Pull requests build all four targets
listed above. Nightly runs still track live upstream
`master`; if it moves beyond what the patch supports, the run reports the
failure rather than silently substituting a different revision.
