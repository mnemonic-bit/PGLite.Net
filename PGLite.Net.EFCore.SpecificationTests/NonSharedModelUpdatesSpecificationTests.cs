using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.EntityFrameworkCore.Update;

namespace PGLiteNet.SpecificationTests;

public sealed class NonSharedModelUpdatesSpecificationTests()
    : NonSharedModelUpdatesTestBase(null!)
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;
}
