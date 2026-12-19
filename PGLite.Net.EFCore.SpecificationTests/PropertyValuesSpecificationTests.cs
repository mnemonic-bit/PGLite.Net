using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

[DeferredSpecification("Staged coverage for property values, mapping, and change tracking.")]
public sealed class PropertyValuesSpecificationTests(PropertyValuesSpecificationTests.PGLiteFixture fixture)
    : PropertyValuesRelationalTestBase<PropertyValuesSpecificationTests.PGLiteFixture>(fixture)
{
    public sealed class PGLiteFixture : PropertyValuesRelationalFixture
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);
            modelBuilder.Entity<PastEmployee>().Property(employee => employee.TerminationDate)
                .HasColumnType("timestamp without time zone");
            modelBuilder.Entity<Building>().Property(building => building.Value).HasPrecision(18, 2);
            modelBuilder.Entity<CurrentEmployee>().Property(employee => employee.LeaveBalance).HasPrecision(18, 2);
        }
    }
}
