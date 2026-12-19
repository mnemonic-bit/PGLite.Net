using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

[DeferredSpecification("Single-user PGLite allows one physical connection at a time; transaction isolation tests open a second connection while a transaction is uncommitted.")]
public sealed class TransactionSpecificationTests(TransactionSpecificationTests.PGLiteFixture fixture)
    : TransactionTestBase<TransactionSpecificationTests.PGLiteFixture>(fixture)
{
    protected override bool SnapshotSupported => true;

    protected override bool AmbientTransactionsSupported => true;

    protected override bool DirtyReadsOccur => false;

    protected override DbContext CreateContextWithConnectionString()
    {
        var options = Fixture.AddOptions(
                new DbContextOptionsBuilder()
                    .UsePGLite(((PGLiteTestStore)TestStore).Database))
            .UseInternalServiceProvider(Fixture.ServiceProvider);

        return new DbContext(options.Options);
    }

    public sealed class PGLiteFixture : TransactionFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
    }
}
