using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class LoadSpecificationTests(LoadSpecificationTests.LoadPGLiteFixture fixture)
    : LoadTestBase<LoadSpecificationTests.LoadPGLiteFixture>(fixture)
{
    public sealed class LoadPGLiteFixture : LoadFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
    }
}

public sealed class FieldsOnlyLoadSpecificationTests(FieldsOnlyLoadSpecificationTests.FieldsOnlyLoadPGLiteFixture fixture)
    : FieldsOnlyLoadTestBase<FieldsOnlyLoadSpecificationTests.FieldsOnlyLoadPGLiteFixture>(fixture)
{
    public sealed class FieldsOnlyLoadPGLiteFixture : FieldsOnlyLoadFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
    }
}

public sealed class IncludeOneToOneSpecificationTests(
    IncludeOneToOneSpecificationTests.OneToOneQueryPGLiteFixture fixture)
    : IncludeOneToOneTestBase<IncludeOneToOneSpecificationTests.OneToOneQueryPGLiteFixture>(fixture)
{
    public sealed class OneToOneQueryPGLiteFixture : OneToOneQueryFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
    }
}
