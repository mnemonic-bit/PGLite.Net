using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;

namespace PGLiteNet.SpecificationTests;

public sealed class AdHocAdvancedMappingsQuerySpecificationTests() : AdHocAdvancedMappingsQueryRelationalTestBase(null!)
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    [DeferredSpecification("Npgsql requires a zero offset for PostgreSQL timestamp with time zone parameters.")]
    public override Task Query_generates_correct_datetimeoffset_parameter_definition(int? fractionalSeconds, string postfix) =>
        base.Query_generates_correct_datetimeoffset_parameter_definition(fractionalSeconds, postfix);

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
            onModelCreating ?? (_ => { }),
            onConfiguring,
            addServices,
            conventions =>
            {
                conventions.Properties<DateTime>().HaveColumnType("timestamp without time zone");
                configureConventions?.Invoke(conventions);
            },
            seed,
            shouldLogCategory,
            createTestStore,
            usePooling,
            useServiceProvider);
}
