using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestModels.Northwind;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public class NorthwindPGLiteContext(DbContextOptions options) : NorthwindRelationalContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employee>(b =>
        {
            b.Property(e => e.EmployeeID).HasColumnType("int");
            b.Property(e => e.ReportsTo).HasColumnType("int");
        });

        modelBuilder.Entity<Order>(b =>
        {
            b.Property(o => o.EmployeeID).HasColumnType("int");
            b.Property(o => o.OrderDate).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<CustomerQuery>().ToSqlQuery("""
            SELECT c."CustomerID", c."Address", c."City", c."CompanyName", c."ContactName", c."ContactTitle",
                   c."Country", c."Fax", c."Phone", c."PostalCode", c."Region"
            FROM "Customers" AS c
            """);

        modelBuilder.Entity<OrderQuery>().ToSqlQuery("""
            SELECT o."CustomerID"
            FROM "Orders" AS o
            """);

        modelBuilder.Entity<ProductQuery>().ToSqlQuery("""
            SELECT p."ProductID", p."ProductName", 'Food' AS "CategoryName"
            FROM "Products" AS p
            """);
    }
}

public sealed class NorthwindQueryPGLiteFixture<TModelCustomizer> : NorthwindQueryRelationalFixture<TModelCustomizer>
    where TModelCustomizer : ITestModelCustomizer, new()
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    protected override Type ContextType => typeof(NorthwindPGLiteContext);

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
        base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));

    protected override async Task SeedAsync(NorthwindContext context)
    {
        await base.SeedAsync(context);
        await context.Database.ExecuteSqlRawAsync("""
            CREATE VIEW "Alphabetical list of products" AS
            SELECT p."ProductID", p."ProductName", 'Food' AS "CategoryName"
            FROM "Products" AS p
            WHERE NOT p."Discontinued";
            """);
    }
}
