using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestModels.Northwind;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class MappingQuerySpecificationTests(MappingQuerySpecificationTests.PGLiteFixture fixture)
    : MappingQueryTestBase<MappingQuerySpecificationTests.PGLiteFixture>(fixture)
{
    public sealed class PGLiteFixture : MappingQueryFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        protected override string DatabaseSchema => "public";

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);

            var customer = modelBuilder.Entity<MappedCustomer>();
            customer.ToTable("Customers", DatabaseSchema);
            customer.Property(e => e.CompanyName2).HasColumnName("CompanyName");

            modelBuilder.Entity<MappedEmployee>().Property(e => e.EmployeeID).HasColumnType("int");
        }

        protected override Task SeedAsync(PoolableDbContext context)
        {
            var data = NorthwindData.Instance;
            context.AddRange(data.Customers.Select(e => new MappedCustomer
            {
                CustomerID = e.CustomerID,
                CompanyName2 = e.CompanyName
            }));
            context.AddRange(data.Employees.Select(e => new MappedEmployee
            {
                EmployeeID = e.EmployeeID,
                City2 = e.City
            }));
            context.AddRange(data.Orders.Select(e => new MappedOrder
            {
                OrderID = e.OrderID,
                ShipVia2 = (ShipVia?)e.ShipVia
            }));
            return context.SaveChangesAsync();
        }
    }
}
