using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.TestModels.ConferencePlanner;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class ConferencePlannerSpecificationTests(ConferencePlannerSpecificationTests.PGLiteFixture fixture)
    : ConferencePlannerTestBase<ConferencePlannerSpecificationTests.PGLiteFixture>(fixture)
{
    protected override void UseTransaction(DatabaseFacade facade, IDbContextTransaction transaction) =>
        facade.UseTransaction(transaction.GetDbTransaction());

    public sealed class PGLiteFixture : ConferencePlannerFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);

            var session = modelBuilder.Entity<Session>();
            session.Property(e => e.StartTime).HasConversion(value => value!.Value.ToUniversalTime(), value => value);
            session.Property(e => e.EndTime).HasConversion(value => value!.Value.ToUniversalTime(), value => value);
        }
    }
}
