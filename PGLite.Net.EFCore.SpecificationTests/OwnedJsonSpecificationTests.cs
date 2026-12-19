using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Associations.OwnedJson;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit.Abstractions;

namespace PGLiteNet.SpecificationTests;

public sealed class OwnedJsonBulkUpdateSpecificationTests(OwnedJsonPGLiteFixture fixture, ITestOutputHelper output)
    : OwnedJsonBulkUpdateRelationalTestBase<OwnedJsonPGLiteFixture>(fixture, output);

public sealed class OwnedJsonCollectionSpecificationTests(OwnedJsonPGLiteFixture fixture, ITestOutputHelper output)
    : OwnedJsonCollectionRelationalTestBase<OwnedJsonPGLiteFixture>(fixture, output);

public sealed class OwnedJsonMiscellaneousSpecificationTests(OwnedJsonPGLiteFixture fixture, ITestOutputHelper output)
    : OwnedJsonMiscellaneousRelationalTestBase<OwnedJsonPGLiteFixture>(fixture, output);

public sealed class OwnedJsonPrimitiveCollectionSpecificationTests(OwnedJsonPGLiteFixture fixture, ITestOutputHelper output)
    : OwnedJsonPrimitiveCollectionRelationalTestBase<OwnedJsonPGLiteFixture>(fixture, output);

public sealed class OwnedJsonProjectionSpecificationTests(OwnedJsonPGLiteFixture fixture, ITestOutputHelper output)
    : OwnedJsonProjectionRelationalTestBase<OwnedJsonPGLiteFixture>(fixture, output);

public sealed class OwnedJsonStructuralEqualitySpecificationTests(OwnedJsonPGLiteFixture fixture, ITestOutputHelper output)
    : OwnedJsonStructuralEqualityRelationalTestBase<OwnedJsonPGLiteFixture>(fixture, output);

public sealed class OwnedJsonPGLiteFixture : OwnedJsonRelationalFixtureBase
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
        base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));
}
