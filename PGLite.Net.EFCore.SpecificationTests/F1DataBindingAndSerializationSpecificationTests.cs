using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.EntityFrameworkCore.TestModels.ConcurrencyModel;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class DataBindingSpecificationTests(F1BytesPGLiteFixture fixture)
    : DataBindingTestBase<F1BytesPGLiteFixture>(fixture);

public sealed class SerializationSpecificationTests(F1BytesPGLiteFixture fixture)
    : SerializationTestBase<F1BytesPGLiteFixture>(fixture);

public sealed class F1BytesPGLiteFixture : F1RelationalFixture<byte[]>
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    public override TestHelpers TestHelpers => PGLiteTestHelpers.Instance;

    protected override void BuildModelExternal(ModelBuilder modelBuilder)
    {
        base.BuildModelExternal(modelBuilder);

        ConfigureVersion(modelBuilder.Entity<Chassis>().Property<byte[]>("Version"));
        ConfigureVersion(modelBuilder.Entity<Driver>().Property<byte[]>("Version"));
        ConfigureVersion(modelBuilder.Entity<Team>().Property<byte[]>("Version"));
        ConfigureVersion(modelBuilder.Entity<Sponsor>().Property<byte[]>("Version"));
        modelBuilder.Entity<TitleSponsor>()
            .OwnsOne(e => e.Details, details => ConfigureVersion(details.Property<byte[]>("Version")));
    }

    private static void ConfigureVersion(PropertyBuilder<byte[]> property) =>
        property.HasConversion<BytesToUIntConverter>(new ArrayStructuralComparer<byte>());

    private sealed class BytesToUIntConverter() : ValueConverter<byte[], uint>(
        bytes => BitConverter.ToUInt32(bytes),
        value => BitConverter.GetBytes(value));
}
