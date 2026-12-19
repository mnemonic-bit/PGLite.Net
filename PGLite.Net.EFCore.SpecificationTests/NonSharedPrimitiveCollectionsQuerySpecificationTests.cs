using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class NonSharedPrimitiveCollectionsQuerySpecificationTests()
    : NonSharedPrimitiveCollectionsQueryRelationalTestBase(null!)
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    protected override DbContextOptionsBuilder SetParameterizedCollectionMode(
        DbContextOptionsBuilder optionsBuilder, ParameterTranslationMode parameterizedCollectionMode)
    {
        new NpgsqlDbContextOptionsBuilder(optionsBuilder).UseParameterizedCollectionMode(parameterizedCollectionMode);
        return optionsBuilder;
    }

    public override Task Array_of_DateTime() =>
        TestTimestampArray(new DateTime(2023, 1, 1, 12, 30, 0), new DateTime(2023, 1, 2, 12, 30, 0));

    public override Task Array_of_DateTime_with_milliseconds() =>
        TestTimestampArray(new DateTime(2023, 1, 1, 12, 30, 0, 123), new DateTime(2023, 1, 1, 12, 30, 0, 124));

    public override Task Array_of_DateTime_with_microseconds() =>
        TestTimestampArray(new DateTime(2023, 1, 1, 12, 30, 0, 123, 456), new DateTime(2023, 1, 1, 12, 30, 0, 123, 457));

    private Task TestTimestampArray(DateTime first, DateTime second) =>
        TestArray(first, second, model => model.Entity<TestEntity>()
            .Property<DateTime[]>("SomeArray")
            .HasColumnType("timestamp without time zone[]"));

    public override Task Array_of_DateTimeOffset() =>
        TestArray(
            new DateTimeOffset(2023, 1, 1, 12, 30, 0, TimeSpan.Zero),
            new DateTimeOffset(2023, 1, 2, 12, 30, 0, TimeSpan.Zero));

    public override async Task Multidimensional_array_is_not_supported()
    {
        var factory = await InitializeAsync<TestContext>(
            model => model.Entity<TestEntity>().Property<int[,]>("MultidimensionalArray"),
            seed: async context =>
            {
                var entry = context.Add(new TestEntity { Id = 1 });
                entry.Property<int[,]>("MultidimensionalArray").CurrentValue = new[,] { { 1, 2 }, { 3, 4 } };
                await context.SaveChangesAsync();
            });

        await using var context = factory.CreateContext();
        var arrays = new[] { new[,] { { 1, 2 }, { 3, 4 } }, new[,] { { 1, 2 }, { 3, 5 } } };
        await Assert.ThrowsAsync<InvalidOperationException>(() => context.Set<TestEntity>()
            .Where(entity => arrays.Contains(EF.Property<int[,]>(entity, "MultidimensionalArray")))
            .ToArrayAsync());
    }
}
