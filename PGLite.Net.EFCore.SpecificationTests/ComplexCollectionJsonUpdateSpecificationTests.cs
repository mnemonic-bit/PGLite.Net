using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.EntityFrameworkCore.Update;

namespace PGLiteNet.SpecificationTests;

public sealed class ComplexCollectionJsonUpdateSpecificationTests(
    ComplexCollectionJsonUpdateSpecificationTests.PGLiteFixture fixture)
    : ComplexCollectionJsonUpdateTestBase<ComplexCollectionJsonUpdateSpecificationTests.PGLiteFixture>(fixture)
{
    public sealed class PGLiteFixture : ComplexCollectionJsonUpdateFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;
    }
}
