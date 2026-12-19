using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class BuiltInDataTypesSpecificationTests(BuiltInDataTypesSpecificationTests.PGLiteFixture fixture)
    : BuiltInDataTypesTestBase<BuiltInDataTypesSpecificationTests.PGLiteFixture>(fixture)
{
    [DeferredSpecification("The upstream test writes a UTC DateTime to the same timestamp without time zone property used for unspecified DateTime values.")]
    public override Task Can_insert_and_read_back_all_nullable_data_types_with_values_set_to_non_null() =>
        base.Can_insert_and_read_back_all_nullable_data_types_with_values_set_to_non_null();

    public sealed class PGLiteFixture : BuiltInDataTypesFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
        public override bool StrictEquality => false;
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
            modelBuilder.Entity<BuiltInDataTypes>().Property(e => e.TestDateTime)
                .HasColumnType("timestamp without time zone");
            modelBuilder.Entity<BuiltInNullableDataTypes>().Property(e => e.TestNullableDateTime)
                .HasColumnType("timestamp without time zone");
            modelBuilder.Entity<BuiltInDataTypesShadow>().Property(nameof(BuiltInDataTypes.TestDateTime))
                .HasColumnType("timestamp without time zone");
            modelBuilder.Entity<BuiltInNullableDataTypesShadow>().Property(nameof(BuiltInNullableDataTypes.TestNullableDateTime))
                .HasColumnType("timestamp without time zone");

            // PostgreSQL timestamptz does not preserve the nonzero offsets expected by these test entities.
            modelBuilder.Entity<BuiltInDataTypes>().Ignore(e => e.TestDateTimeOffset);
            modelBuilder.Entity<BuiltInNullableDataTypes>().Property(e => e.TestNullableDateTimeOffset)
                .HasConversion(value => value!.Value.ToUniversalTime(), value => value);
            modelBuilder.Entity<BuiltInDataTypesShadow>().Ignore(nameof(BuiltInDataTypes.TestDateTimeOffset));
            modelBuilder.Entity<BuiltInNullableDataTypesShadow>().Ignore(nameof(BuiltInNullableDataTypes.TestNullableDateTimeOffset));
            PGLiteDataTypeMappings.ConfigureBackedType(modelBuilder.Entity<ObjectBackedDataTypes>());
            PGLiteDataTypeMappings.ConfigureBackedType(modelBuilder.Entity<NullableBackedDataTypes>());
            PGLiteDataTypeMappings.ConfigureBackedType(modelBuilder.Entity<NonNullableBackedDataTypes>());
        }
    }
}
