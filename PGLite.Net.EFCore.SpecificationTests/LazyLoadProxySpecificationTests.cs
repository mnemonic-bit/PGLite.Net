using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class LazyLoadProxySpecificationTests(LazyLoadProxySpecificationTests.PGLiteFixture fixture)
    : LazyLoadProxyRelationalTestBase<LazyLoadProxySpecificationTests.PGLiteFixture>(fixture)
{
    protected override string SerializedBlogs1 =>
        base.SerializedBlogs1.Replace("\"Charge\": 1.00", "\"Charge\": 1.0", StringComparison.Ordinal);

    protected override string SerializedBlogs2 =>
        base.SerializedBlogs2.Replace("\"Charge\": 1.00", "\"Charge\": 1.0", StringComparison.Ordinal);

    [DeferredSpecification("Tracking the recursive property lazy-loads a reference while the original reader is still active.")]
    public override void Lazy_load_one_to_one_reference_with_recursive_property(EntityState state) =>
        base.Lazy_load_one_to_one_reference_with_recursive_property(state);

    [DeferredSpecification("Lazy loading during query projection requires a second active reader on the same connection.")]
    public override void Top_level_projection_track_entities_before_passing_to_client_method() =>
        base.Top_level_projection_track_entities_before_passing_to_client_method();

    public sealed class PGLiteFixture : LoadRelationalFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);
            modelBuilder.Entity<Quest>().Property(e => e.Birthday).HasColumnType("timestamp without time zone");
            modelBuilder.Entity<Parson>().Property(e => e.Birthday).HasColumnType("timestamp without time zone");
        }
    }
}
