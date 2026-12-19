using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Associations.ComplexJson;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit.Abstractions;

namespace PGLiteNet.SpecificationTests;

public sealed class ComplexJsonBulkUpdateSpecificationTests(
    ComplexJsonPGLiteFixture fixture, ITestOutputHelper output)
    : ComplexJsonBulkUpdateRelationalTestBase<ComplexJsonPGLiteFixture>(fixture, output);

public sealed class ComplexJsonCollectionSpecificationTests(
    ComplexJsonPGLiteFixture fixture, ITestOutputHelper output)
    : ComplexJsonCollectionRelationalTestBase<ComplexJsonPGLiteFixture>(fixture, output);

public sealed class ComplexJsonMiscellaneousSpecificationTests(
    ComplexJsonPGLiteFixture fixture, ITestOutputHelper output)
    : ComplexJsonMiscellaneousRelationalTestBase<ComplexJsonPGLiteFixture>(fixture, output);

public sealed class ComplexJsonPrimitiveCollectionSpecificationTests(
    ComplexJsonPGLiteFixture fixture, ITestOutputHelper output)
    : ComplexJsonPrimitiveCollectionRelationalTestBase<ComplexJsonPGLiteFixture>(fixture, output);

public sealed class ComplexJsonProjectionSpecificationTests(
    ComplexJsonPGLiteFixture fixture, ITestOutputHelper output)
    : ComplexJsonProjectionRelationalTestBase<ComplexJsonPGLiteFixture>(fixture, output);

public sealed class ComplexJsonSetOperationsSpecificationTests(
    ComplexJsonPGLiteFixture fixture, ITestOutputHelper output)
    : ComplexJsonSetOperationsRelationalTestBase<ComplexJsonPGLiteFixture>(fixture, output);

public sealed class ComplexJsonStructuralEqualitySpecificationTests(
    ComplexJsonPGLiteFixture fixture, ITestOutputHelper output)
    : ComplexJsonStructuralEqualityRelationalTestBase<ComplexJsonPGLiteFixture>(fixture, output);

public sealed class ComplexJsonPGLiteFixture : ComplexJsonRelationalFixtureBase
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
        base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));
}
