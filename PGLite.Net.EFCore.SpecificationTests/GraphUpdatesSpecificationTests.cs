using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class GraphUpdatesSpecificationTests(GraphUpdatesSpecificationTests.PGLiteFixture fixture)
    : GraphUpdatesTestBase<GraphUpdatesSpecificationTests.PGLiteFixture>(fixture)
{
    protected override void UseTransaction(DatabaseFacade facade, IDbContextTransaction transaction) =>
        facade.UseTransaction(transaction.GetDbTransaction());

    public sealed class PGLiteFixture : GraphUpdatesFixtureBase
    {
        protected override string StoreName => "GraphUpdates";

        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
            base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);

            modelBuilder.Entity<AccessState>(entity =>
            {
                entity.Property(e => e.AccessStateId).ValueGeneratedNever();
                entity.HasData(new AccessState { AccessStateId = 1 });
            });
            modelBuilder.Entity<Cruiser>(entity =>
            {
                entity.Property(e => e.IdUserState).HasDefaultValue(1);
                entity.HasOne(e => e.UserState).WithMany(e => e.Users).HasForeignKey(e => e.IdUserState);
            });
            modelBuilder.Entity<AccessStateWithSentinel>(entity =>
            {
                entity.Property(e => e.AccessStateWithSentinelId).ValueGeneratedNever();
                entity.HasData(new AccessStateWithSentinel { AccessStateWithSentinelId = 1 });
            });
            modelBuilder.Entity<CruiserWithSentinel>(entity =>
            {
                entity.Property(e => e.IdUserState).HasDefaultValue(1).HasSentinel(667);
                entity.HasOne(e => e.UserState).WithMany(e => e.Users).HasForeignKey(e => e.IdUserState);
            });

            modelBuilder.Entity<SomethingOfCategoryA>().Property<int>("CategoryId").HasDefaultValue(1);
            modelBuilder.Entity<SomethingOfCategoryB>().Property(e => e.CategoryId).HasDefaultValue(2);
            modelBuilder.Entity<CompositeKeyWith<int>>().Property(e => e.PrimaryGroup).HasDefaultValue(1).HasSentinel(1);
            modelBuilder.Entity<CompositeKeyWith<bool>>().Property(e => e.PrimaryGroup).HasDefaultValue(true);
            modelBuilder.Entity<CompositeKeyWith<bool?>>().Property(e => e.PrimaryGroup).HasDefaultValue(true);
        }
    }
}
