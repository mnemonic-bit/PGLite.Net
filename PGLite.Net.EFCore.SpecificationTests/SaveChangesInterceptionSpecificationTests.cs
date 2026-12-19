using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class SaveChangesInterceptionSpecificationTests(SaveChangesInterceptionSpecificationTests.PGLiteFixture fixture)
    : SaveChangesInterceptionTestBase(fixture), IClassFixture<SaveChangesInterceptionSpecificationTests.PGLiteFixture>
{
    public sealed class PGLiteFixture : SaveChangesInterceptionPGLiteFixture
    {
        protected override string StoreName => "SaveChangesInterception";
        protected override bool ShouldSubscribeToDiagnosticListener => false;
    }
}

public sealed class SaveChangesInterceptionWithDiagnosticsSpecificationTests(
    SaveChangesInterceptionWithDiagnosticsSpecificationTests.PGLiteFixture fixture)
    : SaveChangesInterceptionTestBase(fixture),
        IClassFixture<SaveChangesInterceptionWithDiagnosticsSpecificationTests.PGLiteFixture>
{
    public sealed class PGLiteFixture : SaveChangesInterceptionPGLiteFixture
    {
        protected override string StoreName => "SaveChangesInterceptionWithDiagnostics";
        protected override bool ShouldSubscribeToDiagnosticListener => true;
    }
}

public abstract class SaveChangesInterceptionPGLiteFixture : InterceptionTestBase.InterceptionFixtureBase
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    protected override IServiceCollection InjectInterceptors(
        IServiceCollection services, IEnumerable<IInterceptor> interceptors) =>
        base.InjectInterceptors(TestStoreFactory.AddProviderServices(services), interceptors);
}
