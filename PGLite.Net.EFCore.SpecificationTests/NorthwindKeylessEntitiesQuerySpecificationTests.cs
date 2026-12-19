using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class NorthwindKeylessEntitiesQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindKeylessEntitiesQueryRelationalTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
    [DeferredSpecification("Northwind fixture does not seed the Categories table required by the full 'Alphabetical list of products' view.")]
    public override Task KeylessEntity_by_database_view(bool async) =>
        base.KeylessEntity_by_database_view(async);

    [DeferredSpecification("Northwind defining query relies on SQL Server-specific query filter/view seeding not yet wired in NorthwindPGLiteContext.")]
    public override Task KeylessEntity_with_nav_defining_query(bool async) =>
        base.KeylessEntity_with_nav_defining_query(async);
}
