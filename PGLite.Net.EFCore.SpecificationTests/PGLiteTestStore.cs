using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;

namespace PGLiteNet.SpecificationTests;

internal sealed class PGLiteTestStore(string name, PGLite database, bool useSharedConnection)
    : RelationalTestStore(name, shared: false, database.GetNpgsqlDataSource().CreateConnection())
{
    internal PGLite Database => database;

    public override DbContextOptionsBuilder AddProviderOptions(DbContextOptionsBuilder builder) =>
        useSharedConnection
            ? builder.UseNpgsql(Connection)
            : builder.UsePGLite(database);

    public override async Task<TestStore> InitializeAsync(
        IServiceProvider? serviceProvider,
        Func<DbContext>? createContext,
        Func<DbContext, Task>? seed = null,
        Func<DbContext, Task>? clean = null)
    {
        await base.InitializeAsync(serviceProvider, createContext, seed, clean);
        // A held connection would block contexts that open their own physical connection.
        CloseConnection();
        return this;
    }

    protected override async Task InitializeAsync(
        Func<DbContext> createContext, Func<DbContext, Task>? seed, Func<DbContext, Task>? clean)
    {
        // WebAssembly compilation on a cold runner can outlast Npgsql's connection timeout.
        database.LoadWasm();
        await using var context = createContext();
        await context.Database.EnsureCreatedAsync();
        if (seed is not null)
            await seed(context);
    }

    public override async Task CleanAsync(DbContext context)
    {
        await context.Database.ExecuteSqlRawAsync("""
            DO $$
            DECLARE r RECORD;
            BEGIN
                FOR r IN (
                    SELECT nspname FROM pg_namespace
                    WHERE nspname NOT LIKE 'pg_%' AND nspname <> 'information_schema'
                ) LOOP
                    EXECUTE 'DROP SCHEMA ' || quote_ident(r.nspname) || ' CASCADE';
                END LOOP;
            END $$;
            CREATE SCHEMA public;
            """);
    }

    public override async ValueTask DisposeAsync()
    {
        try
        {
            await base.DisposeAsync();
        }
        finally
        {
            database.Dispose();
        }
    }
}

internal sealed class PGLiteTestStoreFactory(bool useSharedConnection = false) : RelationalTestStoreFactory
{
    public static PGLiteTestStoreFactory Instance { get; } = new();
    public static PGLiteTestStoreFactory SharedConnection { get; } = new(useSharedConnection: true);

    public override TestStore Create(string storeName) => new PGLiteTestStore(storeName, new PGLite(), useSharedConnection);

    public override TestStore GetOrCreate(string storeName) => Create(storeName);

    public override IServiceCollection AddProviderServices(IServiceCollection serviceCollection) =>
        serviceCollection.AddEntityFrameworkNpgsql();
}
