using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Associations.ComplexTableSplitting;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit;
using Xunit.Abstractions;

namespace PGLiteNet.SpecificationTests;

public sealed class ComplexTableSplittingBulkUpdateSpecificationTests(
    ComplexTableSplittingPGLiteFixture fixture, ITestOutputHelper output)
    : ComplexTableSplittingBulkUpdateRelationalTestBase<ComplexTableSplittingPGLiteFixture>(fixture, output)
{
    public override async Task Update_inside_primitive_collection()
    {
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(base.Update_inside_primitive_collection);
        Assert.Contains("does not represent a valid property to be set", exception.Message, StringComparison.Ordinal);
        AssertExecuteUpdateSql();
    }
}

public sealed class ComplexTableSplittingMiscellaneousSpecificationTests(
    ComplexTableSplittingPGLiteFixture fixture, ITestOutputHelper output)
    : ComplexTableSplittingMiscellaneousRelationalTestBase<ComplexTableSplittingPGLiteFixture>(fixture, output);

public sealed class ComplexTableSplittingPrimitiveCollectionSpecificationTests(
    ComplexTableSplittingPGLiteFixture fixture, ITestOutputHelper output)
    : ComplexTableSplittingPrimitiveCollectionRelationalTestBase<ComplexTableSplittingPGLiteFixture>(fixture, output);

public sealed class ComplexTableSplittingProjectionSpecificationTests(
    ComplexTableSplittingPGLiteFixture fixture, ITestOutputHelper output)
    : ComplexTableSplittingProjectionRelationalTestBase<ComplexTableSplittingPGLiteFixture>(fixture, output);

public sealed class ComplexTableSplittingStructuralEqualitySpecificationTests(
    ComplexTableSplittingPGLiteFixture fixture, ITestOutputHelper output)
    : ComplexTableSplittingStructuralEqualityRelationalTestBase<ComplexTableSplittingPGLiteFixture>(fixture, output);

public sealed class ComplexTableSplittingPGLiteFixture : ComplexTableSplittingRelationalFixtureBase
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
        base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));
}
