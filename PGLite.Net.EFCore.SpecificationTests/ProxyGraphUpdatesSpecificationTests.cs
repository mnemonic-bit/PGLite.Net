using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;

namespace PGLiteNet.SpecificationTests;

public sealed class ProxyGraphUpdatesSpecificationTests(ProxyGraphUpdatesSpecificationTests.PGLiteFixture fixture)
    : ProxyGraphUpdatesTestBase<ProxyGraphUpdatesSpecificationTests.PGLiteFixture>(fixture)
{
    protected override bool DoesLazyLoading => true;

    protected override bool DoesChangeTracking => true;

    protected override void UseTransaction(DatabaseFacade facade, IDbContextTransaction transaction) =>
        facade.UseTransaction(transaction.GetDbTransaction());

    public sealed class PGLiteFixture : ProxyGraphUpdatesFixtureBase
    {
        protected override string StoreName => "ProxyGraphUpdates";

        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;

        protected override IServiceCollection AddServices(IServiceCollection services) =>
            base.AddServices(services.AddEntityFrameworkProxies());

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
            base.AddOptions(builder.UseLazyLoadingProxies().UseChangeTrackingProxies())
                .UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));
    }
}
