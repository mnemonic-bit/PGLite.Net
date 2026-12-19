using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestModels.OptionalDependent;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class OptionalDependentQuerySpecificationTests(
    OptionalDependentQuerySpecificationTests.OptionalDependentQueryPGLiteFixture fixture)
    : OptionalDependentQueryTestBase<OptionalDependentQuerySpecificationTests.OptionalDependentQueryPGLiteFixture>(fixture)
{
    public sealed class OptionalDependentQueryPGLiteFixture : OptionalDependentQueryFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);

            modelBuilder.Entity<OptionalDependentEntityAllOptional>().OwnsOne(
                e => e.Json,
                json => json.OwnsOne(e => e.OpNav2, nav => nav.Property(e => e.ReqNested2)
                    .HasColumnType("timestamp without time zone")));

            modelBuilder.Entity<OptionalDependentEntitySomeRequired>().OwnsOne(e => e.Json, json =>
            {
                json.OwnsOne(e => e.OpNav2, nav => nav.Property(e => e.ReqNested2)
                    .HasColumnType("timestamp without time zone"));
                json.OwnsOne(e => e.ReqNav2, nav => nav.Property(e => e.ReqNested2)
                    .HasColumnType("timestamp without time zone"));
            });
        }
    }
}
