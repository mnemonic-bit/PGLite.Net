using System.Text;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.EntityFrameworkCore.Update;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class UpdateSqlGeneratorSpecificationTests : UpdateSqlGeneratorTestBase
{
    protected override TestHelpers TestHelpers => PGLiteTestHelpers.Instance;

    protected override string RowsAffected => throw new NotSupportedException("Npgsql uses the statement's affected-row count.");

    protected override string SchemaPrefix => Schema + ".";

    protected override IUpdateSqlGenerator CreateSqlGenerator() =>
        TestHelpers.CreateContextServices().GetRequiredService<IUpdateSqlGenerator>();

    protected override void AppendDeleteOperation_creates_full_delete_command_text_verification(StringBuilder sql) =>
        AssertSql(
            """
            DELETE FROM dbo."Ducks"
            WHERE "Id" = @p0;
            """, sql);

    protected override void AppendDeleteOperation_creates_full_delete_command_text_with_concurrency_check_verification(StringBuilder sql) =>
        AssertSql(
            """
            DELETE FROM dbo."Ducks"
            WHERE "Id" = @p0 AND "ConcurrencyToken" IS NULL;
            """, sql);

    protected override void AppendInsertOperation_insert_if_store_generated_columns_exist_verification(StringBuilder sql) =>
        AssertSql(
            """
            INSERT INTO dbo."Ducks" ("Name", "Quacks", "ConcurrencyToken")
            VALUES (@p0, @p1, @p2)
            RETURNING "Id", "Computed";
            """, sql);

    protected override void AppendInsertOperation_for_store_generated_columns_but_no_identity_verification(StringBuilder sql) =>
        AssertSql(
            """
            INSERT INTO dbo."Ducks" ("Id", "Name", "Quacks", "ConcurrencyToken")
            VALUES (@p0, @p1, @p2, @p3)
            RETURNING "Computed";
            """, sql);

    protected override void AppendInsertOperation_for_only_identity_verification(StringBuilder sql) =>
        AssertSql(
            """
            INSERT INTO dbo."Ducks" ("Name", "Quacks", "ConcurrencyToken")
            VALUES (@p0, @p1, @p2)
            RETURNING "Id";
            """, sql);

    protected override void AppendInsertOperation_for_all_store_generated_columns_verification(StringBuilder sql) =>
        AssertSql(
            """
            INSERT INTO dbo."Ducks"
            DEFAULT VALUES
            RETURNING "Id", "Computed";
            """, sql);

    protected override void AppendInsertOperation_for_only_single_identity_columns_verification(StringBuilder sql) =>
        AssertSql(
            """
            INSERT INTO dbo."Ducks"
            DEFAULT VALUES
            RETURNING "Id";
            """, sql);

    protected override void AppendUpdateOperation_if_store_generated_columns_exist_verification(StringBuilder sql) =>
        AssertSql(
            """
            UPDATE dbo."Ducks" SET "Name" = @p0, "Quacks" = @p1, "ConcurrencyToken" = @p2
            WHERE "Id" = @p3 AND "ConcurrencyToken" IS NULL
            RETURNING "Computed";
            """, sql);

    protected override void AppendUpdateOperation_if_store_generated_columns_dont_exist_verification(StringBuilder sql) =>
        AssertSql(
            """
            UPDATE dbo."Ducks" SET "Name" = @p0, "Quacks" = @p1, "ConcurrencyToken" = @p2
            WHERE "Id" = @p3;
            """, sql);

    protected override void AppendUpdateOperation_appends_where_for_concurrency_token_verification(StringBuilder sql) =>
        AssertSql(
            """
            UPDATE dbo."Ducks" SET "Name" = @p0, "Quacks" = @p1, "ConcurrencyToken" = @p2
            WHERE "Id" = @p3 AND "ConcurrencyToken" IS NULL;
            """, sql);

    protected override void AppendUpdateOperation_for_computed_property_verification(StringBuilder sql) =>
        AssertSql(
            """
            UPDATE dbo."Ducks" SET "Name" = @p0, "Quacks" = @p1, "ConcurrencyToken" = @p2
            WHERE "Id" = @p3
            RETURNING "Computed";
            """, sql);

    public override void GenerateNextSequenceValueOperation_returns_statement_with_sanitized_sequence() =>
        Assert.Equal("""SELECT nextval('"sequence""; --"')""",
            CreateSqlGenerator().GenerateNextSequenceValueOperation("sequence" + CloseDelimiter + "; --", null));

    public override void GenerateNextSequenceValueOperation_correctly_handles_schemas() =>
        Assert.Equal("""SELECT nextval('dbo.mysequence')""",
            CreateSqlGenerator().GenerateNextSequenceValueOperation("mysequence", "dbo"));

    private static void AssertSql(string expected, StringBuilder sql) =>
        Assert.Equal(expected.ReplaceLineEndings() + Environment.NewLine, sql.ToString());
}
