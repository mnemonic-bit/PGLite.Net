using Microsoft.EntityFrameworkCore.Query.Translations.Operators;

namespace PGLiteNet.SpecificationTests;

public sealed class ArithmeticOperatorTranslationsSpecificationTests(BasicTypesQueryPGLiteFixture fixture)
    : ArithmeticOperatorTranslationsTestBase<BasicTypesQueryPGLiteFixture>(fixture)
{
}

public sealed class BitwiseOperatorTranslationsSpecificationTests(BasicTypesQueryPGLiteFixture fixture)
    : BitwiseOperatorTranslationsTestBase<BasicTypesQueryPGLiteFixture>(fixture)
{
    public override Task Left_shift() => AssertTranslationFailed(() => base.Left_shift());
    public override Task Right_shift() => AssertTranslationFailed(() => base.Right_shift());
}

public sealed class ComparisonOperatorTranslationsSpecificationTests(BasicTypesQueryPGLiteFixture fixture)
    : ComparisonOperatorTranslationsTestBase<BasicTypesQueryPGLiteFixture>(fixture)
{
}

public sealed class LogicalOperatorTranslationsSpecificationTests(BasicTypesQueryPGLiteFixture fixture)
    : LogicalOperatorTranslationsTestBase<BasicTypesQueryPGLiteFixture>(fixture)
{
}

public sealed class MiscellaneousOperatorTranslationsSpecificationTests(BasicTypesQueryPGLiteFixture fixture)
    : MiscellaneousOperatorTranslationsTestBase<BasicTypesQueryPGLiteFixture>(fixture)
{
}
