---
title: PostgreSQL versions
---

# Choosing a PostgreSQL version

`PGLite.Net` uses its own semantic versioning for the .NET API and host
runtime. Its version does not identify the PostgreSQL version. Each
`PGLite.Net.Engine.Postgres<Major>` package carries a PostgreSQL WASM build for
one upstream major version. The engine's NuGet version follows upstream: for
example, PostgreSQL 17.5 becomes NuGet version `17.5.0`.

| Engine package | Engine package version | PostgreSQL build |
| --- | --- | --- |
| `PGLite.Net.Engine.Postgres17` | `17.5.0` | 17.5 |
| `PGLite.Net.Engine.Postgres18` | `18.7.0` | 18.7 |
| `PGLite.Net.Engine.Postgres19` | `19.0.0` | 19.0 |
| `PGLite.Net.Engine.Postgres20` | `20.0.0-preview.1` | 20devel snapshot |

PostgreSQL maintains multiple released major branches in parallel, generally
for five years each. Check the [upstream support schedule](https://www.postgresql.org/support/versioning/)
for their current status. A development snapshot such as 20devel is not a
supported production PostgreSQL release. The repository includes the 17.5
bundle; the other engine projects need [generated WASM assets](wasm-build.md)
before they can be packed.

## Select one engine in your project file

Add one engine reference to the application that runs PGLite.Net:

```xml
<ItemGroup>
  <PackageReference Include="PGLite.Net.Engine.Postgres17" Version="17.5.0" />
</ItemGroup>
```

If you use Central Package Management, put the version in `Directory.Packages.props`.
To switch majors, replace this reference with the desired package ID and
version, then rebuild and republish to a clean output directory. You do not
select the engine in C# and cannot mix multiple engine packages in one project.
Changing the package does not migrate an existing database. Use a new database
or migrate the data (for example, via logical dump and restore) before using a
different major with persisted data.

## Operating systems and architectures

The same WASM engine package runs on Windows, Linux, and macOS where .NET 10
and the Wasmtime native runtime are supported. You do not need three separate
engine packages per major. The `Wasmtime` dependency supplies native runtime
assets that NuGet and the .NET SDK select for the app's runtime identifier
(RID), such as `win-x64`, `linux-x64`, or `osx-arm64`. NuGet.org hosts the
packages; selection happens when your project restores, builds, or publishes.

[Back to getting started](index.md)
