using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Associations.Navigations;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit.Abstractions;

namespace PGLiteNet.SpecificationTests;

public sealed class NavigationsCollectionSpecificationTests(NavigationsPGLiteFixture fixture, ITestOutputHelper output)
    : NavigationsCollectionRelationalTestBase<NavigationsPGLiteFixture>(fixture, output);

public sealed class NavigationsIncludeSpecificationTests(NavigationsPGLiteFixture fixture, ITestOutputHelper output)
    : NavigationsIncludeRelationalTestBase<NavigationsPGLiteFixture>(fixture, output);

public sealed class NavigationsMiscellaneousSpecificationTests(NavigationsPGLiteFixture fixture, ITestOutputHelper output)
    : NavigationsMiscellaneousRelationalTestBase<NavigationsPGLiteFixture>(fixture, output);

public sealed class NavigationsPrimitiveCollectionSpecificationTests(NavigationsPGLiteFixture fixture, ITestOutputHelper output)
    : NavigationsPrimitiveCollectionRelationalTestBase<NavigationsPGLiteFixture>(fixture, output);

public sealed class NavigationsProjectionSpecificationTests(NavigationsPGLiteFixture fixture, ITestOutputHelper output)
    : NavigationsProjectionRelationalTestBase<NavigationsPGLiteFixture>(fixture, output);

public sealed class NavigationsSetOperationsSpecificationTests(NavigationsPGLiteFixture fixture, ITestOutputHelper output)
    : NavigationsSetOperationsRelationalTestBase<NavigationsPGLiteFixture>(fixture, output);

public sealed class NavigationsStructuralEqualitySpecificationTests(NavigationsPGLiteFixture fixture, ITestOutputHelper output)
    : NavigationsStructuralEqualityRelationalTestBase<NavigationsPGLiteFixture>(fixture, output);

public sealed class NavigationsPGLiteFixture : NavigationsRelationalFixtureBase
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
        base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));
}
