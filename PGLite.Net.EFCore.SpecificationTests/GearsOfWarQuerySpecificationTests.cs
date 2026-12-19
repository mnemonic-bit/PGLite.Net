/*
Copyright (c) 2002-2021, Npgsql

Permission to use, copy, modify, and distribute this software and its
documentation for any purpose, without fee, and without a written agreement
is hereby granted, provided that the above copyright notice and this
paragraph and the following two paragraphs appear in all copies.

IN NO EVENT SHALL NPGSQL BE LIABLE TO ANY PARTY FOR DIRECT, INDIRECT,
SPECIAL, INCIDENTAL, OR CONSEQUENTIAL DAMAGES, INCLUDING LOST PROFITS,
ARISING OUT OF THE USE OF THIS SOFTWARE AND ITS DOCUMENTATION, EVEN IF
Npgsql HAS BEEN ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.

NPGSQL SPECIFICALLY DISCLAIMS ANY WARRANTIES, INCLUDING, BUT NOT LIMITED
TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR
PURPOSE. THE SOFTWARE PROVIDED HEREUNDER IS ON AN "AS IS" BASIS, AND Npgsql
HAS NO OBLIGATIONS TO PROVIDE MAINTENANCE, SUPPORT, UPDATES, ENHANCEMENTS,
OR MODIFICATIONS.
*/

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.TestModels.GearsOfWarModel;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class GearsOfWarQuerySpecificationTests(GearsOfWarQuerySpecificationTests.PGLiteFixture fixture)
    : GearsOfWarQueryRelationalTestBase<GearsOfWarQuerySpecificationTests.PGLiteFixture>(fixture)
{
    public override Task Select_datetimeoffset_comparison_in_projection(bool async) =>
        AssertQueryScalar(async, ss => ss.Set<Mission>().Select(mission => mission.Timeline > DateTimeOffset.UtcNow));

    public override Task DateTimeOffsetNow_minus_timespan(bool async) =>
        Assert.ThrowsAsync<InvalidOperationException>(() => base.DateTimeOffsetNow_minus_timespan(async));

    public override Task DateTimeOffset_Contains_Less_than_Greater_than(bool async) =>
        GearsOfWarPGLiteData.AssertTimelineRange(query => AssertQuery(async, query));

    [DeferredSpecification(GearsOfWarPGLiteData.TupleProjection)]
    public override Task Select_null_propagation_negative4(bool async) =>
        base.Select_null_propagation_negative4(async);

    public sealed class PGLiteFixture : GearsOfWarQueryRelationalFixture
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        public override ISetSource GetExpectedData() => GearsOfWarPGLiteData.ExpectedData;

        protected override Task SeedAsync(GearsOfWarContext context) => GearsOfWarPGLiteData.SeedAsync(context);

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
            base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));

        protected override IServiceCollection AddServices(IServiceCollection services) =>
            GearsOfWarPGLiteData.UseLinqNullOrdering(base.AddServices(services));

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);
            GearsOfWarPGLiteData.ConfigureModel(modelBuilder);
        }
    }
}

public sealed class TPCGearsOfWarQuerySpecificationTests(TPCGearsOfWarQuerySpecificationTests.PGLiteFixture fixture)
    : TPCGearsOfWarQueryRelationalTestBase<TPCGearsOfWarQuerySpecificationTests.PGLiteFixture>(fixture)
{
    public override Task Select_datetimeoffset_comparison_in_projection(bool async) =>
        AssertQueryScalar(async, ss => ss.Set<Mission>().Select(mission => mission.Timeline > DateTimeOffset.UtcNow));

    public override Task DateTimeOffsetNow_minus_timespan(bool async) =>
        Assert.ThrowsAsync<InvalidOperationException>(() => base.DateTimeOffsetNow_minus_timespan(async));

    public override Task DateTimeOffset_Contains_Less_than_Greater_than(bool async) =>
        GearsOfWarPGLiteData.AssertTimelineRange(query => AssertQuery(async, query));

    [DeferredSpecification(GearsOfWarPGLiteData.TupleProjection)]
    public override Task Select_null_propagation_negative4(bool async) =>
        base.Select_null_propagation_negative4(async);

    public sealed class PGLiteFixture : TPCGearsOfWarQueryRelationalFixture
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        public override ISetSource GetExpectedData() => GearsOfWarPGLiteData.ExpectedData;

        protected override Task SeedAsync(GearsOfWarContext context) => GearsOfWarPGLiteData.SeedAsync(context);

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
            base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));

        protected override IServiceCollection AddServices(IServiceCollection services) =>
            GearsOfWarPGLiteData.UseLinqNullOrdering(base.AddServices(services));

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);
            GearsOfWarPGLiteData.ConfigureModel(modelBuilder);
        }
    }
}

