using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace PGLiteNet.SpecificationTests;

public sealed class ApiConsistencySpecificationTests(ApiConsistencySpecificationTests.PGLiteFixture fixture)
    : ApiConsistencyTestBase<ApiConsistencySpecificationTests.PGLiteFixture>(fixture)
{
    protected override Assembly TargetAssembly => typeof(PGLiteOptionsExtensions).Assembly;

    protected override void AddServices(ServiceCollection serviceCollection) =>
        PGLiteTestStoreFactory.Instance.AddProviderServices(serviceCollection);

    public sealed class PGLiteFixture : ApiConsistencyFixtureBase
    {
        public override HashSet<Type> FluentApiTypes { get; } = [typeof(PGLiteOptionsExtensions)];
    }
}
