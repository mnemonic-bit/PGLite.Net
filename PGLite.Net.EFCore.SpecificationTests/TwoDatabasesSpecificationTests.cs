using Microsoft.EntityFrameworkCore;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class TwoDatabasesSpecificationTests(TwoDatabasesSpecificationTests.PGLiteFixture fixture)
    : TwoDatabasesTestBase(fixture), IClassFixture<TwoDatabasesSpecificationTests.PGLiteFixture>
{
    private const string ConnectionStringReason =
        "Npgsql redacts the instance-owned bridge password from the connection string returned by a data-source-backed context.";

    [DeferredSpecification(ConnectionStringReason)]
    public override void Can_query_from_one_connection_string_and_save_changes_to_another() =>
        base.Can_query_from_one_connection_string_and_save_changes_to_another();

    [DeferredSpecification(ConnectionStringReason)]
    public override void Can_set_connection_string_in_interceptor(bool withConnectionString, bool withNullConnectionString) =>
        base.Can_set_connection_string_in_interceptor(withConnectionString, withNullConnectionString);

    protected override string DummyConnectionString => "Host=localhost;Database=DoesNotExist";

    protected override DbContextOptionsBuilder CreateTestOptions(
        DbContextOptionsBuilder optionsBuilder,
        bool withConnectionString = false,
        bool withNullConnectionString = false) =>
        withConnectionString
            ? optionsBuilder.UseNpgsql(withNullConnectionString ? null : DummyConnectionString)
            : optionsBuilder.UseNpgsql();

    protected override TwoDatabasesWithDataContext CreateBackingContext(string databaseName) =>
        new(new DbContextOptionsBuilder().UsePGLite(fixture.CreateDatabase()).Options);

    public sealed class PGLiteFixture : FixtureBase, IDisposable
    {
        private readonly List<PGLite> _databases = [];

        internal PGLite CreateDatabase()
        {
            var database = new PGLite();
            _databases.Add(database);
            return database;
        }

        public void Dispose()
        {
            foreach (var database in _databases)
                database.Dispose();
        }
    }
}
