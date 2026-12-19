using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class PrimitiveCollectionsQuerySpecificationTests(PrimitiveCollectionsQuerySpecificationTests.PGLiteFixture fixture)
    : PrimitiveCollectionsQueryRelationalTestBase<PrimitiveCollectionsQuerySpecificationTests.PGLiteFixture>(fixture)
{
    public override Task Column_collection_equality_inline_collection_with_parameters()
    {
        var (i, j) = (1, 10);

        return AssertQuery(
            ss => ss.Set<PrimitiveCollectionsEntity>().Where(c => c.Ints == new[] { i, j }),
            ss => ss.Set<PrimitiveCollectionsEntity>().Where(c => c.Ints.SequenceEqual(new[] { i, j })));
    }

    public override Task Project_collection_of_nullable_ints_with_paging2() =>
        AssertQuery(
            ss => ss.Set<PrimitiveCollectionsEntity>().OrderBy(e => e.Id)
                .Select(e => e.NullableInts.OrderBy(i => i != null).ThenBy(i => i).Skip(1).ToList()),
            ss => ss.Set<PrimitiveCollectionsEntity>().OrderBy(e => e.Id)
                .Select(e => e.NullableInts.OrderBy(i => i).Skip(1).ToList()),
            assertOrder: true,
            elementAsserter: (expected, actual) => AssertCollection(expected, actual, elementSorter: i => i));

    public override Task Project_multiple_collections() =>
        AssertQuery(
            ss => ss.Set<PrimitiveCollectionsEntity>().OrderBy(e => e.Id).Select(e => new
            {
                Ints = e.Ints.ToList(),
                OrderedInts = e.Ints.OrderByDescending(i => i).ToList(),
                FilteredDateTimes = e.DateTimes.Where(d => d.Day != 1).ToList(),
                FilteredDateTimes2 = e.DateTimes.Where(d => d > new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc)).ToList()
            }),
            elementAsserter: (expected, actual) =>
            {
                AssertCollection(expected.Ints, actual.Ints, ordered: true);
                AssertCollection(expected.OrderedInts, actual.OrderedInts, ordered: true);
                AssertCollection(expected.FilteredDateTimes, actual.FilteredDateTimes, elementSorter: d => d);
                AssertCollection(expected.FilteredDateTimes2, actual.FilteredDateTimes2, elementSorter: d => d);
            },
            assertOrder: true);

    public sealed class PGLiteFixture : PrimitiveCollectionsQueryFixtureBase, ITestSqlLoggerFactory
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        public TestSqlLoggerFactory TestSqlLoggerFactory => (TestSqlLoggerFactory)ListLoggerFactory;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
            base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));
    }
}
