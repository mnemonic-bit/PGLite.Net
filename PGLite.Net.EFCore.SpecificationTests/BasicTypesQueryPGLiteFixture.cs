using Microsoft.EntityFrameworkCore.Query.Translations;
using Microsoft.EntityFrameworkCore.TestModels.BasicTypesModel;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class BasicTypesQueryPGLiteFixture : BasicTypesQueryFixtureBase, ITestSqlLoggerFactory
{
    private BasicTypesData? _expectedData;

    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
    public TestSqlLoggerFactory TestSqlLoggerFactory => (TestSqlLoggerFactory)ListLoggerFactory;

    protected override Task SeedAsync(BasicTypesContext context)
    {
        var data = (BasicTypesData)GetExpectedData();
        context.AddRange(data.BasicTypesEntities);
        context.AddRange(data.NullableBasicTypesEntities);
        return context.SaveChangesAsync();
    }

    public override ISetSource GetExpectedData() => _expectedData ??= NormalizeForPostgreSql((BasicTypesData)base.GetExpectedData());

    private static BasicTypesData NormalizeForPostgreSql(BasicTypesData data)
    {
        foreach (var entity in data.BasicTypesEntities)
        {
            entity.DateTime = NormalizeDateTime(entity.DateTime == default ? entity.DateTime.AddSeconds(1) : entity.DateTime);
            entity.DateTimeOffset = NormalizeDateTimeOffset(entity.DateTimeOffset == default
                ? entity.DateTimeOffset.AddSeconds(1)
                : entity.DateTimeOffset);
            entity.DateOnly = entity.DateOnly == default ? entity.DateOnly.AddDays(1) : entity.DateOnly;
            entity.TimeOnly = new TimeOnly(ToMicrosecondPrecision(entity.TimeOnly.Ticks));
            entity.TimeSpan = new TimeSpan(ToMicrosecondPrecision(entity.TimeSpan.Ticks));
        }

        foreach (var entity in data.NullableBasicTypesEntities)
        {
            if (entity.DateTime is { } dateTime)
                entity.DateTime = NormalizeDateTime(dateTime);
            if (entity.DateTimeOffset is { } dateTimeOffset)
                entity.DateTimeOffset = NormalizeDateTimeOffset(dateTimeOffset);
            if (entity.TimeOnly is { } time)
                entity.TimeOnly = new TimeOnly(ToMicrosecondPrecision(time.Ticks));
            if (entity.TimeSpan is { } interval)
                entity.TimeSpan = new TimeSpan(ToMicrosecondPrecision(interval.Ticks));
        }

        return data;
    }

    private static DateTime NormalizeDateTime(DateTime value) =>
        new(ToMicrosecondPrecision(value.Ticks), DateTimeKind.Utc);

    private static DateTimeOffset NormalizeDateTimeOffset(DateTimeOffset value) =>
        new(ToMicrosecondPrecision(value.Ticks), TimeSpan.Zero);

    private static long ToMicrosecondPrecision(long ticks) => ticks - ticks % TimeSpan.TicksPerMicrosecond;
}
