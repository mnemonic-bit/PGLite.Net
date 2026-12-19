using Microsoft.EntityFrameworkCore.Query.Translations;

namespace PGLiteNet.SpecificationTests;

public sealed class ByteArrayTranslationsSpecificationTests(BasicTypesQueryPGLiteFixture fixture)
    : ByteArrayTranslationsTestBase<BasicTypesQueryPGLiteFixture>(fixture)
{
}

public sealed class EnumTranslationsSpecificationTests(BasicTypesQueryPGLiteFixture fixture)
    : EnumTranslationsTestBase<BasicTypesQueryPGLiteFixture>(fixture)
{
}

public sealed class GuidTranslationsSpecificationTests(BasicTypesQueryPGLiteFixture fixture)
    : GuidTranslationsTestBase<BasicTypesQueryPGLiteFixture>(fixture)
{
}

public sealed class MathTranslationsSpecificationTests(BasicTypesQueryPGLiteFixture fixture)
    : MathTranslationsTestBase<BasicTypesQueryPGLiteFixture>(fixture)
{
    public override Task Round_with_digits_double() => AssertTranslationFailed(() => base.Round_with_digits_double());
    public override Task Round_with_digits_float() => AssertTranslationFailed(() => base.Round_with_digits_float());
    public override Task Log_with_newBase() => AssertTranslationFailed(() => base.Log_with_newBase());
    public override Task Log_with_newBase_float() => AssertTranslationFailed(() => base.Log_with_newBase_float());
    public override Task Log2() => AssertTranslationFailed(() => base.Log2());
    public override Task Acosh() => AssertTranslationFailed(() => base.Acosh());
    public override Task Asinh() => AssertTranslationFailed(() => base.Asinh());
    public override Task Atanh() => AssertTranslationFailed(() => base.Atanh());
    public override Task Cosh() => AssertTranslationFailed(() => base.Cosh());
    public override Task Sinh() => AssertTranslationFailed(() => base.Sinh());
    public override Task Tanh() => AssertTranslationFailed(() => base.Tanh());
}
