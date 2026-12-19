using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestModels.ComplexNavigationsModel;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class ComplexNavigationsQuerySpecificationTests(ComplexNavigationsQueryPGLiteFixture fixture)
    : ComplexNavigationsQueryRelationalTestBase<ComplexNavigationsQueryPGLiteFixture>(fixture)
{
    public override Task Join_with_result_selector_returning_queryable_throws_validation_error(bool async) =>
        Assert.ThrowsAsync<ArgumentException>(() => base.Join_with_result_selector_returning_queryable_throws_validation_error(async));

    public override Task GroupJoin_client_method_in_OrderBy(bool async) =>
        AssertTranslationFailed(() => base.GroupJoin_client_method_in_OrderBy(async));

    public override Task OrderBy_collection_count_ThenBy_reference_navigation(bool async) =>
        AssertQuery(
            async,
            ss => ss.Set<Level1>()
                .OrderBy(l1 => l1.OneToOne_Required_FK1.OneToMany_Required2.Count())
                .ThenBy(l1 => l1.OneToOne_Required_FK1.OneToOne_Required_FK2.Name)
                .ThenBy(l1 => l1.Id),
            ss => ss.Set<Level1>()
                .OrderBy(l1 => l1.OneToOne_Required_FK1 == null ? 0 : l1.OneToOne_Required_FK1.OneToMany_Required2.Count())
                .ThenBy(l1 => l1.OneToOne_Required_FK1.OneToOne_Required_FK2.Name)
                .ThenBy(l1 => l1.Id),
            assertOrder: true);
}

public sealed class ComplexNavigationsSharedTypeQuerySpecificationTests(ComplexNavigationsSharedTypeQueryPGLiteFixture fixture)
    : ComplexNavigationsSharedTypeQueryRelationalTestBase<ComplexNavigationsSharedTypeQueryPGLiteFixture>(fixture)
{
    public override Task Join_with_result_selector_returning_queryable_throws_validation_error(bool async) =>
        Assert.ThrowsAsync<ArgumentException>(() => base.Join_with_result_selector_returning_queryable_throws_validation_error(async));

    public override Task GroupJoin_client_method_in_OrderBy(bool async) =>
        AssertTranslationFailed(() => base.GroupJoin_client_method_in_OrderBy(async));
}
