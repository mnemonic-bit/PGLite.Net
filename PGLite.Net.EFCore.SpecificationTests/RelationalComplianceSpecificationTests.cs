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

        // Pending canonical EF Core specification suites to be enabled incrementally in follow-up PRs.
        typeof(Microsoft.EntityFrameworkCore.GraphUpdatesTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.ProxyGraphUpdatesTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.JsonTypesTestBase),
        typeof(Microsoft.EntityFrameworkCore.OptimisticConcurrencyTestBase<,>),
        typeof(Microsoft.EntityFrameworkCore.Types.TypeTestBase<,>),
        typeof(Microsoft.EntityFrameworkCore.Scaffolding.CompiledModelTestBase),
        typeof(Microsoft.EntityFrameworkCore.Query.AdHocJsonQueryTestBase),
        typeof(Microsoft.EntityFrameworkCore.Query.ComplexTypeQueryTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.GearsOfWarQueryTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.JsonQueryTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.OwnedQueryTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.PrimitiveCollectionsQueryTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.AssociationsCollectionTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.AssociationsMiscellaneousTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.AssociationsPrimitiveCollectionTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.AssociationsProjectionTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.AssociationsSetOperationsTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.AssociationsStructuralEqualityTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.ComplexProperties.ComplexPropertiesCollectionTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.ComplexProperties.ComplexPropertiesSetOperationsTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.ModelBuilderTest.ComplexCollectionTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.ModelBuilderTest.ComplexTypeTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.ModelBuilderTest.ModelBuilderTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.ModelBuilderTest.InheritanceTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.ModelBuilderTest.ManyToManyTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.ModelBuilderTest.ManyToOneTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.ModelBuilderTest.NonRelationshipTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.ModelBuilderTest.OneToManyTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.ModelBuilderTest.OneToOneTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.ModelBuilderTest.OwnedTypesTestBase),
        typeof(Microsoft.EntityFrameworkCore.DesignTimeTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.JsonTypesRelationalTestBase),
        typeof(Microsoft.EntityFrameworkCore.OptimisticConcurrencyRelationalTestBase<,>),
        typeof(Microsoft.EntityFrameworkCore.TwoDatabasesTestBase),
        typeof(Microsoft.EntityFrameworkCore.Update.ComplexCollectionJsonUpdateTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Update.JsonUpdateTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Update.StoredProcedureUpdateTestBase),
        typeof(Microsoft.EntityFrameworkCore.Update.UpdateSqlGeneratorTestBase),
        typeof(Microsoft.EntityFrameworkCore.Types.RelationalTypeTestBase<,>),
        typeof(Microsoft.EntityFrameworkCore.Scaffolding.CompiledModelRelationalTestBase),
        typeof(Microsoft.EntityFrameworkCore.Query.AdHocJsonQueryRelationalTestBase),
        typeof(Microsoft.EntityFrameworkCore.Query.AdHocPrecompiledQueryRelationalTestBase),
        typeof(Microsoft.EntityFrameworkCore.Query.ComplexTypeQueryRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.FromSqlSprocQueryTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.GearsOfWarFromSqlQueryTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.GearsOfWarQueryRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.JsonQueryRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.OperatorsProceduralQueryTestBase),
        typeof(Microsoft.EntityFrameworkCore.Query.OperatorsQueryTestBase),
        typeof(Microsoft.EntityFrameworkCore.Query.OwnedQueryRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.PrecompiledQueryRelationalTestBase),
        typeof(Microsoft.EntityFrameworkCore.Query.PrecompiledSqlPregenerationQueryRelationalTestBase),
        typeof(Microsoft.EntityFrameworkCore.Query.PrimitiveCollectionsQueryRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.SqlQueryTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.TPCGearsOfWarQueryRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.TPTGearsOfWarQueryRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.UdfDbFunctionTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.OwnedJson.OwnedJsonBulkUpdateRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.OwnedJson.OwnedJsonCollectionRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.OwnedJson.OwnedJsonMiscellaneousRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.OwnedJson.OwnedJsonPrimitiveCollectionRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.OwnedJson.OwnedJsonProjectionRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.OwnedJson.OwnedJsonStructuralEqualityRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.ComplexJson.ComplexJsonBulkUpdateRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.ComplexJson.ComplexJsonCollectionRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.ComplexJson.ComplexJsonMiscellaneousRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.ComplexJson.ComplexJsonPrimitiveCollectionRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.ComplexJson.ComplexJsonProjectionRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.ComplexJson.ComplexJsonSetOperationsRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Query.Associations.ComplexJson.ComplexJsonStructuralEqualityRelationalTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Migrations.MigrationsInfrastructureTestBase<>),
        typeof(Microsoft.EntityFrameworkCore.Migrations.MigrationsSqlGeneratorTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.RelationalModelBuilderTest.RelationalNonRelationshipTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.RelationalModelBuilderTest.RelationalComplexTypeTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.RelationalModelBuilderTest.RelationalComplexCollectionTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.RelationalModelBuilderTest.RelationalInheritanceTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.RelationalModelBuilderTest.RelationalOneToManyTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.RelationalModelBuilderTest.RelationalManyToOneTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.RelationalModelBuilderTest.RelationalOneToOneTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.RelationalModelBuilderTest.RelationalManyToManyTestBase),
        typeof(Microsoft.EntityFrameworkCore.ModelBuilding.RelationalModelBuilderTest.RelationalOwnedTypesTestBase),
    ];

    protected override Assembly TargetAssembly => typeof(RelationalComplianceSpecificationTests).Assembly;
}
