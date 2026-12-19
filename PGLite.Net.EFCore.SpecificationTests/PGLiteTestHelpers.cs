using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;
using Npgsql.EntityFrameworkCore.PostgreSQL.Diagnostics.Internal;

namespace PGLiteNet.SpecificationTests;

public sealed class PGLiteTestHelpers : RelationalTestHelpers
{
    private PGLiteTestHelpers()
    {
    }

    public static PGLiteTestHelpers Instance { get; } = new();

#pragma warning disable EF1001
    public override LoggingDefinitions LoggingDefinitions { get; } = new NpgsqlLoggingDefinitions();
#pragma warning restore EF1001

    public override IServiceCollection AddProviderServices(IServiceCollection services) =>
        services.AddEntityFrameworkNpgsql();

    public override DbContextOptionsBuilder UseProviderOptions(DbContextOptionsBuilder optionsBuilder) =>
        optionsBuilder.UseNpgsql("Host=localhost;Database=template1;Username=postgres");
}
