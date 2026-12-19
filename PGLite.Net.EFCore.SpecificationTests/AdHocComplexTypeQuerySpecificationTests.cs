using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace PGLiteNet.SpecificationTests;

public sealed class AdHocComplexTypeQuerySpecificationTests() : AdHocComplexTypeQueryRelationalTestBase(null!)
{
    protected override ITestStoreFactory TestStoreFactory => PGLiteTestStoreFactory.Instance;

    [DeferredSpecification("The upstream model specifies the SQL Server datetime column type.")]
    public override Task Complex_type_equality_with_non_default_type_mapping() =>
        base.Complex_type_equality_with_non_default_type_mapping();
}
