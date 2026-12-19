using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestModels.CompositeKeysModel;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class CompositeKeysQuerySpecificationTests(CompositeKeysQueryPGLiteFixture fixture)
    : CompositeKeysQueryRelationalTestBase<CompositeKeysQueryPGLiteFixture>(fixture);

public sealed class CompositeKeysSplitQuerySpecificationTests(CompositeKeysQueryPGLiteFixture fixture)
    : CompositeKeysSplitQueryRelationalTestBase<CompositeKeysQueryPGLiteFixture>(fixture);

public sealed class CompositeKeysQueryPGLiteFixture : CompositeKeysQueryRelationalFixtureBase
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
        base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));

    protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
    {
        base.OnModelCreating(modelBuilder, context);
        modelBuilder.Entity<CompositeOne>().Property(e => e.Date).HasColumnType("timestamp without time zone");
        modelBuilder.Entity<CompositeTwo>().Property(e => e.Date).HasColumnType("timestamp without time zone");
    }
}
