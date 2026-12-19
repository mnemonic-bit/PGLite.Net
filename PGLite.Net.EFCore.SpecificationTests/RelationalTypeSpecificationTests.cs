using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.EntityFrameworkCore.Types;

namespace PGLiteNet.SpecificationTests;

public static class RelationalTypeSpecificationTests
{
    public sealed class Int16Tests(Int16Tests.PGLiteFixture fixture)
        : RelationalTypeTestBase<short, Int16Tests.PGLiteFixture>(fixture)
    {
        public sealed class PGLiteFixture() : TypeFixture<short>(short.MinValue, short.MaxValue);
    }

    public sealed class Int32Tests(Int32Tests.PGLiteFixture fixture)
        : RelationalTypeTestBase<int, Int32Tests.PGLiteFixture>(fixture)
    {
        public sealed class PGLiteFixture() : TypeFixture<int>(int.MinValue, int.MaxValue);
    }

    public sealed class Int64Tests(Int64Tests.PGLiteFixture fixture)
        : RelationalTypeTestBase<long, Int64Tests.PGLiteFixture>(fixture)
    {
        public sealed class PGLiteFixture() : TypeFixture<long>(long.MinValue, long.MaxValue);
    }

    public sealed class DecimalTests(DecimalTests.PGLiteFixture fixture)
        : RelationalTypeTestBase<decimal, DecimalTests.PGLiteFixture>(fixture)
    {
        public sealed class PGLiteFixture() : TypeFixture<decimal>(30.5m, 30m);
    }

    public sealed class DoubleTests(DoubleTests.PGLiteFixture fixture)
        : RelationalTypeTestBase<double, DoubleTests.PGLiteFixture>(fixture)
    {
        public sealed class PGLiteFixture() : TypeFixture<double>(30.5d, 30d);
    }

    public sealed class SingleTests(SingleTests.PGLiteFixture fixture)
        : RelationalTypeTestBase<float, SingleTests.PGLiteFixture>(fixture)
    {
        public sealed class PGLiteFixture() : TypeFixture<float>(30.5f, 30f);
    }

    public sealed class BooleanTests(BooleanTests.PGLiteFixture fixture)
        : RelationalTypeTestBase<bool, BooleanTests.PGLiteFixture>(fixture)
    {
        public sealed class PGLiteFixture() : TypeFixture<bool>(true, false);
    }

    public sealed class StringTests(StringTests.PGLiteFixture fixture)
        : RelationalTypeTestBase<string, StringTests.PGLiteFixture>(fixture)
    {
        public sealed class PGLiteFixture() : TypeFixture<string>("foo", "bar");
    }

    public sealed class GuidTests(GuidTests.PGLiteFixture fixture)
        : RelationalTypeTestBase<Guid, GuidTests.PGLiteFixture>(fixture)
    {
        public sealed class PGLiteFixture() : TypeFixture<Guid>(new("8f7331d6-cde9-44fb-8611-81fff686f280"), new("ae192c36-9004-49b2-b785-8be10d169627"));
    }

    public sealed class ByteArrayTests(ByteArrayTests.PGLiteFixture fixture)
        : RelationalTypeTestBase<byte[], ByteArrayTests.PGLiteFixture>(fixture)
    {
        public sealed class PGLiteFixture() : TypeFixture<byte[]>([1, 2, 3], [4, 5, 6, 7])
        {
            public override Func<byte[], byte[], bool> Comparer { get; } = (a, b) => a.SequenceEqual(b);
        }
    }

    public sealed class DateOnlyTests(DateOnlyTests.PGLiteFixture fixture)
        : RelationalTypeTestBase<DateOnly, DateOnlyTests.PGLiteFixture>(fixture)
    {
        public sealed class PGLiteFixture() : TypeFixture<DateOnly>(new(2020, 1, 5), new(2022, 5, 3));
    }

    public sealed class TimeOnlyTests(TimeOnlyTests.PGLiteFixture fixture)
        : RelationalTypeTestBase<TimeOnly, TimeOnlyTests.PGLiteFixture>(fixture)
    {
        public sealed class PGLiteFixture() : TypeFixture<TimeOnly>(new(12, 30, 45), new(14, 0, 0));
    }

    public sealed class TimeSpanTests(TimeSpanTests.PGLiteFixture fixture)
        : RelationalTypeTestBase<TimeSpan, TimeSpanTests.PGLiteFixture>(fixture)
    {
        public sealed class PGLiteFixture() : TypeFixture<TimeSpan>(new(12, 30, 45), new(14, 0, 0));
    }

    public sealed class DateTimeUtcTests(DateTimeUtcTests.PGLiteFixture fixture)
        : RelationalTypeTestBase<DateTime, DateTimeUtcTests.PGLiteFixture>(fixture)
    {
        public sealed class PGLiteFixture() : TypeFixture<DateTime>(new(2020, 1, 5, 12, 30, 45, DateTimeKind.Utc), new(2022, 5, 3, 0, 0, 0, DateTimeKind.Utc));
    }

    public sealed class DateTimeUnspecifiedTests(DateTimeUnspecifiedTests.PGLiteFixture fixture)
        : RelationalTypeTestBase<DateTime, DateTimeUnspecifiedTests.PGLiteFixture>(fixture)
    {
        public sealed class PGLiteFixture() : TypeFixture<DateTime>(new(2020, 1, 5, 12, 30, 45, DateTimeKind.Unspecified), new(2022, 5, 3, 0, 0, 0, DateTimeKind.Unspecified))
        {
            public override string StoreType => "timestamp without time zone";
        }
    }

    public sealed class DateTimeOffsetTests(DateTimeOffsetTests.PGLiteFixture fixture)
        : RelationalTypeTestBase<DateTimeOffset, DateTimeOffsetTests.PGLiteFixture>(fixture)
    {
        public sealed class PGLiteFixture() : TypeFixture<DateTimeOffset>(new(2020, 1, 5, 12, 30, 45, TimeSpan.Zero), new(2020, 1, 5, 13, 30, 45, TimeSpan.Zero));
    }

    public abstract class TypeFixture<T>(T value, T otherValue) : RelationalTypeFixtureBase<T>
    {
        protected override string StoreName => GetType().DeclaringType!.Name;

        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;

        public override T Value { get; } = value;

        public override T OtherValue { get; } = otherValue;
    }
}
