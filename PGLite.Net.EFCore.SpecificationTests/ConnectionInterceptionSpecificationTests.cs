using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class ConnectionInterceptionSpecificationTests(ConnectionInterceptionSpecificationTests.PGLiteFixture fixture)
    : ConnectionInterceptionPGLiteTestBase(fixture), IClassFixture<ConnectionInterceptionSpecificationTests.PGLiteFixture>
{
    public sealed class PGLiteFixture : ConnectionInterceptionPGLiteFixture
    {
        protected override bool ShouldSubscribeToDiagnosticListener => false;
    }
}

public sealed class ConnectionInterceptionWithDiagnosticsSpecificationTests(
    ConnectionInterceptionWithDiagnosticsSpecificationTests.PGLiteFixture fixture)
    : ConnectionInterceptionPGLiteTestBase(fixture),
        IClassFixture<ConnectionInterceptionWithDiagnosticsSpecificationTests.PGLiteFixture>
{
    public sealed class PGLiteFixture : ConnectionInterceptionPGLiteFixture
    {
        protected override bool ShouldSubscribeToDiagnosticListener => true;
    }
}

public abstract class ConnectionInterceptionPGLiteTestBase(ConnectionInterceptionPGLiteFixture fixture)
    : ConnectionInterceptionTestBase(fixture)
{
    private const string DisposalReason = "Npgsql does not raise DbConnection.Disposed when the connection is disposed.";

    [DeferredSpecification(DisposalReason)]
    public override Task Intercept_connection_creation_passively(bool async) =>
        base.Intercept_connection_creation_passively(async);

    [DeferredSpecification(DisposalReason)]
    public override Task Intercept_connection_to_override_creation(bool async) =>
        base.Intercept_connection_to_override_creation(async);

    [DeferredSpecification(DisposalReason)]
    public override Task Intercept_connection_to_override_connection_after_creation(bool async) =>
        base.Intercept_connection_to_override_connection_after_creation(async);

    [DeferredSpecification(DisposalReason)]
    public override Task Intercept_connection_creation_with_multiple_interceptors(bool async) =>
        base.Intercept_connection_creation_with_multiple_interceptors(async);

    protected override DbContextOptionsBuilder ConfigureProvider(DbContextOptionsBuilder optionsBuilder) =>
        optionsBuilder.UseNpgsql();

    protected override BadUniverseContext CreateBadUniverse(DbContextOptionsBuilder optionsBuilder) =>
        new(optionsBuilder.UseNpgsql(new NpgsqlConnection(), contextOwnsConnection: true).Options);
}

public abstract class ConnectionInterceptionPGLiteFixture : InterceptionTestBase.InterceptionFixtureBase
{
    protected override string StoreName => "ConnectionInterception";
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    protected override IServiceCollection InjectInterceptors(
        IServiceCollection services, IEnumerable<IInterceptor> interceptors) =>
        base.InjectInterceptors(TestStoreFactory.AddProviderServices(services), interceptors);
}
