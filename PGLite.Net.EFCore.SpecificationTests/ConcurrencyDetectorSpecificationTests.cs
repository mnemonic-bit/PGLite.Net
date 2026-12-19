using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class ConcurrencyDetectorEnabledSpecificationTests(ConcurrencyDetectorEnabledSpecificationTests.PGLiteFixture fixture)
    : ConcurrencyDetectorEnabledRelationalTestBase<ConcurrencyDetectorEnabledSpecificationTests.PGLiteFixture>(fixture)
{
    public sealed class PGLiteFixture : ConcurrencyDetectorFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
    }
}

public sealed class ConcurrencyDetectorDisabledSpecificationTests(ConcurrencyDetectorDisabledSpecificationTests.PGLiteFixture fixture)
    : ConcurrencyDetectorDisabledRelationalTestBase<ConcurrencyDetectorDisabledSpecificationTests.PGLiteFixture>(fixture)
{
    public sealed class PGLiteFixture : ConcurrencyDetectorFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
            base.AddOptions(builder).EnableThreadSafetyChecks(false);
    }
}
