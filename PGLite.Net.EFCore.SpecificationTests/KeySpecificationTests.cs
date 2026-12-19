using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class CompositeKeyEndToEndSpecificationTests(
    CompositeKeyEndToEndSpecificationTests.CompositeKeyEndToEndPGLiteFixture fixture)
    : CompositeKeyEndToEndTestBase<CompositeKeyEndToEndSpecificationTests.CompositeKeyEndToEndPGLiteFixture>(fixture)
{
    public sealed class CompositeKeyEndToEndPGLiteFixture : CompositeKeyEndToEndFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
    }
}

public sealed class NullKeysSpecificationTests(NullKeysSpecificationTests.NullKeysPGLiteFixture fixture)
    : NullKeysTestBase<NullKeysSpecificationTests.NullKeysPGLiteFixture>(fixture)
{
    public sealed class NullKeysPGLiteFixture : NullKeysFixtureBase
    {
        protected override string StoreName => "StringsContext";
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
    }
}
