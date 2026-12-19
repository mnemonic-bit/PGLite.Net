using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class OptimisticConcurrencySpecificationTests(OptimisticConcurrencySpecificationTests.PGLiteFixture fixture)
    : OptimisticConcurrencyRelationalTestBase<OptimisticConcurrencySpecificationTests.PGLiteFixture, byte[]>(fixture)
{
    protected override void UseTransaction(DatabaseFacade facade, IDbContextTransaction transaction) =>
        facade.UseTransaction(transaction.GetDbTransaction());

    public sealed class PGLiteFixture : F1BytesPGLiteFixture
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;
    }
}
