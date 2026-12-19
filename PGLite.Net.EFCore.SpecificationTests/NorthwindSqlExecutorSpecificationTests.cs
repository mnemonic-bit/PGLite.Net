using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestModels.Northwind;
using Npgsql;

namespace PGLiteNet.SpecificationTests;

public sealed class NorthwindSqlExecutorSpecificationTests(NorthwindSqlExecutorPGLiteFixture fixture)
    : SqlExecutorTestBase<NorthwindSqlExecutorPGLiteFixture>(fixture)
{
    protected override DbParameter CreateDbParameter(string name, object value) =>
        new NpgsqlParameter { ParameterName = name, Value = value };

    protected override string TenMostExpensiveProductsSproc => """SELECT * FROM "Ten Most Expensive Products"()""";
    protected override string CustomerOrderHistorySproc => """SELECT * FROM "CustOrderHist"(@CustomerID)""";
    protected override string CustomerOrderHistoryWithGeneratedParameterSproc => """SELECT * FROM "CustOrderHist"({0})""";
}

public sealed class NorthwindSqlExecutorPGLiteFixture : NorthwindQueryPGLiteFixture<SqlExecutorModelCustomizer>
{
    protected override async Task SeedAsync(NorthwindContext context)
    {
        await base.SeedAsync(context);
        await context.Database.ExecuteSqlRawAsync("""
            CREATE FUNCTION "Ten Most Expensive Products"()
            RETURNS TABLE ("ProductName" text, "UnitPrice" numeric)
            LANGUAGE SQL AS $$
                SELECT p."ProductName"::text, p."UnitPrice"
                FROM "Products" AS p
                ORDER BY p."UnitPrice" DESC
                LIMIT 10
            $$;

            CREATE FUNCTION "CustOrderHist"(text)
            RETURNS TABLE ("ProductName" text, "Quantity" integer)
            LANGUAGE SQL AS $$
                SELECT p."ProductName"::text, SUM(d."Quantity")::integer
                FROM "Orders" AS o
                JOIN "Order Details" AS d ON d."OrderID" = o."OrderID"
                JOIN "Products" AS p ON p."ProductID" = d."ProductID"
                WHERE o."CustomerID" = $1
                GROUP BY p."ProductName"
            $$;
            """);
    }
}
