using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestModels.Northwind;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Npgsql;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class SqlQuerySpecificationTests(SqlQuerySpecificationTests.PGLiteFixture fixture)
    : SqlQueryTestBase<SqlQuerySpecificationTests.PGLiteFixture>(fixture)
{
    private const string UnspecifiedRawSqlTimestamp =
        "Npgsql infers timestamp with time zone for untyped DateTime parameters in raw SQL and rejects the upstream Unspecified values.";

    [DeferredSpecification(UnspecifiedRawSqlTimestamp)]
    public override Task SqlQueryRaw_queryable_multiple_composed_with_closure_parameters(bool async) =>
        base.SqlQueryRaw_queryable_multiple_composed_with_closure_parameters(async);

    [DeferredSpecification(UnspecifiedRawSqlTimestamp)]
    public override Task SqlQueryRaw_queryable_multiple_composed_with_parameters_and_closure_parameters(bool async) =>
        base.SqlQueryRaw_queryable_multiple_composed_with_parameters_and_closure_parameters(async);

    [DeferredSpecification(UnspecifiedRawSqlTimestamp)]
    public override Task SqlQuery_queryable_multiple_composed_with_parameters_and_closure_parameters_interpolated(bool async) =>
        base.SqlQuery_queryable_multiple_composed_with_parameters_and_closure_parameters_interpolated(async);

    public override async Task SqlQueryRaw_queryable_simple_different_cased_columns_and_not_enough_columns_throws(bool async)
    {
        using var context = CreateContext();
        var query = context.Database.SqlQueryRaw<UnmappedCustomer>("""
            SELECT "PostalCode" AS "PostalCODE", "Phone", "Fax", "CustomerID", "Country", "ContactTitle",
                   "ContactName", "CompanyName", "City", "Address" FROM "Customers"
            """);

        var error = async
            ? await Assert.ThrowsAsync<InvalidOperationException>(() => query.ToListAsync())
            : Assert.Throws<InvalidOperationException>(() => query.ToList());
        Assert.Equal(RelationalStrings.FromSqlMissingColumn("Region"), error.Message);
    }

    protected override DbParameter CreateDbParameter(string name, object value) =>
        new NpgsqlParameter { ParameterName = name, Value = value };

    public sealed class PGLiteFixture : NorthwindQueryPGLiteFixture<NoopModelCustomizer>
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);

            var orders = modelBuilder.Entity<Order>();
            orders.Property(e => e.Freight);
            orders.Property(e => e.RequiredDate).HasColumnType("timestamp without time zone");
            orders.Property(e => e.ShippedDate).HasColumnType("timestamp without time zone");
            orders.Property(e => e.ShipAddress);
            orders.Property(e => e.ShipCity);
            orders.Property(e => e.ShipCountry);
            orders.Property(e => e.ShipName);
            orders.Property(e => e.ShipPostalCode);
            orders.Property(e => e.ShipRegion);
            orders.Property(e => e.ShipVia);

            var employees = modelBuilder.Entity<Employee>();
            employees.Property(e => e.Address);
            employees.Property(e => e.BirthDate).HasColumnType("timestamp without time zone");
            employees.Property(e => e.Extension);
            employees.Property(e => e.HireDate).HasColumnType("timestamp without time zone");
            employees.Property(e => e.HomePhone);
            employees.Property(e => e.LastName).IsRequired(false);
            employees.Property(e => e.Notes);
            employees.Property(e => e.Photo);
            employees.Property(e => e.PhotoPath);
            employees.Property(e => e.PostalCode);
            employees.Property(e => e.Region);
            employees.Property(e => e.TitleOfCourtesy);

            var products = modelBuilder.Entity<Product>();
            products.Property(e => e.ReorderLevel);
            products.Property(e => e.UnitsOnOrder);
        }
    }
}
