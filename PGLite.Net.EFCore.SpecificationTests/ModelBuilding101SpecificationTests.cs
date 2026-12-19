using Microsoft.EntityFrameworkCore;

namespace PGLiteNet.SpecificationTests;

public sealed class ModelBuilding101SpecificationTests : ModelBuilding101RelationalTestBase
{
    protected override DbContextOptionsBuilder ConfigureContext(DbContextOptionsBuilder optionsBuilder) =>
        PGLiteTestHelpers.Instance.UseProviderOptions(optionsBuilder);
}
