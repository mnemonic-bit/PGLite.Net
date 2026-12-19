using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class NorthwindSelectQuerySpecificationTests(
    NorthwindQueryPGLiteFixture<NoopModelCustomizer> fixture)
    : NorthwindSelectQueryRelationalTestBase<NorthwindQueryPGLiteFixture<NoopModelCustomizer>>(fixture)
{
    public override Task Correlated_collection_after_distinct_with_complex_projection_not_containing_original_identifier(bool async) =>
        Assert.ThrowsAsync<InvalidOperationException>(
            () => base.Correlated_collection_after_distinct_with_complex_projection_not_containing_original_identifier(async));

    public override Task Member_binding_after_ctor_arguments_fails_with_client_eval(bool async) =>
        AssertTranslationFailed(() => base.Member_binding_after_ctor_arguments_fails_with_client_eval(async));

    public override Task SelectMany_with_collection_being_correlated_subquery_which_references_non_mapped_properties_from_inner_and_outer_entity(
        bool async) =>
        Assert.ThrowsAsync<InvalidOperationException>(
            () => base.SelectMany_with_collection_being_correlated_subquery_which_references_non_mapped_properties_from_inner_and_outer_entity(
                async));

    [DeferredSpecification("Non-deterministic row order in PostgreSQL without ORDER BY in lateral subquery.")]
    public override Task Take_on_top_level_and_on_collection_projection_with_outer_apply(bool async) =>
        base.Take_on_top_level_and_on_collection_projection_with_outer_apply(async);
}
