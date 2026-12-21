---
title: Contributing
---

[Documentation home]({{ '/' | relative_url }})

# Contributing

Use the .NET 10 SDK. From the repository root, build and run the tests
locally before submitting a change:

```sh
dotnet build PGLite.Net.sln
dotnet test PGLite.Net.sln
```

The solution includes the core tests, SQLite DataPump tests, and
EF Core relational specifications. The specifications run against
temporary embedded databases, not a separate PostgreSQL server. To
focus on one project, for example, run `dotnet test PGLite.Net.Tests`
or `dotnet test PGLite.Net.EFCore.SpecificationTests`.
See the [repository README](https://github.com/mnemonic-bit/PGLite.Net#ef-core-provider-specifications)
for how to opt in to deferred EF Core tests.

## GitHub Actions

Pull requests and feature branch pushes do not automatically run the
GitHub build or test suite. On mainline pushes, the CI workflow builds
the solution in Release mode without running the full test suite.
The PostgreSQL WASM workflow runs on mainline pushes that change its build
inputs or workflow; it smoke-tests and uploads the generated bundle. Both
build workflows can also be dispatched manually.

The documentation source is in `docs/`. When that directory or its
workflow changes on the default branch, GitHub Actions builds and publishes
the Pages site. The Pages workflow can also be dispatched from the
default branch.
