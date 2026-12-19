using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit.Abstractions;

namespace PGLiteNet.SpecificationTests;

public sealed class EntitySplittingSpecificationTests(ITestOutputHelper testOutputHelper)
    : EntitySplittingTestBase(null!, testOutputHelper)
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;
}
