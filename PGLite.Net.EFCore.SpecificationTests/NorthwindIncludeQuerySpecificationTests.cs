using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class NorthwindEFPropertyIncludeQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindEFPropertyIncludeQueryTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
    public override Task Include_collection_with_last_no_orderby(bool async) =>
        NorthwindIncludeAssertions.RejectUnorderedLastAsync(() => base.Include_collection_with_last_no_orderby(async));
}

public sealed class NorthwindIncludeNoTrackingQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindIncludeNoTrackingQueryTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
    public override Task Include_collection_with_last_no_orderby(bool async) =>
        NorthwindIncludeAssertions.RejectUnorderedLastAsync(() => base.Include_collection_with_last_no_orderby(async));
}

public sealed class NorthwindIncludeQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindIncludeQueryRelationalTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
}

public sealed class NorthwindStringIncludeQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindStringIncludeQueryTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
    public override Task Include_collection_with_last_no_orderby(bool async) =>
        NorthwindIncludeAssertions.RejectUnorderedLastAsync(() => base.Include_collection_with_last_no_orderby(async));
}

public sealed class NorthwindSplitIncludeQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindSplitIncludeQueryTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
}

public sealed class NorthwindSplitIncludeNoTrackingQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindSplitIncludeNoTrackingQueryTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
}

internal static class NorthwindIncludeAssertions
{
    public static async Task RejectUnorderedLastAsync(Func<Task> query) =>
        Assert.Equal(RelationalStrings.LastUsedWithoutOrderBy(nameof(Enumerable.Last)),
            (await Assert.ThrowsAsync<InvalidOperationException>(query)).Message);
}
