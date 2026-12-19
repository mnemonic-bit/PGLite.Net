using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

namespace PGLiteNet.SpecificationTests;

public sealed class DesignTimeSpecificationTests(DesignTimeSpecificationTests.PGLiteFixture fixture)
    : DesignTimeTestBase<DesignTimeSpecificationTests.PGLiteFixture>(fixture)
{
    protected override Assembly ProviderAssembly => typeof(NpgsqlDbContextOptionsBuilder).Assembly;

    public sealed class PGLiteFixture : DesignTimeFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
    }
}
