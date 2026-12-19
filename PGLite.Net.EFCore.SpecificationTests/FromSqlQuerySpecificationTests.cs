using System.Data.Common;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Npgsql;

namespace PGLiteNet.SpecificationTests;

[DeferredSpecification("FromSql specification tests contain SQL Server schema/type assumptions (UnitsOnOrder, Unspecified DateTime, invalid-cast behavior) and hit a connection-slot timeout on PGLite's single-user bridge.")]
public sealed class FromSqlQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : FromSqlQueryTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
    protected override DbParameter CreateDbParameter(string name, object value) =>
        new NpgsqlParameter { ParameterName = name, Value = value };
}
