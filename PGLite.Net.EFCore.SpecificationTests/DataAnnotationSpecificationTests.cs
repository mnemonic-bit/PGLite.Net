using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class DataAnnotationSpecificationTests(
    DataAnnotationSpecificationTests.DataAnnotationPGLiteFixture fixture)
    : DataAnnotationRelationalTestBase<DataAnnotationSpecificationTests.DataAnnotationPGLiteFixture>(fixture)
{
    protected override TestHelpers TestHelpers => PGLiteTestHelpers.Instance;

    protected override void UseTransaction(DatabaseFacade facade, IDbContextTransaction transaction) =>
        facade.UseTransaction(transaction.GetDbTransaction());

    [DeferredSpecification("PostgreSQL does not auto-update the byte[] timestamp column on row changes.")]
    public override Task TimestampAttribute_throws_if_value_in_database_changed() =>
        base.TimestampAttribute_throws_if_value_in_database_changed();

    public sealed class DataAnnotationPGLiteFixture : DataAnnotationRelationalFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;
    }
}
