using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.BulkUpdates;
using Microsoft.EntityFrameworkCore.TestModels.InheritanceModel;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit.Abstractions;

namespace PGLiteNet.SpecificationTests;

public sealed class TPHInheritanceBulkUpdatesSpecificationTests(
    TPHInheritanceBulkUpdatesPGLiteFixture fixture, ITestOutputHelper output)
    : TPHInheritanceBulkUpdatesTestBase<TPHInheritanceBulkUpdatesPGLiteFixture>(fixture, output)
{
}

public sealed class TPHInheritanceBulkUpdatesPGLiteFixture : TPHInheritanceBulkUpdatesFixture
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;

    protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
    {
        base.OnModelCreating(modelBuilder, context);
        modelBuilder.Entity<AnimalQuery>().HasNoKey().ToSqlQuery("""SELECT * FROM "Animals" """);
    }
}

public sealed class TPTInheritanceBulkUpdatesSpecificationTests(
    TPTInheritanceBulkUpdatesPGLiteFixture fixture, ITestOutputHelper output)
    : TPTInheritanceBulkUpdatesTestBase<TPTInheritanceBulkUpdatesPGLiteFixture>(fixture, output)
{
}

public sealed class TPTInheritanceBulkUpdatesPGLiteFixture : TPTInheritanceBulkUpdatesFixture
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;
}

public sealed class TPCInheritanceBulkUpdatesSpecificationTests(
    TPCInheritanceBulkUpdatesPGLiteFixture fixture, ITestOutputHelper output)
    : TPCInheritanceBulkUpdatesTestBase<TPCInheritanceBulkUpdatesPGLiteFixture>(fixture, output)
{
}

public sealed class TPCInheritanceBulkUpdatesPGLiteFixture : TPCInheritanceBulkUpdatesFixture
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;

    public override bool UseGeneratedKeys => false;
}
