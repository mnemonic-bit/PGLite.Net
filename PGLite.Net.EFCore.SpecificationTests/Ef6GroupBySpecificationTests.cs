using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace PGLiteNet.SpecificationTests;

public sealed class Ef6GroupBySpecificationTests(Ef6GroupBySpecificationTests.Ef6GroupByPGLiteFixture fixture)
    : Ef6GroupByTestBase<Ef6GroupBySpecificationTests.Ef6GroupByPGLiteFixture>(fixture)
{
    public sealed class Ef6GroupByPGLiteFixture : Ef6GroupByFixtureBase, ITestSqlLoggerFactory
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
        public TestSqlLoggerFactory TestSqlLoggerFactory => (TestSqlLoggerFactory)ListLoggerFactory;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
            base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));

        protected override IServiceCollection AddServices(IServiceCollection services) =>
            base.AddServices(services).Replace(ServiceDescriptor.Singleton<IQuerySqlGeneratorFactory, LinqNullOrderingSqlGeneratorFactory>());

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);
            modelBuilder.Entity<OrderForLinq>().Property(e => e.OrderDate).HasColumnType("timestamp without time zone");
        }
    }
}
