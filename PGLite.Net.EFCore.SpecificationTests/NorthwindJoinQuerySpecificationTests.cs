using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class NorthwindJoinQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindJoinQueryRelationalTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
}
