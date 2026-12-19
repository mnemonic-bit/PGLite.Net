using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class QueryFilterFuncletizationSpecificationTests(
    QueryFilterFuncletizationSpecificationTests.PGLiteFixture fixture)
    : QueryFilterFuncletizationTestBase<QueryFilterFuncletizationSpecificationTests.PGLiteFixture>(fixture)
{
    public sealed class PGLiteFixture : QueryFilterFuncletizationRelationalFixture
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
            base.AddOptions(builder)
                .UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));
    }
}
