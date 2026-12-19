using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class FunkyDataQuerySpecificationTests(
    FunkyDataQuerySpecificationTests.FunkyDataQueryPGLiteFixture fixture)
    : FunkyDataQueryTestBase<FunkyDataQuerySpecificationTests.FunkyDataQueryPGLiteFixture>(fixture)
{
    [DeferredSpecification("Npgsql cannot read an empty PostgreSQL string as a char.")]
    public override Task String_FirstOrDefault_and_LastOrDefault(bool async) =>
        base.String_FirstOrDefault_and_LastOrDefault(async);

    public sealed class FunkyDataQueryPGLiteFixture : FunkyDataQueryFixtureBase, ITestSqlLoggerFactory
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
        public TestSqlLoggerFactory TestSqlLoggerFactory => (TestSqlLoggerFactory)ListLoggerFactory;
    }
}
