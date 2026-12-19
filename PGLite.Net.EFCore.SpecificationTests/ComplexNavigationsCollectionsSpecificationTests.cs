using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.TestModels.ComplexNavigationsModel;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure.Internal;
using Npgsql.EntityFrameworkCore.PostgreSQL.Query.Internal;

namespace PGLiteNet.SpecificationTests;

public sealed class ComplexNavigationsCollectionsQuerySpecificationTests(ComplexNavigationsQueryPGLiteFixture fixture)
    : ComplexNavigationsCollectionsQueryRelationalTestBase<ComplexNavigationsQueryPGLiteFixture>(fixture)
{
}

public sealed class ComplexNavigationsCollectionsSplitQuerySpecificationTests(ComplexNavigationsQueryPGLiteFixture fixture)
    : ComplexNavigationsCollectionsSplitQueryRelationalTestBase<ComplexNavigationsQueryPGLiteFixture>(fixture)
{
}

public sealed class ComplexNavigationsCollectionsSharedTypeQuerySpecificationTests(ComplexNavigationsSharedTypeQueryPGLiteFixture fixture)
    : ComplexNavigationsCollectionsSharedTypeQueryRelationalTestBase<ComplexNavigationsSharedTypeQueryPGLiteFixture>(fixture)
{
}

public sealed class ComplexNavigationsCollectionsSplitSharedTypeQuerySpecificationTests(ComplexNavigationsSharedTypeQueryPGLiteFixture fixture)
    : ComplexNavigationsCollectionsSplitSharedTypeQueryRelationalTestBase<ComplexNavigationsSharedTypeQueryPGLiteFixture>(fixture)
{
}

public sealed class ComplexNavigationsQueryPGLiteFixture : ComplexNavigationsQueryRelationalFixtureBase
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
        base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));

    protected override IServiceCollection AddServices(IServiceCollection services) =>
        base.AddServices(services).Replace(ServiceDescriptor.Singleton<IQuerySqlGeneratorFactory, LinqNullOrderingSqlGeneratorFactory>());

    protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
    {
        base.OnModelCreating(modelBuilder, context);
        modelBuilder.Entity<Level1>().Property(l => l.Date).HasColumnType("timestamp without time zone");
        modelBuilder.Entity<Level2>().Property(l => l.Date).HasColumnType("timestamp without time zone");
    }
}

public sealed class ComplexNavigationsSharedTypeQueryPGLiteFixture : ComplexNavigationsSharedTypeQueryRelationalFixtureBase
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
        base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));

    protected override IServiceCollection AddServices(IServiceCollection services) =>
        base.AddServices(services).Replace(ServiceDescriptor.Singleton<IQuerySqlGeneratorFactory, LinqNullOrderingSqlGeneratorFactory>());

    protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
    {
        base.OnModelCreating(modelBuilder, context);
        modelBuilder.Entity<Level1>().Property(l => l.Date).HasColumnType("timestamp without time zone");
        modelBuilder.Entity("Level1.OneToOne_Required_PK1#Level2").Property("Date").HasColumnType("timestamp without time zone");
    }
}

#pragma warning disable EF1001
internal sealed class LinqNullOrderingSqlGeneratorFactory(
    QuerySqlGeneratorDependencies dependencies,
    IRelationalTypeMappingSource typeMappingSource,
    INpgsqlSingletonOptions options) : IQuerySqlGeneratorFactory
{
    public QuerySqlGenerator Create() =>
        new NpgsqlQuerySqlGenerator(dependencies, typeMappingSource, reverseNullOrderingEnabled: true, options.PostgresVersion);
}
#pragma warning restore EF1001
