using Microsoft.EntityFrameworkCore.Query;

namespace PGLiteNet.SpecificationTests;

public sealed class TPHFiltersInheritanceQuerySpecificationTests(
    TPHFiltersInheritanceQueryPGLiteFixture fixture)
    : FiltersInheritanceQueryTestBase<TPHFiltersInheritanceQueryPGLiteFixture>(fixture)
{
}

public sealed class TPHFiltersInheritanceQueryPGLiteFixture : TPHInheritanceQueryPGLiteFixture
{
    public override bool EnableFilters => true;
}

public sealed class TPTFiltersInheritanceQuerySpecificationTests(
    TPTFiltersInheritanceQueryPGLiteFixture fixture)
    : TPTFiltersInheritanceQueryTestBase<TPTFiltersInheritanceQueryPGLiteFixture>(fixture)
{
}

public sealed class TPTFiltersInheritanceQueryPGLiteFixture : TPTInheritanceQueryPGLiteFixture
{
    public override bool EnableFilters => true;
}

public sealed class TPCFiltersInheritanceQuerySpecificationTests(
    TPCFiltersInheritanceQueryPGLiteFixture fixture)
    : TPCFiltersInheritanceQueryTestBase<TPCFiltersInheritanceQueryPGLiteFixture>(fixture)
{
}

public sealed class TPCFiltersInheritanceQueryPGLiteFixture : TPCInheritanceQueryPGLiteFixture
{
    public override bool EnableFilters => true;
}
