using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class ToSqlQuerySpecificationTests() : ToSqlQueryTestBase(null!)
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    public override async Task Entity_type_with_navigation_mapped_to_SqlQuery(bool async)
    {
        var contextFactory = await InitializeAsync<Context27629>(
            onModelCreating: model => model.Entity<PostStat>().ToSqlQuery("SELECT * FROM \"PostStats\""),
            seed: async context =>
            {
                var author = new Author { Name = "Toast", Posts = { new Post { Title = "Sausages of the world!" } } };
                context.Add(author);
                await context.SaveChangesAsync();

                var postStat = new PostStat { Count = 10, Author = author };
                author.PostStat = postStat;
                context.Add(postStat);
                await context.SaveChangesAsync();
            });

        using var context = contextFactory.CreateContext();
        var query = context.Authors.Select(author => new { Author = author, PostCount = author.PostStat!.Count });
        var result = Assert.Single(async ? await query.ToListAsync() : query.ToList());
        Assert.Equal("Toast", result.Author.Name);
        Assert.Equal(10, result.PostCount);
    }
}
