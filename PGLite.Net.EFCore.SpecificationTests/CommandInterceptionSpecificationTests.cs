using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class CommandInterceptionSpecificationTests(CommandInterceptionSpecificationTests.PGLiteFixture fixture)
    : CommandInterceptionTestBase(fixture), IClassFixture<CommandInterceptionSpecificationTests.PGLiteFixture>
{
    public sealed class PGLiteFixture : CommandInterceptionPGLiteFixture
    {
        protected override bool ShouldSubscribeToDiagnosticListener => false;
    }
}

public sealed class CommandInterceptionWithDiagnosticsSpecificationTests(
    CommandInterceptionWithDiagnosticsSpecificationTests.PGLiteFixture fixture)
    : CommandInterceptionTestBase(fixture),
        IClassFixture<CommandInterceptionWithDiagnosticsSpecificationTests.PGLiteFixture>
{
    public sealed class PGLiteFixture : CommandInterceptionPGLiteFixture
    {
        protected override bool ShouldSubscribeToDiagnosticListener => true;
    }
}

public abstract class CommandInterceptionPGLiteFixture : InterceptionTestBase.InterceptionFixtureBase
{
    protected override string StoreName => "CommandInterception";
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    protected override IServiceCollection InjectInterceptors(
        IServiceCollection services, IEnumerable<IInterceptor> interceptors) =>
        base.InjectInterceptors(TestStoreFactory.AddProviderServices(services), interceptors);
}
