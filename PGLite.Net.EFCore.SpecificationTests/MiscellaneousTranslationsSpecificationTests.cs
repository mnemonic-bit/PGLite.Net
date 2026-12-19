using Microsoft.EntityFrameworkCore.Query.Translations;
using Microsoft.EntityFrameworkCore.TestModels.BasicTypesModel;
using Npgsql;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class MiscellaneousTranslationsSpecificationTests(BasicTypesQueryPGLiteFixture fixture)
    : MiscellaneousTranslationsRelationalTestBase<BasicTypesQueryPGLiteFixture>(fixture)
{
    public override Task Convert_ToBoolean() => AssertUnsupportedCastAsync(() => base.Convert_ToBoolean());
    public override Task Convert_ToByte() => AssertUnsupportedCastAsync(() => base.Convert_ToByte());
    public override Task Convert_ToDecimal() => AssertUnsupportedCastAsync(() => base.Convert_ToDecimal());
    public override Task Convert_ToDouble() => AssertUnsupportedCastAsync(() => base.Convert_ToDouble());
    public override Task Convert_ToInt16() => AssertUnsupportedCastAsync(() => base.Convert_ToInt16());
    public override Task Convert_ToInt64() => AssertUnsupportedCastAsync(() => base.Convert_ToInt64());

    public override Task Convert_ToString() => AssertTranslationFailed(() => base.Convert_ToString());

    public override async Task DateTime_Compare_to_simple_zero(bool compareTo)
    {
        var dateTime = new DateTime(1998, 5, 4, 15, 30, 10, DateTimeKind.Utc);

        if (compareTo)
        {
            await AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(c => c.DateTime.CompareTo(dateTime) == 0));
            await AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(c => 0 != c.DateTime.CompareTo(dateTime)));
            await AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(c => c.DateTime.CompareTo(dateTime) > 0));
            await AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(c => 0 >= c.DateTime.CompareTo(dateTime)));
            await AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(c => 0 < c.DateTime.CompareTo(dateTime)));
            await AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(c => c.DateTime.CompareTo(dateTime) <= 0));
        }
        else
        {
            await AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(c => DateTime.Compare(c.DateTime, dateTime) == 0));
            await AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(c => 0 != DateTime.Compare(c.DateTime, dateTime)));
            await AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(c => DateTime.Compare(c.DateTime, dateTime) > 0));
            await AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(c => 0 >= DateTime.Compare(c.DateTime, dateTime)));
            await AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(c => 0 < DateTime.Compare(c.DateTime, dateTime)));
            await AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(c => DateTime.Compare(c.DateTime, dateTime) <= 0));
        }
    }

    private static async Task AssertUnsupportedCastAsync(Func<Task> query) =>
        Assert.Equal(PostgresErrorCodes.CannotCoerce, (await Assert.ThrowsAsync<PostgresException>(query)).SqlState);
}
