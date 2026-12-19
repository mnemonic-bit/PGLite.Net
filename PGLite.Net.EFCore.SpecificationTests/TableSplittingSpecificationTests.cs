using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestModels.TransportationModel;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit.Abstractions;

namespace PGLiteNet.SpecificationTests;

public sealed class TableSplittingSpecificationTests(ITestOutputHelper testOutputHelper)
    : TableSplittingTestBase(null!, testOutputHelper)
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Engine>().ToTable("Vehicles")
            .Property(e => e.Computed).HasComputedColumnSql("1", stored: true);
    }
}
