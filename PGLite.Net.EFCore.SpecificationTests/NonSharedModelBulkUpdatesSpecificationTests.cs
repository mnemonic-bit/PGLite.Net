using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.BulkUpdates;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class NonSharedModelBulkUpdatesSpecificationTests()
    : NonSharedModelBulkUpdatesRelationalTestBase(null!)
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;

    public override async Task Update_main_table_in_entity_with_entity_splitting(bool async)
    {
        var contextFactory = await InitializeAsync<DbContext>(
            onModelCreating: model => model.Entity<Blog>()
                .ToTable("Blogs")
                .SplitToTable("BlogsPart1", table =>
                {
                    table.Property(e => e.Title);
                    table.Property(e => e.Rating);
                }),
            seed: async context =>
            {
                context.Set<Blog>().Add(new Blog { Title = "SomeBlog" });
                await context.SaveChangesAsync();
            });

        await AssertUpdate(
            async,
            contextFactory.CreateContext,
            context => context.Set<Blog>(),
            setters => setters.SetProperty(e => e.CreationTimestamp, e => new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc)),
            rowsAffectedCount: 1);
    }
}
