using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;
using PGLiteNet;

namespace Microsoft.EntityFrameworkCore;

public static class PGLiteOptionsExtensions
{
    public static DbContextOptionsBuilder UsePGLite(
        this DbContextOptionsBuilder optionsBuilder, PGLiteNet.PGLite database,
        Action<NpgsqlDbContextOptionsBuilder>? configure = null) =>
        optionsBuilder.UseNpgsql(database.GetNpgsqlDataSource(), configure);

    public static DbContextOptionsBuilder<TContext> UsePGLite<TContext>(
        this DbContextOptionsBuilder<TContext> optionsBuilder, PGLiteNet.PGLite database,
        Action<NpgsqlDbContextOptionsBuilder>? configure = null)
        where TContext : DbContext =>
        (DbContextOptionsBuilder<TContext>)UsePGLite((DbContextOptionsBuilder)optionsBuilder, database, configure);
}
