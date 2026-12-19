using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestModels.ManyToManyModel;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Fields = Microsoft.EntityFrameworkCore.TestModels.ManyToManyFieldsModel;

namespace PGLiteNet.SpecificationTests;

public sealed class ManyToManyFieldsLoadSpecificationTests(ManyToManyFieldsLoadSpecificationTests.ManyToManyFieldsLoadPGLiteFixture fixture)
    : ManyToManyFieldsLoadTestBase<ManyToManyFieldsLoadSpecificationTests.ManyToManyFieldsLoadPGLiteFixture>(fixture)
{
    public sealed class ManyToManyFieldsLoadPGLiteFixture : ManyToManyFieldsLoadFixtureBase, ITestSqlLoggerFactory
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
        public TestSqlLoggerFactory TestSqlLoggerFactory => (TestSqlLoggerFactory)ListLoggerFactory;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
            base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
            configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp without time zone");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);
            modelBuilder.Entity<Fields.JoinOneSelfPayload>().Property(e => e.Payload)
                .HasDefaultValueSql("NOW() AT TIME ZONE 'UTC'");
            modelBuilder.Entity<Fields.JoinOneToThreePayloadFull>().Property(e => e.Payload).HasDefaultValue("Generated");
            modelBuilder.SharedTypeEntity<Dictionary<string, object>>("JoinOneToThreePayloadFullShared")
                .IndexerProperty<string>("Payload").HasDefaultValue("Generated");
        }
    }
}

public sealed class ManyToManyLoadSpecificationTests(ManyToManyLoadSpecificationTests.ManyToManyLoadPGLiteFixture fixture)
    : ManyToManyLoadTestBase<ManyToManyLoadSpecificationTests.ManyToManyLoadPGLiteFixture>(fixture)
{
    public sealed class ManyToManyLoadPGLiteFixture : ManyToManyLoadFixtureBase, ITestSqlLoggerFactory
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
        public TestSqlLoggerFactory TestSqlLoggerFactory => (TestSqlLoggerFactory)ListLoggerFactory;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder) =>
            base.AddOptions(builder).UseNpgsql(options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
            configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp without time zone");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);
            modelBuilder.Entity<JoinOneSelfPayload>().Property(e => e.Payload)
                .HasDefaultValueSql("NOW() AT TIME ZONE 'UTC'");
            modelBuilder.Entity<JoinOneToThreePayloadFull>().Property(e => e.Payload).HasDefaultValue("Generated");
            modelBuilder.SharedTypeEntity<Dictionary<string, object>>("JoinOneToThreePayloadFullShared")
                .IndexerProperty<string>("Payload").HasDefaultValue("Generated");
            modelBuilder.Entity<UnidirectionalJoinOneSelfPayload>().Property(e => e.Payload)
                .HasDefaultValueSql("NOW() AT TIME ZONE 'UTC'");
            modelBuilder.Entity<UnidirectionalEntityCompositeKey>().Property(e => e.Key3)
                .HasDefaultValueSql("NOW() AT TIME ZONE 'UTC'");
        }
    }
}

public sealed class ManyToManyTrackingSpecificationTests(ManyToManyTrackingSpecificationTests.ManyToManyTrackingPGLiteFixture fixture)
    : ManyToManyTrackingRelationalTestBase<ManyToManyTrackingSpecificationTests.ManyToManyTrackingPGLiteFixture>(fixture)
{
    public sealed class ManyToManyTrackingPGLiteFixture : ManyToManyTrackingRelationalFixture, ITestSqlLoggerFactory
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.SharedConnection;
        public TestSqlLoggerFactory TestSqlLoggerFactory => (TestSqlLoggerFactory)ListLoggerFactory;

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
            configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp without time zone");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);
            modelBuilder.Entity<JoinOneSelfPayload>().Property(e => e.Payload)
                .HasDefaultValueSql("NOW() AT TIME ZONE 'UTC'");
            modelBuilder.Entity<JoinOneToThreePayloadFull>().Property(e => e.Payload).HasDefaultValue("Generated");
            modelBuilder.SharedTypeEntity<Dictionary<string, object>>("JoinOneToThreePayloadFullShared")
                .IndexerProperty<string>("Payload").HasDefaultValue("Generated");
            modelBuilder.Entity<UnidirectionalJoinOneSelfPayload>().Property(e => e.Payload)
                .HasDefaultValueSql("NOW() AT TIME ZONE 'UTC'");
            modelBuilder.Entity<UnidirectionalJoinOneToThreePayloadFull>().Property(e => e.Payload).HasDefaultValue("Generated");
            modelBuilder.SharedTypeEntity<Dictionary<string, object>>("UnidirectionalJoinOneToThreePayloadFullShared")
                .IndexerProperty<string>("Payload").HasDefaultValue("Generated");
        }
    }
}
