using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class TransactionInterceptionSpecificationTests(TransactionInterceptionSpecificationTests.PGLiteFixture fixture)
    : TransactionInterceptionPGLiteTestBase(fixture), IClassFixture<TransactionInterceptionSpecificationTests.PGLiteFixture>
{
    public sealed class PGLiteFixture : TransactionInterceptionPGLiteFixture
    {
        protected override bool ShouldSubscribeToDiagnosticListener => false;
    }
}

public sealed class TransactionInterceptionWithDiagnosticsSpecificationTests(
    TransactionInterceptionWithDiagnosticsSpecificationTests.PGLiteFixture fixture)
    : TransactionInterceptionPGLiteTestBase(fixture),
        IClassFixture<TransactionInterceptionWithDiagnosticsSpecificationTests.PGLiteFixture>
{
    public sealed class PGLiteFixture : TransactionInterceptionPGLiteFixture
    {
        protected override bool ShouldSubscribeToDiagnosticListener => true;
    }
}

public abstract class TransactionInterceptionPGLiteTestBase(TransactionInterceptionPGLiteFixture fixture)
    : TransactionInterceptionTestBase(fixture)
{
    public override async Task<UniverseContext> SeedAsync(UniverseContext context)
    {
        try
        {
            await context.Database.OpenConnectionAsync();
            return context;
        }
        catch
        {
            await context.DisposeAsync();
            throw;
        }
    }
}

public abstract class TransactionInterceptionPGLiteFixture : InterceptionTestBase.InterceptionFixtureBase
{
    protected override string StoreName => "TransactionInterception";
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    protected override IServiceCollection InjectInterceptors(
        IServiceCollection services, IEnumerable<IInterceptor> interceptors) =>
        base.InjectInterceptors(TestStoreFactory.AddProviderServices(services), interceptors);
}
