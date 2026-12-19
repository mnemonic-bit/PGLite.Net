using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.EntityFrameworkCore.Update;

namespace PGLiteNet.SpecificationTests;

public sealed class StoreValueGenerationSpecificationTests(
    StoreValueGenerationSpecificationTests.PGLiteFixture fixture)
    : StoreValueGenerationTestBase<StoreValueGenerationSpecificationTests.PGLiteFixture>(fixture)
{
    protected override int ShouldExecuteInNumberOfCommands(
        EntityState firstOperationType,
        EntityState? secondOperationType,
        GeneratedValues generatedValues,
        bool withSameEntityType) => 1;

    public sealed class PGLiteFixture : StoreValueGenerationFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);

            foreach (var property in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetProperties()))
            {
                if (property.GetComputedColumnSql() is not null)
                    property.SetIsStored(true);
            }
        }
    }
}
