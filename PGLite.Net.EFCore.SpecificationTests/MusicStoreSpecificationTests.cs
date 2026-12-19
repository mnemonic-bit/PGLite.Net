using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestModels.MusicStore;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class MusicStoreSpecificationTests(MusicStoreSpecificationTests.PGLiteFixture fixture)
    : MusicStoreTestBase<MusicStoreSpecificationTests.PGLiteFixture>(fixture)
{
    public sealed class PGLiteFixture : MusicStoreFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);
            modelBuilder.Entity<CartItem>().Property(e => e.DateCreated).HasColumnType("timestamp without time zone");
            modelBuilder.Entity<Order>().Property(e => e.OrderDate).HasColumnType("timestamp without time zone");
        }
    }
}
