using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class StoreGeneratedFixupSpecificationTests(
    StoreGeneratedFixupSpecificationTests.StoreGeneratedFixupPGLiteFixture fixture)
    : StoreGeneratedFixupRelationalTestBase<StoreGeneratedFixupSpecificationTests.StoreGeneratedFixupPGLiteFixture>(fixture)
{
    protected override bool EnforcesFKs => true;

    protected override void UseTransaction(DatabaseFacade facade, IDbContextTransaction transaction) =>
        facade.UseTransaction(transaction.GetDbTransaction());

    protected override void MarkIdsTemporary(DbContext context, object dependent, object principal)
    {
        var entry = context.Entry(dependent);
        entry.Property("Id1").IsTemporary = true;
        entry.Property("Id2").IsTemporary = true;
        foreach (var property in entry.Properties)
        {
            if (property.Metadata.IsForeignKey())
                property.IsTemporary = true;
        }

        entry = context.Entry(principal);
        entry.Property("Id1").IsTemporary = true;
        entry.Property("Id2").IsTemporary = true;
    }

    protected override void MarkIdsTemporary(DbContext context, object game, object level, object item)
    {
        context.Entry(game).Property(nameof(Game.Id)).IsTemporary = true;
        context.Entry(item).Property(nameof(Item.Id)).IsTemporary = true;
    }

    public sealed class StoreGeneratedFixupPGLiteFixture : StoreGeneratedFixupRelationalFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);

            Type[] compositeKeyTypes =
            [
                typeof(Parent), typeof(Child), typeof(ParentPN), typeof(ChildPN),
                typeof(ParentDN), typeof(ChildDN), typeof(ParentNN), typeof(ChildNN),
                typeof(Category), typeof(Product), typeof(CategoryPN), typeof(ProductPN),
                typeof(CategoryDN), typeof(ProductDN), typeof(CategoryNN), typeof(ProductNN)
            ];

            foreach (var type in compositeKeyTypes)
            {
                var entity = modelBuilder.Entity(type);
                entity.Property<int>("Id1").ValueGeneratedOnAdd();
                entity.Property<Guid>("Id2").ValueGeneratedOnAdd().HasDefaultValueSql("gen_random_uuid()");
            }

            modelBuilder.Entity<Item>().Property(e => e.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<Game>().Property(e => e.Id).ValueGeneratedOnAdd().HasDefaultValueSql("gen_random_uuid()");
        }
    }
}
