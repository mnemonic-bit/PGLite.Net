using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class AdHocNavigationsQuerySpecificationTests() : AdHocNavigationsQueryRelationalTestBase(null!)
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    protected override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
        base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));

    public override async Task Reference_include_on_derived_type_with_sibling_works()
    {
        var contextFactory = await InitializeAsync<Context7312>(
            onModelCreating: model => model.Entity<Context7312.ProposalLeave>()
                .Property(e => e.LeaveStart).HasColumnType("timestamp without time zone"),
            seed: context => context.SeedAsync());

        using var context = contextFactory.CreateContext();
        Assert.Single(context.Proposals.OfType<Context7312.ProposalLeave>().Include(e => e.LeaveType).ToList());
    }
}

public sealed class AdHocQueryFiltersQuerySpecificationTests() : AdHocQueryFiltersQueryRelationalTestBase(null!)
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
}
