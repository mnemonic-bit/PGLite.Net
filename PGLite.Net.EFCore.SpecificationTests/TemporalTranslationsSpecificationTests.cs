using Microsoft.EntityFrameworkCore.Query.Translations.Temporal;
using Microsoft.EntityFrameworkCore.TestModels.BasicTypesModel;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class DateOnlyTranslationsSpecificationTests(BasicTypesQueryPGLiteFixture fixture)
    : DateOnlyTranslationsTestBase<BasicTypesQueryPGLiteFixture>(fixture)
{
}

public sealed class DateTimeTranslationsSpecificationTests(BasicTypesQueryPGLiteFixture fixture)
    : DateTimeTranslationsTestBase<BasicTypesQueryPGLiteFixture>(fixture)
{
    public override Task UtcNow()
    {
        var date = new DateTime(2015, 4, 10, 0, 0, 0, DateTimeKind.Utc);
        return AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(b => DateTime.UtcNow != date));
    }

    public override Task Today() => Assert.ThrowsAsync<NotSupportedException>(() => base.Today());

    public override Task Date()
    {
        var date = new DateTime(1998, 5, 4, 0, 0, 0, DateTimeKind.Utc);
        return AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(b => b.DateTime.Date == date));
    }

    public override Task Millisecond() => AssertTranslationFailed(() => base.Millisecond());

    public override Task subtract_and_TotalDays()
    {
        var date = new DateTime(1997, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(b => (b.DateTime - date).TotalDays > 365));
    }

    public override Task Parse_with_constant() => Assert.ThrowsAsync<ArgumentException>(() => base.Parse_with_constant());

    public override Task Parse_with_parameter() => Assert.ThrowsAsync<ArgumentException>(() => base.Parse_with_parameter());

    public override Task New_with_constant() =>
        AssertQuery(ss => ss.Set<BasicTypesEntity>()
            .Where(b => b.DateTime == new DateTime(1998, 5, 4, 15, 30, 10, DateTimeKind.Utc)));

    public override Task New_with_parameters()
    {
        var year = 1998;
        var month = 5;
        var day = 4;
        var hour = 15;
        return AssertQuery(ss => ss.Set<BasicTypesEntity>()
            .Where(b => b.DateTime == new DateTime(year, month, day, hour, 30, 10, DateTimeKind.Utc)));
    }
}

public sealed class DateTimeOffsetTranslationsSpecificationTests(BasicTypesQueryPGLiteFixture fixture)
    : DateTimeOffsetTranslationsTestBase<BasicTypesQueryPGLiteFixture>(fixture)
{
    public override async Task Now() =>
        Assert.Equal("Cannot translate DateTimeOffset.Now - use UtcNow.",
            (await Assert.ThrowsAsync<InvalidOperationException>(() => base.Now())).Message);

    public override Task Date() =>
        AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(b => b.DateTimeOffset.Date > new DateTime(2, 1, 1)));

    public override Task Millisecond() => AssertTranslationFailed(() => base.Millisecond());
    public override Task Microsecond() => AssertTranslationFailed(() => base.Microsecond());
    public override Task Nanosecond() => AssertTranslationFailed(() => base.Nanosecond());
    public override Task ToUnixTimeMilliseconds() => AssertTranslationFailed(() => base.ToUnixTimeMilliseconds());
    public override Task ToUnixTimeSecond() => AssertTranslationFailed(() => base.ToUnixTimeSecond());
}

public sealed class TimeOnlyTranslationsSpecificationTests(BasicTypesQueryPGLiteFixture fixture)
    : TimeOnlyTranslationsTestBase<BasicTypesQueryPGLiteFixture>(fixture)
{
    public override Task Millisecond() => AssertTranslationFailed(() => base.Millisecond());
    public override Task Microsecond() => AssertTranslationFailed(() => base.Microsecond());
    public override Task Nanosecond() => AssertTranslationFailed(() => base.Nanosecond());

    public override Task Order_by_FromTimeSpan() =>
        AssertQuery(
            ss => ss.Set<BasicTypesEntity>().OrderBy(x => TimeOnly.FromTimeSpan(x.TimeSpan)).ThenBy(x => x.Id),
            assertOrder: true);
}

public sealed class TimeSpanTranslationsSpecificationTests(BasicTypesQueryPGLiteFixture fixture)
    : TimeSpanTranslationsTestBase<BasicTypesQueryPGLiteFixture>(fixture)
{
    public override Task Microseconds() => AssertTranslationFailed(() => base.Microseconds());
    public override Task Nanoseconds() => AssertTranslationFailed(() => base.Nanoseconds());
}
