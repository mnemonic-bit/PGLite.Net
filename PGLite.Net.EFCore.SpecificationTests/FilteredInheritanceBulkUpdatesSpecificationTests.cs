using Microsoft.EntityFrameworkCore.BulkUpdates;
using Xunit.Abstractions;

namespace PGLiteNet.SpecificationTests;

public sealed class TPHFiltersInheritanceBulkUpdatesSpecificationTests(
    TPHFiltersInheritanceBulkUpdatesPGLiteFixture fixture, ITestOutputHelper output)
    : FiltersInheritanceBulkUpdatesRelationalTestBase<TPHFiltersInheritanceBulkUpdatesPGLiteFixture>(fixture, output)
{
    protected override void ClearLog() => Fixture.TestSqlLoggerFactory.Clear();
}

public sealed class TPHFiltersInheritanceBulkUpdatesPGLiteFixture : TPHInheritanceBulkUpdatesPGLiteFixture
{
    public override bool EnableFilters => true;
}

public sealed class TPTFiltersInheritanceBulkUpdatesSpecificationTests(
    TPTFiltersInheritanceBulkUpdatesPGLiteFixture fixture, ITestOutputHelper output)
    : TPTFiltersInheritanceBulkUpdatesTestBase<TPTFiltersInheritanceBulkUpdatesPGLiteFixture>(fixture, output)
{
    protected override void ClearLog() => Fixture.TestSqlLoggerFactory.Clear();
}

public sealed class TPTFiltersInheritanceBulkUpdatesPGLiteFixture : TPTInheritanceBulkUpdatesPGLiteFixture
{
    public override bool EnableFilters => true;
}

public sealed class TPCFiltersInheritanceBulkUpdatesSpecificationTests(
    TPCFiltersInheritanceBulkUpdatesPGLiteFixture fixture, ITestOutputHelper output)
    : TPCFiltersInheritanceBulkUpdatesTestBase<TPCFiltersInheritanceBulkUpdatesPGLiteFixture>(fixture, output)
{
    protected override void ClearLog() => Fixture.TestSqlLoggerFactory.Clear();
}

public sealed class TPCFiltersInheritanceBulkUpdatesPGLiteFixture : TPCInheritanceBulkUpdatesPGLiteFixture
{
    public override bool EnableFilters => true;
}
