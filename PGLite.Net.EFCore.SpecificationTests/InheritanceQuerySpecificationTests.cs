using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestModels.InheritanceModel;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit.Abstractions;

namespace PGLiteNet.SpecificationTests;

public sealed class TPHInheritanceQuerySpecificationTests(
    TPHInheritanceQueryPGLiteFixture fixture, ITestOutputHelper output)
    : TPHInheritanceQueryTestBase<TPHInheritanceQueryPGLiteFixture>(fixture, output)
{
}

public sealed class TPHInheritanceQueryPGLiteFixture : TPHInheritanceQueryFixture
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;

    protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
    {
        base.OnModelCreating(modelBuilder, context);
        modelBuilder.Entity<AnimalQuery>().HasNoKey().ToSqlQuery("""SELECT * FROM "Animals" """);
    }
}

public sealed class TPTInheritanceQuerySpecificationTests(
    TPTInheritanceQueryPGLiteFixture fixture, ITestOutputHelper output)
    : TPTInheritanceQueryTestBase<TPTInheritanceQueryPGLiteFixture>(fixture, output)
{
}

public sealed class TPTInheritanceQueryPGLiteFixture : TPTInheritanceQueryFixture
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;
}

public sealed class TPCInheritanceQuerySpecificationTests(
    TPCInheritanceQueryPGLiteFixture fixture, ITestOutputHelper output)
    : TPCInheritanceQueryTestBase<TPCInheritanceQueryPGLiteFixture>(fixture, output)
{
}

public sealed class TPCInheritanceQueryPGLiteFixture : TPCInheritanceQueryFixture
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;
}
