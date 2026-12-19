/*
Copyright (c) 2002-2021, Npgsql

Permission to use, copy, modify, and distribute this software and its
documentation for any purpose, without fee, and without a written agreement
is hereby granted, provided that the above copyright notice and this
paragraph and the following two paragraphs appear in all copies.

IN NO EVENT SHALL NPGSQL BE LIABLE TO ANY PARTY FOR DIRECT, INDIRECT,
SPECIAL, INCIDENTAL, OR CONSEQUENTIAL DAMAGES, INCLUDING LOST PROFITS,
ARISING OUT OF THE USE OF THIS SOFTWARE AND ITS DOCUMENTATION, EVEN IF
Npgsql HAS BEEN ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.

NPGSQL SPECIFICALLY DISCLAIMS ANY WARRANTIES, INCLUDING, BUT NOT LIMITED
TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR
PURPOSE. THE SOFTWARE PROVIDED HEREUNDER IS ON AN "AS IS" BASIS, AND Npgsql
HAS NO OBLIGATIONS TO PROVIDE MAINTENANCE, SUPPORT, UPDATES, ENHANCEMENTS,
OR MODIFICATIONS.
*/

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class UdfDbFunctionSpecificationTests(UdfDbFunctionSpecificationTests.PGLiteFixture fixture)
    : UdfDbFunctionTestBase<UdfDbFunctionSpecificationTests.PGLiteFixture>(fixture)
{
    public sealed class PGLiteFixture : UdfFixtureBase
    {
        protected override string StoreName => "UdfDbFunction";

        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
            configurationBuilder.DefaultTypeMapping<DateTime>().HasColumnType("timestamp without time zone");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);

            modelBuilder.Entity<Order>().Property(o => o.OrderDate).HasColumnType("timestamp without time zone");

            modelBuilder.HasDbFunction(typeof(UDFSqlContext).GetMethod(nameof(UDFSqlContext.IsDateStatic))!).IsBuiltIn(false);
            modelBuilder.HasDbFunction(typeof(UDFSqlContext).GetMethod(nameof(UDFSqlContext.IsDateInstance))!).IsBuiltIn(false);
            modelBuilder.HasDbFunction(typeof(UDFSqlContext).GetMethod(nameof(UDFSqlContext.MyCustomLengthStatic))!)
                .HasTranslation(args => new SqlFunctionExpression(
                    "length", args, nullable: true, argumentsPropagateNullability: [true], typeof(long), typeMapping: null));
            modelBuilder.HasDbFunction(typeof(UDFSqlContext).GetMethod(nameof(UDFSqlContext.MyCustomLengthInstance))!)
                .HasName("length");

            var timestamp = context.GetService<IRelationalTypeMappingSource>().GetMapping("timestamp without time zone");
            modelBuilder.HasDbFunction(typeof(UDFSqlContext).GetMethod(nameof(UDFSqlContext.GetCustomerWithMostOrdersAfterDateStatic))!)
                .HasParameter("startDate").Metadata.TypeMapping = timestamp;
            modelBuilder.HasDbFunction(typeof(UDFSqlContext).GetMethod(nameof(UDFSqlContext.GetCustomerWithMostOrdersAfterDateInstance))!)
                .HasParameter("startDate").Metadata.TypeMapping = timestamp;
        }

        protected override async Task SeedAsync(DbContext context)
        {
            await base.SeedAsync(context);

            await context.Database.ExecuteSqlRawAsync(
                """
CREATE FUNCTION "CustomerOrderCount" ("customerId" INTEGER) RETURNS INTEGER
AS $$ SELECT COUNT("Id")::INTEGER FROM "Orders" WHERE "CustomerId" = $1 $$
LANGUAGE SQL;

CREATE FUNCTION "StarValue" ("starCount" INTEGER, value TEXT) RETURNS TEXT
AS $$ SELECT repeat('*', $1) || $2 $$
LANGUAGE SQL;

CREATE FUNCTION "StarValue" ("starCount" INTEGER, value INTEGER) RETURNS TEXT
AS $$ SELECT repeat('*', $1) || $2 $$
LANGUAGE SQL;

CREATE FUNCTION "DollarValue" ("starCount" INTEGER, value TEXT) RETURNS TEXT
AS $$ SELECT repeat('$', $1) || $2 $$
LANGUAGE SQL;

CREATE FUNCTION "GetReportingPeriodStartDate" (period INTEGER) RETURNS DATE
AS $$ SELECT DATE '1998-01-01' $$
LANGUAGE SQL;

CREATE FUNCTION "GetCustomerWithMostOrdersAfterDate" (searchDate TIMESTAMP) RETURNS INTEGER
AS $$
    SELECT "CustomerId"
    FROM "Orders"
    WHERE "OrderDate" > $1
    GROUP BY "CustomerId"
    ORDER BY COUNT("Id") DESC
    LIMIT 1
$$ LANGUAGE SQL;

CREATE FUNCTION "IsTopCustomer" ("customerId" INTEGER) RETURNS BOOL
AS $$ SELECT $1 = 1 $$
LANGUAGE SQL;

CREATE SCHEMA IF NOT EXISTS dbo;

CREATE FUNCTION dbo."IdentityString" ("customerName" TEXT) RETURNS TEXT
AS $$ SELECT $1 $$
LANGUAGE SQL;

CREATE FUNCTION "GetCustomerOrderCountByYear"("customerId" INT)
RETURNS TABLE ("CustomerId" INT, "Count" INT, "Year" INT)
AS $$
    SELECT "CustomerId", COUNT("Id")::INT, EXTRACT(year FROM "OrderDate")::INT
    FROM "Orders"
    WHERE "CustomerId" = $1
    GROUP BY "CustomerId", EXTRACT(year FROM "OrderDate")
    ORDER BY EXTRACT(year FROM "OrderDate")
$$ LANGUAGE SQL;

CREATE FUNCTION "StringLength"("s" TEXT) RETURNS INT
AS $$ SELECT LENGTH($1) $$
LANGUAGE SQL;

CREATE FUNCTION "GetCustomerOrderCountByYearOnlyFrom2000"("customerId" INT, "onlyFrom2000" BOOL)
RETURNS TABLE ("CustomerId" INT, "Count" INT, "Year" INT)
AS $$
    SELECT $1, COUNT("Id")::INT, EXTRACT(year FROM "OrderDate")::INT
    FROM "Orders"
    WHERE "CustomerId" = 1 AND (NOT $2 OR $2 IS NULL OR ($2 AND EXTRACT(year FROM "OrderDate") = 2000))
    GROUP BY "CustomerId", EXTRACT(year FROM "OrderDate")
    ORDER BY EXTRACT(year FROM "OrderDate")
$$ LANGUAGE SQL;

CREATE FUNCTION "GetTopTwoSellingProducts"()
RETURNS TABLE ("ProductId" INT, "AmountSold" INT)
AS $$
    SELECT "ProductId", SUM("Quantity")::INT AS "totalSold"
    FROM "LineItem"
    GROUP BY "ProductId"
    ORDER BY "totalSold" DESC
    LIMIT 2
$$ LANGUAGE SQL;

CREATE FUNCTION "GetOrdersWithMultipleProducts"("customerId" INT)
RETURNS TABLE ("OrderId" INT, "CustomerId" INT, "OrderDate" TIMESTAMP)
AS $$
    SELECT o."Id", $1, "OrderDate"
    FROM "Orders" AS o
    JOIN "LineItem" li ON o."Id" = li."OrderId"
    WHERE o."CustomerId" = $1
    GROUP BY o."Id", "OrderDate"
    HAVING COUNT("ProductId") > 1
$$ LANGUAGE SQL;

CREATE FUNCTION "AddValues" (a INT, b INT) RETURNS INT
AS $$ SELECT $1 + $2 $$ LANGUAGE SQL;

CREATE FUNCTION "IsDate"(s TEXT) RETURNS BOOLEAN
AS $$
BEGIN
    PERFORM s::DATE;
    RETURN TRUE;
EXCEPTION WHEN OTHERS THEN
    RETURN FALSE;
END;
$$ LANGUAGE PLPGSQL;
""");

            await context.SaveChangesAsync();
        }
    }
}
