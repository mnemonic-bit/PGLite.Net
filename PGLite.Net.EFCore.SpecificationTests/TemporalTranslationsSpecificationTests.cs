using Microsoft.EntityFrameworkCore.Query.Translations.Temporal;
using Microsoft.EntityFrameworkCore.TestModels.BasicTypesModel;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class DateOnlyTranslationsSpecificationTests(BasicTypesQueryPGLiteFixture fixture)
    : DateOnlyTranslationsTestBase<BasicTypesQueryPGLiteFixture>(fixture)
{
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
