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
