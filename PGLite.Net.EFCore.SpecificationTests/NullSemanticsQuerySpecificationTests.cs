using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestModels.NullSemanticsModel;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class NullSemanticsQuerySpecificationTests(
    NullSemanticsQuerySpecificationTests.NullSemanticsQueryPGLiteFixture fixture)
    : NullSemanticsQueryTestBase<NullSemanticsQuerySpecificationTests.NullSemanticsQueryPGLiteFixture>(fixture)
{
    protected override void ClearLog() => Fixture.TestSqlLoggerFactory.Clear();

    protected override NullSemanticsContext CreateContext(bool useRelationalNulls = false)
    {
        if (!useRelationalNulls)
            return Fixture.CreateContext();

        var builder = new DbContextOptionsBuilder(Fixture.CreateOptions())
            .UseNpgsql(options => options.UseRelationalNulls());
        var context = new NullSemanticsContext(builder.Options);
        context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        return context;
    }

    public sealed class NullSemanticsQueryPGLiteFixture : NullSemanticsQueryFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
    }
}
