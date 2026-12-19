using Microsoft.EntityFrameworkCore;

namespace PGLiteNet.SpecificationTests;

public sealed class ServiceCollectionExtensionsSpecificationTests()
    : RelationalServiceCollectionExtensionsTestBase(PGLiteTestHelpers.Instance);
