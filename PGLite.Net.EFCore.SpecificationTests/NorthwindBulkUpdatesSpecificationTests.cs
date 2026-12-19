using Microsoft.EntityFrameworkCore.BulkUpdates;
using Microsoft.EntityFrameworkCore.TestModels.Northwind;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit;
using Xunit.Abstractions;

namespace PGLiteNet.SpecificationTests;

public sealed class NorthwindBulkUpdatesSpecificationTests(NorthwindBulkUpdatesPGLiteFixture fixture, ITestOutputHelper output)
    : NorthwindBulkUpdatesRelationalTestBase<NorthwindBulkUpdatesPGLiteFixture>(fixture, output)
{
    public override Task Update_with_RightJoin(bool async)
    {
        var orderDate = new DateTime(2020, 1, 1);
        return AssertUpdate(
            async,
            ss => ss.Set<Order>().Where(o => o.OrderID < 10300)
                .RightJoin(
                    ss.Set<Customer>().Where(c => c.CustomerID.StartsWith("F")),
                    o => o.CustomerID,
                    c => c.CustomerID,
                    (o, c) => new { Order = o, Customer = c }),
            e => e.Order!,
            setters => setters.SetProperty(e => e.Order!.OrderDate, orderDate),
            rowsAffectedCount: 2,
            (_, orders) => Assert.All(orders, order => Assert.Equal(orderDate, order.OrderDate)));
    }
}

public sealed class NorthwindBulkUpdatesPGLiteFixture : NorthwindBulkUpdatesRelationalFixture<NoopModelCustomizer>
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;
    protected override Type ContextType => typeof(NorthwindPGLiteContext);
}
