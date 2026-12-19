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

public sealed class TPTTableSplittingSpecificationTests(ITestOutputHelper testOutputHelper)
    : TPTTableSplittingTestBase(null!, testOutputHelper)
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;

    [DeferredSpecification("The TPT mapping requires the FuelTank's parent row in CombustionEngines.")]
    public override Task Can_insert_dependent_with_just_one_parent() =>
        base.Can_insert_dependent_with_just_one_parent();
}
