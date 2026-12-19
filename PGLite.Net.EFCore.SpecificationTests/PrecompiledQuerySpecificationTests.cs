using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Npgsql;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;
using Xunit;
using Xunit.Abstractions;

namespace PGLiteNet.SpecificationTests;

public sealed class PrecompiledQuerySpecificationTests(
    PrecompiledQuerySpecificationTests.PGLiteFixture fixture, ITestOutputHelper output)
    : PrecompiledQueryRelationalTestBase(fixture, output), IClassFixture<PrecompiledQuerySpecificationTests.PGLiteFixture>
{
    public sealed class PGLiteFixture : PrecompiledQueryRelationalFixture
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        public override PrecompiledQueryTestHelpers PrecompiledQueryTestHelpers => PGLitePrecompiledQueryTestHelpers.Instance;

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
            configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp without time zone");
        }
    }
}

public sealed class AdHocPrecompiledQuerySpecificationTests(ITestOutputHelper output)
    : AdHocPrecompiledQueryRelationalTestBase(null!, output)
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    protected override PrecompiledQueryTestHelpers PrecompiledQueryTestHelpers => PGLitePrecompiledQueryTestHelpers.Instance;
}

public sealed class PrecompiledSqlPregenerationSpecificationTests(
    PrecompiledSqlPregenerationSpecificationTests.PGLiteFixture fixture, ITestOutputHelper output)
    : PrecompiledSqlPregenerationQueryRelationalTestBase(fixture, output),
        IClassFixture<PrecompiledSqlPregenerationSpecificationTests.PGLiteFixture>
{
    public sealed class PGLiteFixture : PrecompiledSqlPregenerationQueryRelationalFixture
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        public override PrecompiledQueryTestHelpers PrecompiledQueryTestHelpers => PGLitePrecompiledQueryTestHelpers.Instance;
    }
}

internal sealed class PGLitePrecompiledQueryTestHelpers : PrecompiledQueryTestHelpers
{
    public static PGLitePrecompiledQueryTestHelpers Instance { get; } = new();

    protected override IEnumerable<MetadataReference> BuildProviderMetadataReferences()
    {
        yield return MetadataReference.CreateFromFile(typeof(NpgsqlDbContextOptionsBuilder).Assembly.Location);
        yield return MetadataReference.CreateFromFile(typeof(NpgsqlConnection).Assembly.Location);
        yield return MetadataReference.CreateFromFile(typeof(PGLitePrecompiledQueryTestHelpers).Assembly.Location);
    }
}
