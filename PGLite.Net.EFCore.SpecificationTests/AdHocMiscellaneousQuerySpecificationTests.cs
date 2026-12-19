using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

namespace PGLiteNet.SpecificationTests;

public sealed class AdHocMiscellaneousQuerySpecificationTests() : AdHocMiscellaneousQueryRelationalTestBase(null!)
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    protected override DbContextOptionsBuilder SetParameterizedCollectionMode(
        DbContextOptionsBuilder optionsBuilder, ParameterTranslationMode parameterizedCollectionMode)
    {
        new NpgsqlDbContextOptionsBuilder(optionsBuilder).UseParameterizedCollectionMode(parameterizedCollectionMode);
        return optionsBuilder;
    }

    protected override Task Seed2951(Context2951 context) =>
        context.Database.ExecuteSqlRawAsync("""
            CREATE TABLE "ZeroKey" ("Id" int);
            INSERT INTO "ZeroKey" VALUES (NULL);
            """);

    [DeferredSpecification("Npgsql supports mapping JsonElement, so the upstream model is valid and does not throw.")]
    public override Task Mapping_JsonElement_property_throws_a_meaningful_exception() =>
        base.Mapping_JsonElement_property_throws_a_meaningful_exception();

    [DeferredSpecification("The upstream column and function return type use the SQL Server datetime type.")]
    public override Task StoreType_for_UDF_used(bool async) => base.StoreType_for_UDF_used(async);

    protected override Task<ContextFactory<TContext>> InitializeAsync<TContext>(
        Action<ModelBuilder>? onModelCreating = null,
        Action<DbContextOptionsBuilder>? onConfiguring = null,
        Func<IServiceCollection, IServiceCollection>? addServices = null,
        Action<ModelConfigurationBuilder>? configureConventions = null,
        Func<TContext, Task>? seed = null,
        Func<string, bool>? shouldLogCategory = null,
        Func<TestStore>? createTestStore = null,
        bool usePooling = true,
        bool useServiceProvider = true) =>
        base.InitializeAsync(
            typeof(TContext) == typeof(Context26744)
                ? model =>
                {
                    onModelCreating?.Invoke(model);
                    var child = model.Entity<Context26744.Child>();
                    child.Property(e => e.SomeNullableDateTime).HasColumnType("timestamp without time zone");
                    child.Property(e => e.SomeOtherNullableDateTime).HasColumnType("timestamp without time zone");
                }
                : onModelCreating,
            onConfiguring,
            addServices,
            configureConventions,
            seed,
            shouldLogCategory,
            createTestStore,
            usePooling,
            useServiceProvider);
}
