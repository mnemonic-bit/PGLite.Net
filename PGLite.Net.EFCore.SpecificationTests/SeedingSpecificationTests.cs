using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class SeedingSpecificationTests : SeedingTestBase, IAsyncLifetime
{
    private readonly PGLiteTestStore _store =
        (PGLiteTestStore)PGLiteTestStoreFactory.Instance.Create("SeedingTest");

    protected override TestStore TestStore => _store;

    public Task InitializeAsync()
    {
        _store.Database.LoadWasm();
        return Task.CompletedTask;
    }

    public Task DisposeAsync() => _store.DisposeAsync().AsTask();

    protected override SeedingContext CreateContextWithEmptyDatabase(string testId) =>
        new PGLiteSeedingContext(testId, _store);

    private sealed class PGLiteSeedingContext(string testId, PGLiteTestStore store) : SeedingContext(testId)
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
            store.AddProviderOptions(optionsBuilder);
    }
}
