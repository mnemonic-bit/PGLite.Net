using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace PGLiteNet.SpecificationTests;

/// <summary>
/// Enforces full accounting of Microsoft's canonical EF Core relational specification test suite.
/// Every upstream *TestBase class must either be implemented in this assembly or explicitly tracked
/// in <see cref="IgnoredTestBases"/> until enabled in a subsequent step.
/// </summary>
public sealed class RelationalComplianceSpecificationTests : RelationalComplianceTestBase
{
    protected override ICollection<Type> IgnoredTestBases { get; } =
    [
        // The bundled PostgreSQL WebAssembly build does not ship PostGIS.
        typeof(Microsoft.EntityFrameworkCore.SpatialTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.SpatialQueryTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.SpatialQueryRelationalTestBase<>),

        // These tests consume multi-row result sets emitted by stored procedures. PostgreSQL CALL
        // returns only a row of output parameters; switching to set-returning functions would change the contract.
        typeof(Microsoft.EntityFrameworkCore.Query.FromSqlSprocQueryTestBase<>),

        // The Npgsql database lifecycle opens a separate admin database to create/drop the target.
        // A PGLite wire endpoint only serves the one embedded database, including for admin connections.
        typeof(Microsoft.EntityFrameworkCore.Migrations.MigrationsInfrastructureTestBase<>),

        // Pending canonical EF Core specification suites.
        typeof(Microsoft.EntityFrameworkCore.JsonTypesTestBase),
        typeof(Microsoft.EntityFrameworkCore.Scaffolding.CompiledModelTestBase),
        typeof(Microsoft.EntityFrameworkCore.Query.AdHocJsonQueryTestBase),
        typeof(Microsoft.EntityFrameworkCore.Query.GearsOfWarQueryTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.JsonQueryTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.JsonTypesRelationalTestBase),
        typeof(Microsoft.EntityFrameworkCore.Update.JsonUpdateTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Update.StoredProcedureUpdateTestBase),
        typeof(Microsoft.EntityFrameworkCore.Scaffolding.CompiledModelRelationalTestBase),
        typeof(Microsoft.EntityFrameworkCore.Query.AdHocJsonQueryRelationalTestBase),
        typeof(Microsoft.EntityFrameworkCore.Query.GearsOfWarFromSqlQueryTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.GearsOfWarQueryRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.JsonQueryRelationalTestBase<>),
        // The upstream procedural tests have no discovery attributes and run indefinitely when invoked.
        typeof(Microsoft.EntityFrameworkCore.Query.OperatorsProceduralQueryTestBase),
        typeof(Microsoft.EntityFrameworkCore.Query.TPCGearsOfWarQueryRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.TPTGearsOfWarQueryRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.UdfDbFunctionTestBase<>),
    ];

    protected override Assembly TargetAssembly => typeof(RelationalComplianceSpecificationTests).Assembly;
}
