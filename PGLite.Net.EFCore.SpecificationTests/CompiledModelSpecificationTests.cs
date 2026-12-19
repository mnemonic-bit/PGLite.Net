using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Scaffolding;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class CompiledModelSpecificationTests() : CompiledModelRelationalTestBase(null!)
{
    private const string NonDefaultElementMapping = "Npgsql cannot generate compiled mappings for non-default PostgreSQL array element types (npgsql/efcore.pg#3366).";
    private const string RelationalAnnotations = "The compiled Npgsql relational model adds a value-generation annotation absent from the upstream expected column metadata.";

    [DeferredSpecification(NonDefaultElementMapping)]
#pragma warning disable xUnit1024
    public override Task BigModel() => base.BigModel();
#pragma warning restore xUnit1024

    [DeferredSpecification(NonDefaultElementMapping)]
    public override Task BigModel_with_JSON_columns() => base.BigModel_with_JSON_columns();

    [DeferredSpecification(RelationalAnnotations)]
    public override Task CheckConstraints() => base.CheckConstraints();

    [DeferredSpecification(RelationalAnnotations)]
    public override Task Triggers() => base.Triggers();

    [DeferredSpecification("Npgsql generates statement-bodied lambdas for collection converters, which cannot compile as expression trees (CS0834).")]
    public override Task ComplexTypes() => base.ComplexTypes();

    [DeferredSpecification("The upstream model configures stored-procedure result columns; PostgreSQL CALL supports output parameters instead.")]
    public override Task Tpc_Sprocs() => base.Tpc_Sprocs();

    [DeferredSpecification("The upstream fixture writes unspecified DateTimes through Npgsql's default timestamptz mapping, which requires UTC.")]
    public override Task No_NativeAOT() => base.No_NativeAOT();

    [DeferredSpecification("The compiled-model insert references a table the embedded fixture has not created (PostgreSQL 42P01).")]
    public override Task SimpleModel() => base.SimpleModel();

    protected override TestHelpers TestHelpers => PGLiteTestHelpers.Instance;

    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    protected override BuildSource AddReferences(BuildSource build, [CallerFilePath] string filePath = "")
    {
        base.AddReferences(build, filePath);
        build.References.Add(BuildReference.ByName("Npgsql.EntityFrameworkCore.PostgreSQL"));
        build.References.Add(BuildReference.ByName("Npgsql"));
        return build;
    }
}
