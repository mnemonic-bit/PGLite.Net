using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;

namespace PGLiteNet.SpecificationTests;

public sealed class PGLiteTestHelpers : RelationalTestHelpers
{
    private PGLiteTestHelpers()
    {
    }

    public static PGLiteTestHelpers Instance { get; } = new();

    public override IServiceCollection AddProviderServices(IServiceCollection services) =>
        services.AddEntityFrameworkNpgsql();

    public override DbContextOptionsBuilder UseProviderOptions(DbContextOptionsBuilder optionsBuilder) =>
        optionsBuilder.UseNpgsql("Host=localhost;Database=template1;Username=postgres");
}
