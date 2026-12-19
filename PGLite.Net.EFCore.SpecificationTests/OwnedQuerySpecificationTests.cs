using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class OwnedQuerySpecificationTests(OwnedQuerySpecificationTests.PGLiteFixture fixture)
    : OwnedQueryRelationalTestBase<OwnedQuerySpecificationTests.PGLiteFixture>(fixture)
{
    public sealed class PGLiteFixture : RelationalOwnedQueryFixture
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
            base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);
            modelBuilder.Entity<OwnedPerson>().OwnsMany(person => person.Orders, orders =>
                orders.IndexerProperty<DateTime>("OrderDate").HasColumnType("timestamp without time zone"));
        }
    }
}
