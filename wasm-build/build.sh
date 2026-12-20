#!/usr/bin/env bash
set -euo pipefail
export LC_ALL=C

ref=${1:-REL_17_5}
output=${2:-/out}
if (( $# > 2 )) || [[ $ref == -* ]] || ! git check-ref-format --allow-onelevel "$ref"; then
    echo "Usage: bash build.sh [postgres-ref [output-directory]]" >&2
    exit 2
fi

builder=$(dirname "$(realpath "$0")")
mkdir -p "$output"
output=$(realpath "$output")
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
cd "$work"

git init -q
git fetch --no-tags --depth=1 https://github.com/postgres/postgres.git "$ref"
git checkout --quiet --detach FETCH_HEAD
commit=$(git rev-parse HEAD)
echo "Building PostgreSQL $ref at $commit"

version=
if [[ -f configure ]]; then
    version=$(sed -n "s/^PACKAGE_VERSION='\([0-9][^']*\)'$/\1/p" configure)
fi
major=${version%%[!0-9]*}
series_dir="$builder/patches/postgresql-$major"
if [[ -z $major || ! -f "$series_dir/series" || ! -s "$series_dir/series" ]]; then
    echo "No PostgreSQL WASM patch series is available for $ref ($commit), major version ${major:-unknown}." >&2
    exit 1
fi
echo "Using patches/postgresql-$major for PostgreSQL $version"

configure_flags=()
if [[ $major == 17 ]]; then
    configure_flags+=(--disable-spinlocks)
fi

while IFS= read -r patch; do
    if ! git apply --check --whitespace=nowarn "$series_dir/$patch"; then
        echo "The PostgreSQL $major WASM patch $patch does not apply to $ref ($commit); a port for this upstream revision is required." >&2
        exit 1
    fi
    git apply --whitespace=nowarn "$series_dir/$patch"
done < "$series_dir/series"
git apply --whitespace=nowarn "$builder/patches/dotnet-initdb.patch"

prefix=/tmp/pglite
flags=(-O2 -fPIC -sWASM_BIGINT -sSUPPORT_LONGJMP=emscripten
    -Wno-incompatible-pointer-types -Wno-macro-redefined
    -Wno-unused-function -Wno-unused-command-line-argument)

CFLAGS="${flags[*]}" LDFLAGS="-sWASM_BIGINT" LDFLAGS_SL="-sSIDE_MODULE=1" \
    emconfigure ./configure ac_cv_exeext=.js --host=wasm32-unknown-linux-gnu \
    --with-template=emscripten --prefix="$prefix" --with-includes="$work/pglite/includes" \
    "${configure_flags[@]}" --disable-largefile --without-llvm --without-readline \
    --without-icu --without-zlib

jobs=${JOBS:-$(nproc)}
staging="$work/staging"
assets="$staging$prefix"
mkdir -p "$assets/lib"
emmake make -C src/backend -j "$jobs" PORTNAME=emscripten generated-headers
for dir in timezone backend include/catalog backend/utils/mb/conversion_procs \
    backend/snowball backend/replication/pgoutput; do
    emmake make -C "src/$dir" -j "$jobs" PORTNAME=emscripten install \
        DESTDIR="$staging" ZIC=/usr/sbin/zic
done
emmake make -C src/pl/plpgsql -j "$jobs" PORTNAME=emscripten all
emmake make -C src/pl/plpgsql PORTNAME=emscripten install DESTDIR="$staging"

emcc "${flags[@]}" -DPG_PREFIX="$prefix" -DPGLITE_NET_HOST \
    -Isrc/include -Isrc -Isrc/interfaces/libpq -Ipglite/includes \
    -c pglite-wasm/pg_main.c -o pglite.o

emcc "${flags[@]}" -sMAIN_MODULE=2 -Wl,--export-all -sFORCE_FILESYSTEM=1 \
    -sALLOW_TABLE_GROWTH -sALLOW_MEMORY_GROWTH -sERROR_ON_UNDEFINED_SYMBOLS=0 \
    -sEXPORTED_FUNCTIONS=_main,_pgl_initdb,_pgl_backend,_interactive_one,_set_read_write_cbs \
    pglite.o src/backend/libpgcore.a -o pglite.js

touch "$assets/bin/initdb" "$assets/bin/postgres"
packager="$(dirname "$(realpath "$(command -v emcc)")")/tools/file_packager"
(
    cd "$staging"
    "$packager" "$work/pglite.data" --separate-metadata --js-output="$work/preload.js" \
        --preload ./tmp/pglite/share/postgresql@/tmp/pglite/share/postgresql \
        ./tmp/pglite/lib/postgresql@/tmp/pglite/lib/postgresql \
        ./tmp/pglite/bin/initdb@/tmp/pglite/bin/initdb \
        ./tmp/pglite/bin/postgres@/tmp/pglite/bin/postgres
)

install -m 644 pglite.wasm pglite.data "$output"
install -m 644 preload.js.metadata "$output/pglite.data.manifest.json"
install -m 644 COPYRIGHT "$output/POSTGRESQL-LICENSE"
printf '%s\n' "$commit" > "$output/postgres-commit.txt"
printf '%s\n' "$version" > "$output/postgres-version.txt"
