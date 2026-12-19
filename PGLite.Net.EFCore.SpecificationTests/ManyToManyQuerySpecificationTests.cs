using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace PGLiteNet.SpecificationTests;

public sealed class ManyToManyQuerySpecificationTests(ManyToManyQueryPGLiteFixture fixture)
    : ManyToManyQueryRelationalTestBase<ManyToManyQueryPGLiteFixture>(fixture)
{
}

public sealed class ManyToManyNoTrackingQuerySpecificationTests(ManyToManyQueryPGLiteFixture fixture)
    : ManyToManyNoTrackingQueryRelationalTestBase<ManyToManyQueryPGLiteFixture>(fixture)
{
}

public sealed class ManyToManyQueryPGLiteFixture : ManyToManyQueryRelationalFixture
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
        base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));

    protected override IServiceCollection AddServices(IServiceCollection services) =>
        base.AddServices(services).Replace(ServiceDescriptor.Singleton<IQuerySqlGeneratorFactory, LinqNullOrderingSqlGeneratorFactory>());

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);
        configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp without time zone");
    }
}

public sealed class TPTManyToManyQuerySpecificationTests(TPTManyToManyQueryPGLiteFixture fixture)
    : TPTManyToManyQueryRelationalTestBase<TPTManyToManyQueryPGLiteFixture>(fixture)
{
}

public sealed class TPTManyToManyNoTrackingQuerySpecificationTests(TPTManyToManyQueryPGLiteFixture fixture)
    : TPTManyToManyNoTrackingQueryRelationalTestBase<TPTManyToManyQueryPGLiteFixture>(fixture)
{
}

public sealed class TPTManyToManyQueryPGLiteFixture : TPTManyToManyQueryRelationalFixture
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
        base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));

    protected override IServiceCollection AddServices(IServiceCollection services) =>
        base.AddServices(services).Replace(ServiceDescriptor.Singleton<IQuerySqlGeneratorFactory, LinqNullOrderingSqlGeneratorFactory>());

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);
        configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp without time zone");
    }
}

public sealed class TPCManyToManyQuerySpecificationTests(TPCManyToManyQueryPGLiteFixture fixture)
    : TPCManyToManyQueryRelationalTestBase<TPCManyToManyQueryPGLiteFixture>(fixture)
{
}

public sealed class TPCManyToManyNoTrackingQuerySpecificationTests(TPCManyToManyQueryPGLiteFixture fixture)
    : TPCManyToManyNoTrackingQueryRelationalTestBase<TPCManyToManyQueryPGLiteFixture>(fixture)
{
}

public sealed class TPCManyToManyQueryPGLiteFixture : TPCManyToManyQueryRelationalFixture
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
        base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));

    protected override IServiceCollection AddServices(IServiceCollection services) =>
        base.AddServices(services).Replace(ServiceDescriptor.Singleton<IQuerySqlGeneratorFactory, LinqNullOrderingSqlGeneratorFactory>());

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);
        configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp without time zone");
    }
}
