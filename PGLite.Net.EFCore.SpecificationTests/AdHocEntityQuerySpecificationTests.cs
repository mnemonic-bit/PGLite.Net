using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class OwnedEntityQuerySpecificationTests() : OwnedEntityQueryRelationalTestBase(null!)
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    protected override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
        base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));
}

public sealed class SharedTypeQuerySpecificationTests() : SharedTypeQueryRelationalTestBase(null!)
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    public override async Task Can_use_shared_type_entity_type_in_query_filter_with_from_sql(bool async)
    {
        var contextFactory = await InitializeAsync<QuotedSharedTypeContext>(
            seed: context => context.SeedAsync());

        using var context = contextFactory.CreateContext();
        var query = context.Set<ViewQuery24601>();
        Assert.Empty(async ? await query.ToListAsync() : query.ToList());
    }

    private sealed class QuotedSharedTypeContext(DbContextOptions options) : MyContextRelational24601(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<ViewQuery24601>()
                .HasQueryFilter(e => Set<Dictionary<string, object>>("STET")
                    .FromSqlRaw("""SELECT * FROM "STET" """)
                    .Select(i => (string)i["Value"]).Contains(e.Value));
        }
    }
}
