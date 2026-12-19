using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class WithConstructorsSpecificationTests(
    WithConstructorsSpecificationTests.WithConstructorsPGLiteFixture fixture)
    : WithConstructorsTestBase<WithConstructorsSpecificationTests.WithConstructorsPGLiteFixture>(fixture)
{
    protected override void UseTransaction(DatabaseFacade facade, IDbContextTransaction transaction) =>
        facade.UseTransaction(transaction.GetDbTransaction());

    public sealed class WithConstructorsPGLiteFixture : WithConstructorsFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);
            modelBuilder.Entity<BlogQuery>().HasNoKey().ToSqlQuery("SELECT * FROM \"Blog\"");
        }
    }
}

public sealed class OverzealousInitializationSpecificationTests(
    OverzealousInitializationSpecificationTests.OverzealousInitializationPGLiteFixture fixture)
    : OverzealousInitializationTestBase<OverzealousInitializationSpecificationTests.OverzealousInitializationPGLiteFixture>(fixture)
{
    public sealed class OverzealousInitializationPGLiteFixture : OverzealousInitializationFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
    }
}
