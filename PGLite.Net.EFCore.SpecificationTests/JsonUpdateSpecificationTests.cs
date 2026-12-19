using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.EntityFrameworkCore.Update;
using Npgsql;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class JsonUpdateSpecificationTests(JsonUpdateSpecificationTests.PGLiteFixture fixture)
    : JsonUpdateTestBase<JsonUpdateSpecificationTests.PGLiteFixture>(fixture)
{
    private const string UnsupportedCollection = "Npgsql does not map this CLR collection type as a regular PostgreSQL array; the fixture excludes the property.";
    private const string NestedCollections = "The Npgsql provider fixture excludes these nested collection properties because PostgreSQL cannot map arrays of arrays.";

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_relational_collection_of_bool() => base.Edit_single_property_relational_collection_of_bool();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_relational_collection_of_byte() => base.Edit_single_property_relational_collection_of_byte();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_relational_collection_of_char() => base.Edit_single_property_relational_collection_of_char();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_relational_collection_of_datetimeoffset() => base.Edit_single_property_relational_collection_of_datetimeoffset();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_relational_collection_of_double() => base.Edit_single_property_relational_collection_of_double();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_relational_collection_of_enum() => base.Edit_single_property_relational_collection_of_enum();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_relational_collection_of_guid() => base.Edit_single_property_relational_collection_of_guid();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_relational_collection_of_int16() => base.Edit_single_property_relational_collection_of_int16();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_relational_collection_of_nullable_enum() => base.Edit_single_property_relational_collection_of_nullable_enum();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_relational_collection_of_nullable_enum_set_to_null() =>
        base.Edit_single_property_relational_collection_of_nullable_enum_set_to_null();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_relational_collection_of_nullable_enum_with_converter_that_handles_nulls() => base.Edit_single_property_relational_collection_of_nullable_enum_with_converter_that_handles_nulls();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_relational_collection_of_nullable_enum_with_int_converter() => base.Edit_single_property_relational_collection_of_nullable_enum_with_int_converter();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_relational_collection_of_nullable_enum_with_int_converter_set_to_null() => base.Edit_single_property_relational_collection_of_nullable_enum_with_int_converter_set_to_null();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_relational_collection_of_nullable_int32() => base.Edit_single_property_relational_collection_of_nullable_int32();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_relational_collection_of_nullable_int32_set_to_null() => base.Edit_single_property_relational_collection_of_nullable_int32_set_to_null();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_relational_collection_of_uint16() => base.Edit_single_property_relational_collection_of_uint16();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_relational_collection_of_uint64() => base.Edit_single_property_relational_collection_of_uint64();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_collection_of_nullable_enum_with_converter_that_handles_nulls() => base.Edit_single_property_collection_of_nullable_enum_with_converter_that_handles_nulls();

    [DeferredSpecification(UnsupportedCollection)]
    public override Task Edit_single_property_collection_of_nullable_enum_set_to_null() => base.Edit_single_property_collection_of_nullable_enum_set_to_null();

    [DeferredSpecification(NestedCollections)]
    public override Task Edit_single_property_collection_of_collection_of_bool() => base.Edit_single_property_collection_of_collection_of_bool();

    [DeferredSpecification(NestedCollections)]
    public override Task Edit_single_property_collection_of_collection_of_char() => base.Edit_single_property_collection_of_collection_of_char();

    [DeferredSpecification(NestedCollections)]
    public override Task Edit_single_property_collection_of_collection_of_double() => base.Edit_single_property_collection_of_collection_of_double();

    [DeferredSpecification(NestedCollections)]
    public override Task Edit_single_property_collection_of_collection_of_int16() => base.Edit_single_property_collection_of_collection_of_int16();

    [DeferredSpecification(NestedCollections)]
    public override Task Edit_single_property_collection_of_collection_of_int32() => base.Edit_single_property_collection_of_collection_of_int32();

    [DeferredSpecification(NestedCollections)]
    public override Task Edit_single_property_collection_of_collection_of_nullable_enum_set_to_null() => base.Edit_single_property_collection_of_collection_of_nullable_enum_set_to_null();

    [DeferredSpecification(NestedCollections)]
    public override Task Edit_single_property_collection_of_collection_of_nullable_enum_with_int_converter() => base.Edit_single_property_collection_of_collection_of_nullable_enum_with_int_converter();

    [DeferredSpecification(NestedCollections)]
    public override Task Edit_single_property_collection_of_collection_of_nullable_int32() => base.Edit_single_property_collection_of_collection_of_nullable_int32();

    [DeferredSpecification(NestedCollections)]
    public override Task Edit_single_property_collection_of_collection_of_nullable_int32_set_to_null() => base.Edit_single_property_collection_of_collection_of_nullable_int32_set_to_null();

    [DeferredSpecification(NestedCollections)]
    public override Task Edit_single_property_collection_of_collection_of_single() => base.Edit_single_property_collection_of_collection_of_single();

    [DeferredSpecification("The upstream verification hardcodes an unquoted mixed-case table and column name; PostgreSQL folds both identifiers to lowercase.")]
    public override Task Add_and_update_top_level_optional_owned_collection_to_JSON(bool? value) =>
        base.Add_and_update_top_level_optional_owned_collection_to_JSON(value);

    public override Task Edit_single_property_collection_of_char() =>
        AssertRejectsNullCharacter(() => base.Edit_single_property_collection_of_char());

    public override Task Add_and_update_nested_optional_primitive_collection(bool? value) =>
        AssertRejectsNullCharacter(() => base.Add_and_update_nested_optional_primitive_collection(value));

    private static async Task AssertRejectsNullCharacter(Func<Task> test)
    {
        var exception = await Assert.ThrowsAsync<DbUpdateException>(test);
        Assert.Equal(PostgresErrorCodes.UntranslatableCharacter, Assert.IsType<PostgresException>(exception.InnerException).SqlState);
    }

    protected override void ClearLog() => Fixture.TestSqlLoggerFactory.Clear();

    public sealed class PGLiteFixture : JsonUpdateFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
            JsonQuerySpecificationTests.PGLiteFixture.ConfigureTimestampConventions(configurationBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);
            JsonQuerySpecificationTests.PGLiteFixture.ConfigureCollectionMappings(modelBuilder);
        }
    }
}
