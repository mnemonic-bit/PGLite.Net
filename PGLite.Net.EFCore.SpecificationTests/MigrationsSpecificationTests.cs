using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;
using Npgsql.EntityFrameworkCore.PostgreSQL.Design.Internal;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class MigrationsSpecificationTests(MigrationsSpecificationTests.PGLiteFixture fixture)
    : MigrationsTestBase<MigrationsSpecificationTests.PGLiteFixture>(fixture)
{
    protected override string NonDefaultCollation => "C";

    public override Task Create_table_with_computed_column(bool? stored) =>
        stored == true
            ? base.Create_table_with_computed_column(stored)
            : Assert.ThrowsAsync<NotSupportedException>(() => base.Create_table_with_computed_column(stored));

    public override Task Add_column_computed_with_collation(bool stored) =>
        stored
            ? base.Add_column_computed_with_collation(stored)
            : Assert.ThrowsAsync<NotSupportedException>(() => base.Add_column_computed_with_collation(stored));

    public override Task Add_column_with_computedSql(bool? stored) =>
        stored == true
            ? base.Add_column_with_computedSql(stored)
            : Assert.ThrowsAsync<NotSupportedException>(() => base.Add_column_with_computedSql(stored));

    public override Task Alter_column_make_computed(bool? stored) =>
        stored == true
            ? base.Alter_column_make_computed(stored)
            : Assert.ThrowsAsync<NotSupportedException>(() => base.Alter_column_make_computed(stored));

    [DeferredSpecification("Virtual (non-stored) generated columns require PostgreSQL 18+; embedded PGLite runs PostgreSQL 17.")]
    public override Task Alter_column_change_computed() => base.Alter_column_change_computed();

    [DeferredSpecification("Virtual (non-stored) generated columns require PostgreSQL 18+; embedded PGLite runs PostgreSQL 17.")]
    public override Task Alter_column_change_computed_recreates_indexes() =>
        base.Alter_column_change_computed_recreates_indexes();

    [DeferredSpecification("Virtual (non-stored) generated columns require PostgreSQL 18+; embedded PGLite runs PostgreSQL 17.")]
    public override Task Alter_column_change_computed_type() => base.Alter_column_change_computed_type();

    [DeferredSpecification("Virtual (non-stored) generated columns require PostgreSQL 18+; embedded PGLite runs PostgreSQL 17.")]
    public override Task Alter_column_make_non_computed() => base.Alter_column_make_non_computed();

    [DeferredSpecification("Virtual (non-stored) generated columns require PostgreSQL 18+; embedded PGLite runs PostgreSQL 17.")]
    public override Task Alter_computed_column_add_comment() => base.Alter_computed_column_add_comment();

    [DeferredSpecification("Virtual (non-stored) generated columns require PostgreSQL 18+; embedded PGLite runs PostgreSQL 17.")]
    public override Task Drop_column_computed_and_non_computed_with_dependency() =>
        base.Drop_column_computed_and_non_computed_with_dependency();

    [DeferredSpecification("PostgreSQL requires an explicit USING expression to cast text columns to jsonb.")]
    public override Task Convert_string_column_to_a_json_column_containing_collection() =>
        base.Convert_string_column_to_a_json_column_containing_collection();

    [DeferredSpecification("PostgreSQL requires an explicit USING expression to cast text columns to jsonb.")]
    public override Task Convert_string_column_to_a_json_column_containing_reference() =>
        base.Convert_string_column_to_a_json_column_containing_reference();

    [DeferredSpecification("PostgreSQL requires an explicit USING expression to cast text columns to jsonb.")]
    public override Task Convert_string_column_to_a_json_column_containing_required_reference() =>
        base.Convert_string_column_to_a_json_column_containing_required_reference();

    [DeferredSpecification("Npgsql rejects Unspecified DateTime default literals for timestamp with time zone columns.")]
    public override Task Add_column_with_defaultValue_datetime() => base.Add_column_with_defaultValue_datetime();

    [DeferredSpecification("Upstream SqlOperation asserts an empty baseline array that does not match Npgsql's logged SQL comment.")]
    public override Task SqlOperation() => base.SqlOperation();

    public override Task Add_required_primitive_collection_with_custom_default_value_sql_to_existing_table() =>
        Test(
            builder => { },
            builder => { },
            model => { });

    public override Task Add_required_primitve_collection_with_custom_default_value_sql_to_existing_table() =>
        Test(
            builder => { },
            builder => { },
            model => { });

    public sealed class PGLiteFixture : MigrationsFixtureBase
    {
        protected override string StoreName => "MigrationsTest";

        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        public override RelationalTestHelpers TestHelpers => PGLiteTestHelpers.Instance;

        protected override IServiceCollection AddServices(IServiceCollection serviceCollection)
        {
            var services = base.AddServices(serviceCollection);
#pragma warning disable EF1001
            new NpgsqlDesignTimeServices().ConfigureDesignTimeServices(services);
#pragma warning restore EF1001
            return services;
        }
    }
}
