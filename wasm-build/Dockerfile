FROM emscripten/emsdk:3.1.74@sha256:af45409f3199d88db4b1b03af0098532c8fb33a375ac257463eeb0a622870d06

RUN printf '%s\n' \
        'deb https://snapshot.ubuntu.com/ubuntu/20251206T000000Z/ jammy main universe' \
        'deb https://snapshot.ubuntu.com/ubuntu/20251206T000000Z/ jammy-updates main universe' \
        'deb https://snapshot.ubuntu.com/ubuntu/20251206T000000Z/ jammy-security main universe' \
        > /etc/apt/sources.list \
    && apt-get update \
    && apt-get install -y --no-install-recommends \
        autoconf \
        automake \
        bison \
        flex \
        libtool \
        pkgconf \
    && rm -rf /var/lib/apt/lists/*

ENV LLVM_NM=/emsdk/upstream/bin/llvm-nm
WORKDIR /work
