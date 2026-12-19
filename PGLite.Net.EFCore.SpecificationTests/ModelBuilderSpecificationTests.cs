using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ModelBuilding;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class ModelBuilderSpecificationTests : RelationalModelBuilderTest
{
    public sealed class NonRelationshipSpecificationTests(PGLiteFixture fixture)
        : RelationalNonRelationshipTestBase(fixture), IClassFixture<PGLiteFixture>
    {
        protected override TestModelBuilder CreateModelBuilder(Action<ModelConfigurationBuilder>? configure) =>
            new GenericTestModelBuilder(Fixture, configure);

        protected override void Mapping_throws_for_non_ignored_three_dimensional_array()
        {
            var builder = CreateModelBuilder(null);
            builder.Entity<ThreeDee>();
            var model = builder.FinalizeModel();
            Assert.Equal(typeof(int[,,]), model.FindEntityType(typeof(ThreeDee))!.FindProperty(nameof(ThreeDee.Three))!.ClrType);
        }
    }

    public sealed class ComplexTypeSpecificationTests(PGLiteFixture fixture)
        : RelationalComplexTypeTestBase(fixture), IClassFixture<PGLiteFixture>
    {
        protected override TestModelBuilder CreateModelBuilder(Action<ModelConfigurationBuilder>? configure) =>
            new GenericTestModelBuilder(Fixture, configure);
    }

    public sealed class ComplexCollectionSpecificationTests(PGLiteFixture fixture)
        : RelationalComplexCollectionTestBase(fixture), IClassFixture<PGLiteFixture>
    {
        protected override TestModelBuilder CreateModelBuilder(Action<ModelConfigurationBuilder>? configure) =>
            new GenericTestModelBuilder(Fixture, configure);
    }

    public sealed class InheritanceSpecificationTests(PGLiteFixture fixture)
        : RelationalInheritanceTestBase(fixture), IClassFixture<PGLiteFixture>
    {
        protected override TestModelBuilder CreateModelBuilder(Action<ModelConfigurationBuilder>? configure) =>
            new GenericTestModelBuilder(Fixture, configure);
    }

    public sealed class OneToManySpecificationTests(PGLiteFixture fixture)
        : RelationalOneToManyTestBase(fixture), IClassFixture<PGLiteFixture>
    {
        protected override TestModelBuilder CreateModelBuilder(Action<ModelConfigurationBuilder>? configure) =>
            new GenericTestModelBuilder(Fixture, configure);
    }

    public sealed class ManyToOneSpecificationTests(PGLiteFixture fixture)
        : RelationalManyToOneTestBase(fixture), IClassFixture<PGLiteFixture>
    {
        protected override TestModelBuilder CreateModelBuilder(Action<ModelConfigurationBuilder>? configure) =>
            new GenericTestModelBuilder(Fixture, configure);
    }

    public sealed class OneToOneSpecificationTests(PGLiteFixture fixture)
        : RelationalOneToOneTestBase(fixture), IClassFixture<PGLiteFixture>
    {
        protected override TestModelBuilder CreateModelBuilder(Action<ModelConfigurationBuilder>? configure) =>
            new GenericTestModelBuilder(Fixture, configure);
    }

    public sealed class ManyToManySpecificationTests(PGLiteFixture fixture)
        : RelationalManyToManyTestBase(fixture), IClassFixture<PGLiteFixture>
    {
        protected override TestModelBuilder CreateModelBuilder(Action<ModelConfigurationBuilder>? configure) =>
            new GenericTestModelBuilder(Fixture, configure);
    }

    public sealed class OwnedTypesSpecificationTests(PGLiteFixture fixture)
        : RelationalOwnedTypesTestBase(fixture), IClassFixture<PGLiteFixture>
    {
        protected override TestModelBuilder CreateModelBuilder(Action<ModelConfigurationBuilder>? configure) =>
            new GenericTestModelBuilder(Fixture, configure);

        public override void Can_use_sproc_mapping_with_owned_reference()
        {
            var exception = Assert.Throws<InvalidOperationException>(base.Can_use_sproc_mapping_with_owned_reference);
            Assert.Contains("PostgreSQL stored procedures do not support result columns", exception.Message, StringComparison.Ordinal);
        }
    }

    public sealed class PGLiteFixture : RelationalModelBuilderFixture
    {
        public override TestHelpers TestHelpers => PGLiteTestHelpers.Instance;
    }
}
