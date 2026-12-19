using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestModels.Northwind;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Npgsql;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class NorthwindQueryNoClientEvalSpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : QueryNoClientEvalTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture);

public sealed class NorthwindQueryWarningsSpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : WarningsTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture);

public sealed class NorthwindAggregateOperatorsQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindAggregateOperatorsQueryRelationalTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
    public override Task Contains_with_local_anonymous_type_array_closure(bool async) =>
        AssertTranslationFailed(() => base.Contains_with_local_anonymous_type_array_closure(async));

    public override async Task Contains_with_local_enumerable_inline(bool async) =>
        Assert.Contains("Conflicting type mappings", (await Assert.ThrowsAsync<InvalidOperationException>(
            () => base.Contains_with_local_enumerable_inline(async))).Message);

    public override Task Contains_with_local_tuple_array_closure(bool async) =>
        Assert.ThrowsAsync<InvalidCastException>(() => base.Contains_with_local_tuple_array_closure(async));
}

public sealed class NorthwindFunctionsQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindFunctionsQueryRelationalTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
}

public sealed class NorthwindGroupByQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindGroupByQueryRelationalTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
}

public sealed class NorthwindMiscellaneousQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindMiscellaneousQueryRelationalTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
    public override Task Add_minutes_on_constant_value(bool async) =>
        AssertQuery(
            async,
            ss => ss.Set<Order>().Where(o => o.OrderID < 10500)
                .OrderBy(o => o.OrderID)
                .Select(o => new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMinutes(o.OrderID % 25)),
            assertOrder: true);

    public override async Task Client_code_unknown_method(bool async) =>
        Assert.Contains($".{nameof(UnknownMethod)}' failed.", (await Assert.ThrowsAsync<InvalidOperationException>(
            () => base.Client_code_unknown_method(async))).Message);

    public override async Task Client_code_using_instance_method_throws(bool async) =>
        Assert.Equal(CoreStrings.ClientProjectionCapturingConstantInMethodInstance(GetType().FullName, "InstanceMethod"),
            (await Assert.ThrowsAsync<InvalidOperationException>(() => base.Client_code_using_instance_method_throws(async))).Message);

    public override async Task Client_code_using_instance_in_static_method(bool async) =>
        Assert.Equal(CoreStrings.ClientProjectionCapturingConstantInMethodArgument(GetType().FullName, "StaticMethod"),
            (await Assert.ThrowsAsync<InvalidOperationException>(() => base.Client_code_using_instance_in_static_method(async))).Message);

    public override async Task Client_code_using_instance_in_anonymous_type(bool async) =>
        Assert.Equal(CoreStrings.ClientProjectionCapturingConstantInTree(GetType().FullName),
            (await Assert.ThrowsAsync<InvalidOperationException>(() => base.Client_code_using_instance_in_anonymous_type(async))).Message);

    public override Task Max_on_empty_sequence_throws(bool async) =>
        Assert.ThrowsAsync<InvalidOperationException>(() => base.Max_on_empty_sequence_throws(async));

    public override async Task Entity_equality_through_subquery_composite_key(bool async) =>
        Assert.Equal(CoreStrings.EntityEqualityOnCompositeKeyEntitySubqueryNotSupported("==", nameof(OrderDetail)),
            (await Assert.ThrowsAsync<InvalidOperationException>(() => base.Entity_equality_through_subquery_composite_key(async))).Message);

    [DeferredSpecification("The inner FirstOrDefault has no ORDER BY, and the expected order uses LINQ's null ordering rather than PostgreSQL's.")]
    public override Task Entity_equality_orderby_subquery(bool async) => base.Entity_equality_orderby_subquery(async);

    public override Task Where_nanosecond_and_microsecond_component(bool async) =>
        AssertTranslationFailed(() => base.Where_nanosecond_and_microsecond_component(async));
}

public sealed class NorthwindNavigationsQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindNavigationsQueryRelationalTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
}

public sealed class NorthwindDbFunctionsQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindDbFunctionsQueryRelationalTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
    protected override string CaseInsensitiveCollation => "pglite_case_insensitive";
    protected override string CaseSensitiveCollation => "POSIX";

    [DeferredSpecification("The bundled PostgreSQL WebAssembly build does not support ICU collations.")]
    public override Task Collate_case_insensitive(bool async) => base.Collate_case_insensitive(async);

    public override Task Like_literal(bool async) =>
        AssertCount(
            async,
            ss => ss.Set<Customer>(),
            ss => ss.Set<Customer>(),
            c => EF.Functions.Like(c.ContactName, "%M%"),
            c => c.ContactName.Contains("M"));
}

public sealed class NorthwindSqlQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindSqlQueryTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
    protected override DbParameter CreateDbParameter(string name, object value) =>
        new NpgsqlParameter { ParameterName = name, Value = value };
}
