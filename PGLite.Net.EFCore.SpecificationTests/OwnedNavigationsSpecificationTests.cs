using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query.Associations;
using Microsoft.EntityFrameworkCore.Query.Associations.OwnedNavigations;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit;
using Xunit.Abstractions;

namespace PGLiteNet.SpecificationTests;

public sealed class OwnedNavigationsCollectionSpecificationTests(OwnedNavigationsPGLiteFixture fixture, ITestOutputHelper output)
    : OwnedNavigationsCollectionRelationalTestBase<OwnedNavigationsPGLiteFixture>(fixture, output);

public sealed class OwnedNavigationsMiscellaneousSpecificationTests(OwnedNavigationsPGLiteFixture fixture, ITestOutputHelper output)
    : OwnedNavigationsMiscellaneousRelationalTestBase<OwnedNavigationsPGLiteFixture>(fixture, output);

public sealed class OwnedNavigationsPrimitiveCollectionSpecificationTests(OwnedNavigationsPGLiteFixture fixture, ITestOutputHelper output)
    : OwnedNavigationsPrimitiveCollectionRelationalTestBase<OwnedNavigationsPGLiteFixture>(fixture, output);

public sealed class OwnedNavigationsProjectionSpecificationTests(OwnedNavigationsPGLiteFixture fixture, ITestOutputHelper output)
    : OwnedNavigationsProjectionRelationalTestBase<OwnedNavigationsPGLiteFixture>(fixture, output);

public sealed class OwnedNavigationsSetOperationsSpecificationTests(OwnedNavigationsPGLiteFixture fixture, ITestOutputHelper output)
    : OwnedNavigationsSetOperationsRelationalTestBase<OwnedNavigationsPGLiteFixture>(fixture, output)
{
    [DeferredSpecification("Projecting an owned collection through Concat loses repeated elements in non-tracking queries.")]
    public override async Task Over_associate_collection_projected(QueryTrackingBehavior queryTrackingBehavior)
    {
        Task AssertProjection() => AssertQuery(
            ss => ss.Set<RootEntity>().OrderBy(e => e.Id).Select(e =>
                e.AssociateCollection.Where(r => r.Int == 8).Concat(e.AssociateCollection.Where(r => r.String == "foo"))),
            assertOrder: true,
            elementAsserter: (expected, actual) => AssertCollection(expected, actual, elementSorter: e => e.Id),
            queryTrackingBehavior: queryTrackingBehavior);

        if (queryTrackingBehavior == QueryTrackingBehavior.TrackAll)
        {
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(AssertProjection);
            Assert.Equal(CoreStrings.OwnedEntitiesCannotBeTrackedWithoutTheirOwner, exception.Message);
        }
        else
        {
            await AssertProjection();
        }
    }
}

public sealed class OwnedNavigationsStructuralEqualitySpecificationTests(OwnedNavigationsPGLiteFixture fixture, ITestOutputHelper output)
    : OwnedNavigationsStructuralEqualityRelationalTestBase<OwnedNavigationsPGLiteFixture>(fixture, output);

public sealed class OwnedNavigationsPGLiteFixture : OwnedNavigationsRelationalFixtureBase
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
        base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));
}
