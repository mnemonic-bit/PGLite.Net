using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit.Abstractions;

namespace PGLiteNet.SpecificationTests;

public sealed class ComplexTypesTrackingSpecificationTests(
    ComplexTypesTrackingSpecificationTests.ComplexTypesTrackingPGLiteFixture fixture,
    ITestOutputHelper testOutputHelper)
    : ComplexTypesTrackingRelationalTestBase<ComplexTypesTrackingSpecificationTests.ComplexTypesTrackingPGLiteFixture>(
        fixture, testOutputHelper)
{
    public sealed class ComplexTypesTrackingPGLiteFixture : RelationalFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
            configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp without time zone");
        }
    }
}
