using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;
using Npgsql.EntityFrameworkCore.PostgreSQL.Diagnostics.Internal;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure.Internal;

namespace PGLiteNet.SpecificationTests;

#pragma warning disable EF1001
public sealed class LoggingSpecificationTests
    : LoggingRelationalTestBase<NpgsqlDbContextOptionsBuilder, NpgsqlOptionsExtension>, IDisposable
{
    private readonly PGLite _database = new();

    protected override DbContextOptionsBuilder CreateOptionsBuilder(
        IServiceCollection services,
        Action<RelationalDbContextOptionsBuilder<NpgsqlDbContextOptionsBuilder, NpgsqlOptionsExtension>> relationalAction) =>
        new DbContextOptionsBuilder()
            .UseInternalServiceProvider(services.AddEntityFrameworkNpgsql().BuildServiceProvider())
            .UsePGLite(_database, relationalAction);

    protected override TestLogger CreateTestLogger() => new TestLogger<NpgsqlLoggingDefinitions>();

    protected override string ProviderName => "Npgsql.EntityFrameworkCore.PostgreSQL";

    protected override string ProviderVersion => typeof(NpgsqlOptionsExtension).Assembly
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;

    public void Dispose() => _database.Dispose();
}
#pragma warning restore EF1001
