using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class CustomConvertersSpecificationTests(CustomConvertersSpecificationTests.PGLiteFixture fixture)
    : CustomConvertersTestBase<CustomConvertersSpecificationTests.PGLiteFixture>(fixture)
{
    [DeferredSpecification("PostgreSQL text keys are case-sensitive and the bundled WebAssembly build does not support ICU collations.")]
    public override Task Can_insert_and_read_back_with_case_insensitive_string_key() =>
        base.Can_insert_and_read_back_with_case_insensitive_string_key();

    [DeferredSpecification("The nullable shadow-property case writes a nonzero DateTimeOffset through Npgsql's UTC-only timestamptz mapping.")]
    public override Task Can_query_using_any_data_type_nullable_shadow() =>
        base.Can_query_using_any_data_type_nullable_shadow();

    public override void Value_conversion_on_enum_collection_contains() =>
        Assert.Contains(CoreStrings.QueryUnableToTranslateMethod(typeof(Enumerable).FullName!, nameof(Enumerable.Contains)),
            Assert.Throws<InvalidOperationException>(() => base.Value_conversion_on_enum_collection_contains()).Message);

    public sealed class PGLiteFixture : CustomConvertersFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
        public override bool StrictEquality => true;
        public override bool SupportsAnsi => false;
        public override bool SupportsUnicodeToAnsiConversion => true;
        public override bool SupportsLargeStringComparisons => true;
        public override bool SupportsBinaryKeys => true;
        public override bool SupportsDecimalComparisons => true;
        public override DateTime DefaultDateTime => new();
        public override bool PreservesDateTimeKind => false;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);
            PGLiteDataTypeMappings.ConfigureBackedType(modelBuilder.Entity<ObjectBackedDataTypes>());
            PGLiteDataTypeMappings.ConfigureBackedType(modelBuilder.Entity<NullableBackedDataTypes>());
            PGLiteDataTypeMappings.ConfigureBackedType(modelBuilder.Entity<NonNullableBackedDataTypes>());
        }
    }
}

public sealed class ConvertToProviderTypesSpecificationTests(ConvertToProviderTypesSpecificationTests.PGLiteFixture fixture)
    : ConvertToProviderTypesTestBase<ConvertToProviderTypesSpecificationTests.PGLiteFixture>(fixture)
{
    public sealed class PGLiteFixture : ConvertToProviderTypesFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
        public override bool StrictEquality => true;
        public override bool SupportsAnsi => false;
        public override bool SupportsUnicodeToAnsiConversion => false;
        public override bool SupportsLargeStringComparisons => true;
        public override bool SupportsBinaryKeys => true;
        public override bool SupportsDecimalComparisons => true;
        public override DateTime DefaultDateTime => new();
        public override bool PreservesDateTimeKind => false;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);
            PGLiteDataTypeMappings.ConfigureBackedType(modelBuilder.Entity<ObjectBackedDataTypes>());
            PGLiteDataTypeMappings.ConfigureBackedType(modelBuilder.Entity<NullableBackedDataTypes>());
            PGLiteDataTypeMappings.ConfigureBackedType(modelBuilder.Entity<NonNullableBackedDataTypes>());
        }
    }
}

public sealed class ValueConvertersEndToEndSpecificationTests(ValueConvertersEndToEndSpecificationTests.PGLiteFixture fixture)
    : ValueConvertersEndToEndTestBase<ValueConvertersEndToEndSpecificationTests.PGLiteFixture>(fixture)
{
    public sealed class PGLiteFixture : ValueConvertersEndToEndFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);
            modelBuilder.Entity<ConvertingEntity>(entity =>
            {
                entity.Property(e => e.StringToDateTime).HasColumnType("timestamp without time zone");
                entity.Property(e => e.StringToNullableDateTime).HasColumnType("timestamp without time zone");
                entity.Property(e => e.NullableStringToDateTime).HasColumnType("timestamp without time zone");
                entity.Property(e => e.NullableStringToNullableDateTime).HasColumnType("timestamp without time zone");

                // PostgreSQL timestamptz preserves the instant, not the original offset.
                entity.Ignore(e => e.StringToDateTimeOffset);
                entity.Ignore(e => e.StringToNullableDateTimeOffset);
                entity.Ignore(e => e.NullableStringToDateTimeOffset);
                entity.Ignore(e => e.NullableStringToNullableDateTimeOffset);
            });
        }
    }
}

internal static class PGLiteDataTypeMappings
{
    public static void ConfigureBackedType(EntityTypeBuilder entity)
    {
        entity.Property("DateTime").HasColumnType("timestamp without time zone");
        // The backed type tests expect exact round-tripping of nonzero offsets.
        entity.Ignore("DateTimeOffset");
    }
}
