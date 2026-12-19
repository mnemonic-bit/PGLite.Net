using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class MaterializationInterceptionSpecificationTests(NonSharedFixture fixture)
    : MaterializationInterceptionTestBase<MaterializationInterceptionSpecificationTests.PGLiteLibraryContext>(fixture)
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    public sealed class PGLiteLibraryContext(DbContextOptions options) : LibraryContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<TestEntity30244>().OwnsMany(e => e.Settings);
        }
    }
}
