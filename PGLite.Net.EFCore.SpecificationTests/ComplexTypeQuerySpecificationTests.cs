using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class ComplexTypeQuerySpecificationTests(ComplexTypeQuerySpecificationTests.PGLiteFixture fixture)
    : ComplexTypeQueryRelationalTestBase<ComplexTypeQuerySpecificationTests.PGLiteFixture>(fixture)
{
    public sealed class PGLiteFixture : ComplexTypeQueryRelationalFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
    }
}
