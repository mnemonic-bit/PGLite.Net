using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class MonsterFixupSpecificationTests(MonsterFixupSpecificationTests.PGLiteFixture fixture)
    : MonsterFixupTestBase<MonsterFixupSpecificationTests.PGLiteFixture>(fixture)
{
    public sealed class PGLiteFixture : MonsterFixupChangedChangingFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        protected override void OnModelCreating<TMessage, TProduct, TProductPhoto, TProductReview, TComputerDetail, TDimensions>(
            ModelBuilder builder)
        {
            base.OnModelCreating<TMessage, TProduct, TProductPhoto, TProductReview, TComputerDetail, TDimensions>(builder);

            foreach (var property in builder.Model.GetEntityTypes().SelectMany(entity => entity.GetProperties()))
            {
                if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                    property.SetColumnType("timestamp without time zone");
            }

            builder.Entity<TMessage>().Property(e => e.MessageId).UseSerialColumn();
            builder.Entity<TProductPhoto>().Property(e => e.PhotoId).UseSerialColumn();
            builder.Entity<TProductReview>().Property(e => e.ReviewId).UseSerialColumn();
        }
    }
}
