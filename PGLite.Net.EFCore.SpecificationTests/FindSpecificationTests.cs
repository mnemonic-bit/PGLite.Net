using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class FindSpecificationTests(FindSpecificationTests.PGLiteFixture fixture)
    : FindTestBase<FindSpecificationTests.PGLiteFixture>(fixture)
{
    protected override TestFinder Finder { get; } = new FindViaSetFinder();

    public sealed class PGLiteFixture : FindFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
            base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));
    }
}
