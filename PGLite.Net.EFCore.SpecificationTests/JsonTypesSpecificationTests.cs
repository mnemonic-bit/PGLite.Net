using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class JsonTypesSpecificationTests(NonSharedFixture fixture) : JsonTypesRelationalTestBase(fixture)
{
    private const string Timestamp = "timestamp without time zone";
    private const string NestedCollections = "Npgsql does not map PostgreSQL arrays of arrays; the upstream assertion expects the generic EF relational mapping error.";
    private const string SpatialMapping = "The specification fixture has no PostGIS geometry mapping; bundled PGLite does not ship PostGIS.";

    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    public override Task Can_read_write_DateOnly_JSON_values(string value, string json) =>
        base.Can_read_write_DateOnly_JSON_values(value, ExpectDateInfinity(json));

    public override Task Can_read_write_nullable_DateOnly_JSON_values(string? value, string json) =>
        base.Can_read_write_nullable_DateOnly_JSON_values(value, ExpectDateInfinity(json));

    public override Task Can_read_write_collection_of_DateOnly_JSON_values() =>
        Can_read_and_write_JSON_value<DateOnlyCollectionType, List<DateOnly>>(
            nameof(DateOnlyCollectionType.DateOnly), [DateOnly.MinValue, new(2023, 5, 29), DateOnly.MaxValue],
            """{"Prop":["-infinity","2023-05-29","infinity"]}""", mappedCollection: true);

    public override Task Can_read_write_collection_of_nullable_DateOnly_JSON_values() =>
        Can_read_and_write_JSON_value<NullableDateOnlyCollectionType, List<DateOnly?>>(
            nameof(NullableDateOnlyCollectionType.DateOnly), [DateOnly.MinValue, new(2023, 5, 29), DateOnly.MaxValue, null],
            """{"Prop":["-infinity","2023-05-29","infinity",null]}""", mappedCollection: true);

    public override Task Can_read_write_DateTime_JSON_values(string value, string json) =>
        Can_read_and_write_JSON_value<DateTimeType, DateTime>(
            model => model.Entity<DateTimeType>().HasNoKey().Property(x => x.DateTime).HasColumnType(Timestamp),
            configureConventions: null, nameof(DateTimeType.DateTime),
            ParseTimestamp(value), ExpectTimestamp(json));

    public override Task Can_read_write_nullable_DateTime_JSON_values(string? value, string json) =>
        Can_read_and_write_JSON_value<NullableDateTimeType, DateTime?>(
            model => model.Entity<NullableDateTimeType>().HasNoKey().Property(x => x.DateTime).HasColumnType(Timestamp),
            configureConventions: null, nameof(NullableDateTimeType.DateTime),
            value is null ? null : ParseTimestamp(value), ExpectTimestamp(json));

    public override Task Can_read_write_collection_of_DateTime_JSON_values(string expected) =>
        Can_read_and_write_JSON_value<DateTimeCollectionType, List<DateTime>>(
            model => model.Entity<DateTimeCollectionType>().HasNoKey().PrimitiveCollection(x => x.DateTime)
                .ElementType().HasStoreType(Timestamp),
            configureConventions: null, nameof(DateTimeCollectionType.DateTime),
            [DateTime.MinValue, new(2023, 5, 29, 10, 52, 47), DateTime.MaxValue], ExpectTimestamp(expected),
            mappedCollection: true);

    public override Task Can_read_write_collection_of_nullable_DateTime_JSON_values(string expected) =>
        Can_read_and_write_JSON_value<NullableDateTimeCollectionType, List<DateTime?>>(
            model => model.Entity<NullableDateTimeCollectionType>().HasNoKey().PrimitiveCollection(x => x.DateTime)
                .ElementType().HasStoreType(Timestamp),
            configureConventions: null, nameof(NullableDateTimeCollectionType.DateTime),
            [DateTime.MinValue, null, new(2023, 5, 29, 10, 52, 47), DateTime.MaxValue], ExpectTimestamp(expected),
            mappedCollection: true);

    public override Task Can_read_write_DateTimeOffset_JSON_values(string value, string json) =>
        Can_read_and_write_JSON_value<DateTimeOffsetType, DateTimeOffset>(
            nameof(DateTimeOffsetType.DateTimeOffset), ParseTimestampOffset(value), ExpectTimestampOffset(json));

    public override Task Can_read_write_nullable_DateTimeOffset_JSON_values(string? value, string json) =>
        Can_read_and_write_JSON_value<NullableDateTimeOffsetType, DateTimeOffset?>(
            nameof(NullableDateTimeOffsetType.DateTimeOffset), value is null ? null : ParseTimestampOffset(value),
            ExpectTimestampOffset(json));

    public override Task Can_read_write_collection_of_DateTimeOffset_JSON_values(string expected) =>
        base.Can_read_write_collection_of_DateTimeOffset_JSON_values(ExpectTimestampOffset(expected));

    public override Task Can_read_write_collection_of_nullable_DateTimeOffset_JSON_values(string expected) =>
        base.Can_read_write_collection_of_nullable_DateTimeOffset_JSON_values(ExpectTimestampOffset(expected));

    public override Task Can_read_write_TimeSpan_JSON_values(string value, string json)
    {
        var interval = ParseInterval(value);
        return Can_read_and_write_JSON_value<TimeSpanType, TimeSpan>(
            nameof(TimeSpanType.TimeSpan), interval, $$"""{"Prop":"{{FormatInterval(interval)}}"}""");
    }

    public override Task Can_read_write_nullable_TimeSpan_JSON_values(string? value, string json)
    {
        var interval = value is null ? (TimeSpan?)null : ParseInterval(value);
        return Can_read_and_write_JSON_value<NullableTimeSpanType, TimeSpan?>(
            nameof(NullableTimeSpanType.TimeSpan), interval,
            interval is null ? json : $$"""{"Prop":"{{FormatInterval(interval.Value)}}"}""");
    }

    public override Task Can_read_write_collection_of_TimeSpan_JSON_values() =>
        Can_read_and_write_JSON_value<TimeSpanCollectionType, List<TimeSpan>>(
            nameof(TimeSpanCollectionType.TimeSpan),
            [new(TruncateToMicrosecond(TimeSpan.MinValue.Ticks)), new(1, 2, 3, 4, 5), new(TruncateToMicrosecond(TimeSpan.MaxValue.Ticks))],
            """{"Prop":["-10675199 02:48:05.47758","1 02:03:04.005","10675199 02:48:05.47758"]}""", mappedCollection: true);

    public override Task Can_read_write_collection_of_nullable_TimeSpan_JSON_values() =>
        Can_read_and_write_JSON_value<NullableTimeSpanCollectionType, List<TimeSpan?>>(
            nameof(NullableTimeSpanCollectionType.TimeSpan),
            [new(TruncateToMicrosecond(TimeSpan.MinValue.Ticks)), new(1, 2, 3, 4, 5), new(TruncateToMicrosecond(TimeSpan.MaxValue.Ticks)), null],
            """{"Prop":["-10675199 02:48:05.47758","1 02:03:04.005","10675199 02:48:05.47758",null]}""", mappedCollection: true);

    private static string ExpectDateInfinity(string json) => json
        .Replace("\"0001-01-01\"", "\"-infinity\"", StringComparison.Ordinal)
        .Replace("\"9999-12-31\"", "\"infinity\"", StringComparison.Ordinal);

    private static string ExpectTimestamp(string json) => json
        .Replace("\"0001-01-01T00:00:00\"", "\"-infinity\"", StringComparison.Ordinal)
        .Replace("\"9999-12-31T23:59:59.9999999\"", "\"infinity\"", StringComparison.Ordinal)
        .Replace(".2064353", ".206435", StringComparison.Ordinal);

    private static string ExpectTimestampOffset(string json) => json
        .Replace("\"0001-01-01T00:00:00+00:00\"", "\"-infinity\"", StringComparison.Ordinal)
        .Replace("\"9999-12-31T23:59:59.9999999+00:00\"", "\"infinity\"", StringComparison.Ordinal)
        .Replace(".9999999", ".999999", StringComparison.Ordinal)
        .Replace(".5672854", ".567285", StringComparison.Ordinal)
        .Replace("+", @"\u002B", StringComparison.Ordinal);

    private static DateTime ParseTimestamp(string value)
    {
        var timestamp = DateTime.Parse(value, CultureInfo.InvariantCulture);
        return timestamp == DateTime.MaxValue ? timestamp : new(TruncateToMicrosecond(timestamp.Ticks));
    }

    private static DateTimeOffset ParseTimestampOffset(string value)
    {
        var timestamp = DateTimeOffset.Parse(value, CultureInfo.InvariantCulture);
        return new(TruncateToMicrosecond(timestamp.Ticks), timestamp.Offset);
    }

    private static TimeSpan ParseInterval(string value) =>
        new(TruncateToMicrosecond(TimeSpan.Parse(value, CultureInfo.InvariantCulture).Ticks));

    private static string FormatInterval(TimeSpan interval)
    {
        var absolute = interval.Duration();
        var sign = interval < TimeSpan.Zero ? "-" : "";
        var days = absolute.Days == 0 ? "" : FormattableString.Invariant($"{absolute.Days} ");
        var seconds = absolute.ToString(@"hh\:mm\:ss\.FFFFFF", CultureInfo.InvariantCulture).TrimEnd('.');
        return sign + days + seconds;
    }

    private static long TruncateToMicrosecond(long ticks) => ticks - ticks % TimeSpan.TicksPerMicrosecond;

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_point() =>
        base.Can_read_write_point();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_nullable_point() =>
        base.Can_read_write_nullable_point();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_point_with_Z() =>
        base.Can_read_write_point_with_Z();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_point_with_M() =>
        base.Can_read_write_point_with_M();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_point_with_Z_and_M() =>
        base.Can_read_write_point_with_Z_and_M();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_line_string() =>
        base.Can_read_write_line_string();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_nullable_line_string() =>
        base.Can_read_write_nullable_line_string();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_multi_line_string() =>
        base.Can_read_write_multi_line_string();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_nullable_multi_line_string() =>
        base.Can_read_write_nullable_multi_line_string();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_polygon() =>
        base.Can_read_write_polygon();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_nullable_polygon() =>
        base.Can_read_write_nullable_polygon();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_polygon_typed_as_geometry() =>
        base.Can_read_write_polygon_typed_as_geometry();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_polygon_typed_as_nullable_geometry() =>
        base.Can_read_write_polygon_typed_as_nullable_geometry();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_point_as_GeoJson() =>
        base.Can_read_write_point_as_GeoJson();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_nullable_point_as_GeoJson() =>
        base.Can_read_write_nullable_point_as_GeoJson();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_point_with_Z_as_GeoJson() =>
        base.Can_read_write_point_with_Z_as_GeoJson();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_point_with_M_as_GeoJson() =>
        base.Can_read_write_point_with_M_as_GeoJson();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_point_with_Z_and_M_as_GeoJson() =>
        base.Can_read_write_point_with_Z_and_M_as_GeoJson();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_line_string_as_GeoJson() =>
        base.Can_read_write_line_string_as_GeoJson();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_nullable_line_string_as_GeoJson() =>
        base.Can_read_write_nullable_line_string_as_GeoJson();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_multi_line_string_as_GeoJson() =>
        base.Can_read_write_multi_line_string_as_GeoJson();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_nullable_multi_line_string_as_GeoJson() =>
        base.Can_read_write_nullable_multi_line_string_as_GeoJson();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_polygon_as_GeoJson() =>
        base.Can_read_write_polygon_as_GeoJson();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_nullable_polygon_as_GeoJson() =>
        base.Can_read_write_nullable_polygon_as_GeoJson();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_polygon_typed_as_geometry_as_GeoJson() =>
        base.Can_read_write_polygon_typed_as_geometry_as_GeoJson();

    [DeferredSpecification(SpatialMapping)]
    public override Task Can_read_write_polygon_typed_as_nullable_geometry_as_GeoJson() =>
        base.Can_read_write_polygon_typed_as_nullable_geometry_as_GeoJson();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_list_of_array_of_int_JSON_values() =>
        base.Can_read_write_list_of_array_of_int_JSON_values();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_list_of_array_of_nullable_int_JSON_values() =>
        base.Can_read_write_list_of_array_of_nullable_int_JSON_values();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_list_of_array_of_string_JSON_values() =>
        base.Can_read_write_list_of_array_of_string_JSON_values();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_list_of_array_of_IPAddress_JSON_values() =>
        base.Can_read_write_list_of_array_of_IPAddress_JSON_values();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_list_of_array_of_ulong_JSON_values() =>
        base.Can_read_write_list_of_array_of_ulong_JSON_values();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_list_of_array_of_nullable_ulong_JSON_values() =>
        base.Can_read_write_list_of_array_of_nullable_ulong_JSON_values();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_list_of_array_of_binary_JSON_values(string expected) =>
        base.Can_read_write_list_of_array_of_binary_JSON_values(expected);

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_list_of_array_of_GUID_JSON_values(string expected) =>
        base.Can_read_write_list_of_array_of_GUID_JSON_values(expected);

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_list_of_array_of_nullable_GUID_JSON_values(string expected) =>
        base.Can_read_write_list_of_array_of_nullable_GUID_JSON_values(expected);

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_array_of_list_of_int_JSON_values() =>
        base.Can_read_write_array_of_list_of_int_JSON_values();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_array_of_list_of_string_JSON_values() =>
        base.Can_read_write_array_of_list_of_string_JSON_values();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_array_of_list_of_IPAddress_JSON_values() =>
        base.Can_read_write_array_of_list_of_IPAddress_JSON_values();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_array_of_list_of_ulong_JSON_values() =>
        base.Can_read_write_array_of_list_of_ulong_JSON_values();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_array_of_list_of_binary_JSON_values(string expected) =>
        base.Can_read_write_array_of_list_of_binary_JSON_values(expected);

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_array_of_list_of_GUID_JSON_values(string expected) =>
        base.Can_read_write_array_of_list_of_GUID_JSON_values(expected);

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_list_of_list_of_list_of_int_JSON_values() =>
        base.Can_read_write_list_of_list_of_list_of_int_JSON_values();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_array_of_array_of_array_of_int_JSON_values() =>
        base.Can_read_write_array_of_array_of_array_of_int_JSON_values();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_list_of_array_of_list_of_string_JSON_values() =>
        base.Can_read_write_list_of_array_of_list_of_string_JSON_values();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_array_of_list_of_array_of_string_JSON_values() =>
        base.Can_read_write_array_of_list_of_array_of_string_JSON_values();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_array_of_list_of_array_of_IPAddress_JSON_values() =>
        base.Can_read_write_array_of_list_of_array_of_IPAddress_JSON_values();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_list_of_array_of_list_of_IPAddress_JSON_values() =>
        base.Can_read_write_list_of_array_of_list_of_IPAddress_JSON_values();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_list_of_array_of_list_of_ulong_JSON_values() =>
        base.Can_read_write_list_of_array_of_list_of_ulong_JSON_values();

    [DeferredSpecification(NestedCollections)]
    public override Task Can_read_write_list_of_array_of_list_of_array_of_binary_JSON_values(string expected) =>
        base.Can_read_write_list_of_array_of_list_of_array_of_binary_JSON_values(expected);
}
