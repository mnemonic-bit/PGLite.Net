using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestModels.Northwind;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class NorthwindAsNoTrackingQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindAsNoTrackingQueryTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
}

public sealed class NorthwindAsTrackingQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindAsTrackingQueryTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
}

public sealed class NorthwindChangeTrackingQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindChangeTrackingQueryTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
    protected override NorthwindContext CreateNoTrackingContext() =>
        new NorthwindPGLiteContext(new DbContextOptionsBuilder(Fixture.CreateOptions())
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking).Options);
}

public sealed class NorthwindCompiledQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindCompiledQueryTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
}

public sealed class NorthwindQueryFiltersQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NorthwindQueryFiltersCustomizer> fixture)
    : NorthwindQueryFiltersQueryTestBase<NorthwindQueryPGLiteFixture<NorthwindQueryFiltersCustomizer>>(fixture)
{
}

public sealed class NorthwindQueryTaggingQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindQueryTaggingQueryTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
}
