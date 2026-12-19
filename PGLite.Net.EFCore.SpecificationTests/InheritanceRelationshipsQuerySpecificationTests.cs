using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class InheritanceRelationshipsQuerySpecificationTests(InheritanceRelationshipsQueryPGLiteFixture fixture)
    : InheritanceRelationshipsQueryRelationalTestBase<InheritanceRelationshipsQueryPGLiteFixture>(fixture)
{
    protected override void ClearLog() => Fixture.TestSqlLoggerFactory.Clear();
}

public sealed class InheritanceRelationshipsQueryPGLiteFixture : InheritanceRelationshipsQueryRelationalFixture
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
        base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));
}

public sealed class TPCRelationshipsQuerySpecificationTests(TPCRelationshipsQuerySpecificationTests.PGLiteFixture fixture)
    : TPCRelationshipsQueryTestBase<TPCRelationshipsQuerySpecificationTests.PGLiteFixture>(fixture)
{
    protected override void ClearLog() => Fixture.TestSqlLoggerFactory.Clear();

    public sealed class PGLiteFixture : TPCRelationshipsQueryRelationalFixture
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
            base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));
    }
}

public sealed class TPTRelationshipsQuerySpecificationTests(TPTRelationshipsQuerySpecificationTests.PGLiteFixture fixture)
    : TPTRelationshipsQueryTestBase<TPTRelationshipsQuerySpecificationTests.PGLiteFixture>(fixture)
{
    protected override void ClearLog() => Fixture.TestSqlLoggerFactory.Clear();

    public sealed class PGLiteFixture : TPTRelationshipsQueryRelationalFixture
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
            base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));
    }
}