public sealed class TPTGearsOfWarQuerySpecificationTests(TPTGearsOfWarQuerySpecificationTests.PGLiteFixture fixture)
    : TPTGearsOfWarQueryRelationalTestBase<TPTGearsOfWarQuerySpecificationTests.PGLiteFixture>(fixture)
{
    public override Task Select_datetimeoffset_comparison_in_projection(bool async) =>
        AssertQueryScalar(async, ss => ss.Set<Mission>().Select(mission => mission.Timeline > DateTimeOffset.UtcNow));

    public override Task DateTimeOffsetNow_minus_timespan(bool async) =>
        Assert.ThrowsAsync<InvalidOperationException>(() => base.DateTimeOffsetNow_minus_timespan(async));

    public override Task DateTimeOffset_Contains_Less_than_Greater_than(bool async) =>
        GearsOfWarPGLiteData.AssertTimelineRange(query => AssertQuery(async, query));

    [DeferredSpecification(GearsOfWarPGLiteData.TupleProjection)]
    public override Task Select_null_propagation_negative4(bool async) =>
        base.Select_null_propagation_negative4(async);

    public sealed class PGLiteFixture : TPTGearsOfWarQueryRelationalFixture
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

        public override ISetSource GetExpectedData() => GearsOfWarPGLiteData.ExpectedData;

        protected override Task SeedAsync(GearsOfWarContext context) => GearsOfWarPGLiteData.SeedAsync(context);

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
            base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));

        protected override IServiceCollection AddServices(IServiceCollection services) =>
            GearsOfWarPGLiteData.UseLinqNullOrdering(base.AddServices(services));

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);
            GearsOfWarPGLiteData.ConfigureModel(modelBuilder);
        }
    }
}

public sealed class GearsOfWarFromSqlQuerySpecificationTests(GearsOfWarQuerySpecificationTests.PGLiteFixture fixture)
    : GearsOfWarFromSqlQueryTestBase<GearsOfWarQuerySpecificationTests.PGLiteFixture>(fixture)
{
    protected override void ClearLog() => Fixture.TestSqlLoggerFactory.Clear();
}

internal static class GearsOfWarPGLiteData
{
    internal const string TupleProjection = "Npgsql requires record-to-tuple mapping to read a PostgreSQL record as System.Tuple; the PGLite data source does not configure it.";

    public static GearsOfWarData ExpectedData { get; } = CreateExpectedData();

    public static IServiceCollection UseLinqNullOrdering(IServiceCollection services) =>
        services.Replace(ServiceDescriptor.Singleton<IQuerySqlGeneratorFactory, LinqNullOrderingSqlGeneratorFactory>());

    public static Task AssertTimelineRange(Func<Func<ISetSource, IQueryable<Mission>>, Task> assertQuery)
    {
        var timeline = new DateTimeOffset(TruncateToMicrosecond(599898024001234567), TimeSpan.Zero);
        var start = timeline.AddDays(-1);
        var end = timeline.AddDays(1);
        var dates = new[] { timeline };

        return assertQuery(source => source.Set<Mission>()
            .Where(m => start <= m.Timeline.Date && m.Timeline < end && dates.Contains(m.Timeline)));
    }

    private static GearsOfWarData CreateExpectedData()
    {
        var data = GearsOfWarData.Instance;
        NormalizeMissions(data.Missions);
        return data;
    }

    public static void ConfigureModel(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CogTag>().Property(c => c.IssueDate).HasColumnType("timestamp without time zone");
        modelBuilder.Entity<City>().Property(c => c.Location).HasColumnType("varchar(100)");
    }

    private static void NormalizeMissions(IEnumerable<Mission> missions)
    {
        foreach (var mission in missions)
        {
            mission.Timeline = new DateTimeOffset(TruncateToMicrosecond(mission.Timeline.Ticks), TimeSpan.Zero);
            mission.Duration = new TimeSpan(TruncateToMicrosecond(mission.Duration.Ticks));
        }
    }

    private static long TruncateToMicrosecond(long ticks) => ticks - ticks % TimeSpan.TicksPerMicrosecond;


    public static async Task SeedAsync(GearsOfWarContext context)
    {
        var squads = GearsOfWarData.CreateSquads();
        var missions = GearsOfWarData.CreateMissions();
        var squadMissions = GearsOfWarData.CreateSquadMissions();
        var cities = GearsOfWarData.CreateCities();
        var weapons = GearsOfWarData.CreateWeapons();
        var tags = GearsOfWarData.CreateTags();
        var gears = GearsOfWarData.CreateGears();
        var locustLeaders = GearsOfWarData.CreateLocustLeaders();
        var factions = GearsOfWarData.CreateFactions();
        var locustHighCommands = GearsOfWarData.CreateHighCommands();

        NormalizeMissions(missions);

        GearsOfWarData.WireUp(
            squads, missions, squadMissions, cities, weapons, tags, gears, locustLeaders, factions, locustHighCommands);

        context.Squads.AddRange(squads);
        context.Missions.AddRange(missions);
        context.SquadMissions.AddRange(squadMissions);
        context.Cities.AddRange(cities);
        context.Weapons.AddRange(weapons);
        context.Tags.AddRange(tags);
        context.Gears.AddRange(gears);
        context.LocustLeaders.AddRange(locustLeaders);
        context.Factions.AddRange(factions);
        context.LocustHighCommands.AddRange(locustHighCommands);
        await context.SaveChangesAsync();

        GearsOfWarData.WireUp2(locustLeaders, factions);

        await context.SaveChangesAsync();
    }
}
