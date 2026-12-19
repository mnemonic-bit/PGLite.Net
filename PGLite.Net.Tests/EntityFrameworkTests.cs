using System.Transactions;
using AwesomeAssertions;
using Microsoft.EntityFrameworkCore;

namespace PGLiteNet;

public sealed class EntityFrameworkTests
{
    [Fact]
    public async Task ReusesTheAmbientTransactionAcrossSaveChanges()
    {
        using var db = new PGLite();
        await using var context = new ItemsContext(Options(db));
        await context.Database.EnsureCreatedAsync();

        using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        {
            context.Items.Add(new Item { Label = "first" });
            (await context.SaveChangesAsync()).Should().Be(1);
            context.Items.Add(new Item { Label = "second" });
            (await context.SaveChangesAsync()).Should().Be(1);
        }

        (await context.Items.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task CreatesSchemaAndPerformsCrudAcrossContexts()
    {
        using var db = new PGLite();
        var options = Options(db);
        int id;
        await using (var context = new ItemsContext(options))
        {
            (await context.Database.EnsureCreatedAsync()).Should().BeTrue();
            var item = new Item { Label = "original" };
            context.Items.AddRange(item, new Item { Label = "other" });
            (await context.SaveChangesAsync()).Should().Be(2);
            item.Id.Should().BePositive();
            id = item.Id;
        }

        await using (var context = new ItemsContext(options))
        {
            (await context.Database.EnsureCreatedAsync()).Should().BeFalse();
            var filter = "orig";
            var item = await context.Items.SingleAsync(item => item.Label.StartsWith(filter));
            item.Id.Should().Be(id);
            item.Label = "updated";
            (await context.SaveChangesAsync()).Should().Be(1);
            (await context.Items.AsNoTracking().SingleAsync(item => item.Id == id)).Label.Should().Be("updated");

            await using (var transaction = await context.Database.BeginTransactionAsync())
            {
                context.Items.Remove(item);
                (await context.SaveChangesAsync()).Should().Be(1);
                (await context.Items.AnyAsync(item => item.Id == id)).Should().BeFalse();
                await transaction.RollbackAsync();
            }
            context.Items.Remove(await context.Items.SingleAsync(item => item.Id == id));
            (await context.SaveChangesAsync()).Should().Be(1);
            (await context.Items.Select(item => item.Label).ToArrayAsync()).Should().Equal("other");
        }
    }

    [Fact]
    public void SavesCommittedEfChangesAndReopensTheHybridArchive()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var storage = PGLiteStorage.Hybrid(Path.Combine(directory.FullName, "snapshot.tar.gz"));
            using (var db = new PGLite(storage))
            {
                using var context = new ItemsContext(Options(db));
                context.Database.EnsureCreated();
                context.Items.Add(new Item { Label = "saved" });
                context.SaveChanges();
                context.Database.OpenConnection();

                using (var transaction = context.Database.BeginTransaction())
                {
                    context.Items.Add(new Item { Label = "rolled back" });
                    context.SaveChanges();
                    Action save = db.SaveToDisk;
                    save.Should().Throw<InvalidOperationException>();
                    transaction.Rollback();
                }

                db.SaveToDisk();
                context.Items.Add(new Item { Label = "not saved" });
                context.SaveChanges();
            }

            using var reopened = new PGLite(storage);
            using var reloaded = new ItemsContext(Options(reopened));
            reloaded.Items.Select(item => item.Label).ToArray().Should().Equal("saved");
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    private static DbContextOptions<ItemsContext> Options(PGLite db) =>
        new DbContextOptionsBuilder<ItemsContext>().UsePGLite(db).Options;

    private sealed class ItemsContext(DbContextOptions<ItemsContext> options) : DbContext(options)
    {
        public DbSet<Item> Items => Set<Item>();
    }

    private sealed class Item
    {
        public int Id { get; set; }
        public string Label { get; set; } = "";
    }
}
