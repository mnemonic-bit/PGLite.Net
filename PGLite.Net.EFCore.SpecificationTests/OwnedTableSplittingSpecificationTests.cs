using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Associations.OwnedTableSplitting;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit.Abstractions;

namespace PGLiteNet.SpecificationTests;

public sealed class OwnedTableSplittingMiscellaneousSpecificationTests(
    OwnedTableSplittingPGLiteFixture fixture, ITestOutputHelper output)
    : OwnedTableSplittingMiscellaneousRelationalTestBase<OwnedTableSplittingPGLiteFixture>(fixture, output);

public sealed class OwnedTableSplittingPrimitiveCollectionSpecificationTests(
    OwnedTableSplittingPGLiteFixture fixture, ITestOutputHelper output)
    : OwnedTableSplittingPrimitiveCollectionRelationalTestBase<OwnedTableSplittingPGLiteFixture>(fixture, output);

public sealed class OwnedTableSplittingProjectionSpecificationTests(
    OwnedTableSplittingPGLiteFixture fixture, ITestOutputHelper output)
    : OwnedTableSplittingProjectionRelationalTestBase<OwnedTableSplittingPGLiteFixture>(fixture, output);

public sealed class OwnedTableSplittingStructuralEqualitySpecificationTests(
    OwnedTableSplittingPGLiteFixture fixture, ITestOutputHelper output)
    : OwnedTableSplittingStructuralEqualityRelationalTestBase<OwnedTableSplittingPGLiteFixture>(fixture, output);

public sealed class OwnedTableSplittingPGLiteFixture : OwnedTableSplittingRelationalFixtureBase
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
        base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));
}
