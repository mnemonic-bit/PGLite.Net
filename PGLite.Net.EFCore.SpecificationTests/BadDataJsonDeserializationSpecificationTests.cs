using Microsoft.EntityFrameworkCore;

namespace PGLiteNet.SpecificationTests;

public sealed class BadDataJsonDeserializationSpecificationTests : BadDataJsonDeserializationTestBase
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        base.OnConfiguring(PGLiteTestHelpers.Instance.UseProviderOptions(optionsBuilder));

    [DeferredSpecification("The PGLite test provider does not register the PostGIS geometry type mapping.")]
    public override void Throws_for_bad_point_as_GeoJson(string json) =>
        base.Throws_for_bad_point_as_GeoJson(json);
}
