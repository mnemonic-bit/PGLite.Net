using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class KeysWithConvertersSpecificationTests(KeysWithConvertersSpecificationTests.PGLiteFixture fixture)
    : KeysWithConvertersTestBase<KeysWithConvertersSpecificationTests.PGLiteFixture>(fixture)
{
    public sealed class PGLiteFixture : KeysWithConvertersFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
            builder.UseNpgsql(options => options.MinBatchSize(1));
    }
}
