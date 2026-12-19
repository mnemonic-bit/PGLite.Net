using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

[DeferredSpecification("Staged coverage for field mapping and transaction reuse across contexts.")]
public sealed class FieldMappingSpecificationTests(FieldMappingSpecificationTests.PGLiteFixture fixture)
    : FieldMappingTestBase<FieldMappingSpecificationTests.PGLiteFixture>(fixture)
{
    protected override void UseTransaction(DatabaseFacade facade, IDbContextTransaction transaction) =>
        facade.UseTransaction(transaction.GetDbTransaction());

    public sealed class PGLiteFixture : FieldMappingFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;
    }
}
