using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class NotificationEntitiesSpecificationTests(
    NotificationEntitiesSpecificationTests.NotificationEntitiesPGLiteFixture fixture)
    : NotificationEntitiesTestBase<NotificationEntitiesSpecificationTests.NotificationEntitiesPGLiteFixture>(fixture)
{
    public sealed class NotificationEntitiesPGLiteFixture : NotificationEntitiesFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;
    }
}
