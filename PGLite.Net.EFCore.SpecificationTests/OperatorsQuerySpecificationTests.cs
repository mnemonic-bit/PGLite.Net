using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestModels.Operators;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class OperatorsQuerySpecificationTests() : OperatorsQueryTestBase(null!)
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    protected override Task Seed(OperatorsContext context)
    {
        context.AddRange(ExpectedData.OperatorEntitiesString);
        context.AddRange(ExpectedData.OperatorEntitiesInt);
        context.AddRange(ExpectedData.OperatorEntitiesNullableInt);
        context.AddRange(ExpectedData.OperatorEntitiesLong);
        context.AddRange(ExpectedData.OperatorEntitiesBool);
        context.AddRange(ExpectedData.OperatorEntitiesNullableBool);
        context.AddRange(ExpectedData.OperatorEntitiesDateTimeOffset.Select(e =>
            new OperatorEntityDateTimeOffset { Id = e.Id, Value = e.Value.ToUniversalTime() }));
        context.AddRange(ExpectedData.OperatorEntitiesNullableDateTimeOffset.Select(e =>
            new OperatorEntityNullableDateTimeOffset { Id = e.Id, Value = e.Value?.ToUniversalTime() }));
        return context.SaveChangesAsync();
    }
}
