using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class NorthwindSetOperationsQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindSetOperationsQueryRelationalTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
    public override Task Client_eval_Union_FirstOrDefault(bool async) =>
        Assert.ThrowsAsync<InvalidOperationException>(() => base.Client_eval_Union_FirstOrDefault(async));

    [DeferredSpecification("PostgreSQL string comparison is case-sensitive by default; upstream Northwind test relies on case-insensitive collation.")]
    public override Task Select_Union_different_fields_in_anonymous_with_subquery(bool async) =>
        base.Select_Union_different_fields_in_anonymous_with_subquery(async);
}
