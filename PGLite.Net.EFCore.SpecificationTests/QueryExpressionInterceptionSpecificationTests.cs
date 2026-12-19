using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class QueryExpressionInterceptionSpecificationTests(QueryExpressionInterceptionSpecificationTests.PGLiteFixture fixture)
    : QueryExpressionInterceptionTestBase(fixture), IClassFixture<QueryExpressionInterceptionSpecificationTests.PGLiteFixture>
{
    public sealed class PGLiteFixture : InterceptionFixtureBase
    {
        protected override string StoreName => "QueryExpressionInterception";
        protected override bool ShouldSubscribeToDiagnosticListener => true;
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        protected override IServiceCollection InjectInterceptors(
            IServiceCollection services, IEnumerable<IInterceptor> interceptors) =>
            base.InjectInterceptors(TestStoreFactory.AddProviderServices(services), interceptors);
    }
}
