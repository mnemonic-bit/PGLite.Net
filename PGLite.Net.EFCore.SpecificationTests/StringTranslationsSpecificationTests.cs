using Microsoft.EntityFrameworkCore.Query.Translations;
using Xunit;

namespace PGLiteNet.SpecificationTests;

public sealed class StringTranslationsSpecificationTests(BasicTypesQueryPGLiteFixture fixture)
    : StringTranslationsRelationalTestBase<BasicTypesQueryPGLiteFixture>(fixture)
{
    public override Task IndexOf_Char() => Assert.ThrowsAsync<InvalidCastException>(() => base.IndexOf_Char());

    public override Task IndexOf_with_constant_starting_position() => AssertTranslationFailed(() => base.IndexOf_with_constant_starting_position());
    public override Task IndexOf_with_constant_starting_position_char() => AssertTranslationFailed(() => base.IndexOf_with_constant_starting_position_char());
    public override Task IndexOf_with_parameter_starting_position() => AssertTranslationFailed(() => base.IndexOf_with_parameter_starting_position());
    public override Task IndexOf_with_parameter_starting_position_char() => AssertTranslationFailed(() => base.IndexOf_with_parameter_starting_position_char());
    public override Task Replace_Char() => AssertTranslationFailed(() => base.Replace_Char());
    public override Task StartsWith_Literal_Char() => AssertTranslationFailed(() => base.StartsWith_Literal_Char());
    public override Task StartsWith_Parameter_Char() => AssertTranslationFailed(() => base.StartsWith_Parameter_Char());
    public override Task EndsWith_Literal_Char() => AssertTranslationFailed(() => base.EndsWith_Literal_Char());
    public override Task EndsWith_Parameter_Char() => AssertTranslationFailed(() => base.EndsWith_Parameter_Char());
    public override Task Contains_Literal_Char() => AssertTranslationFailed(() => base.Contains_Literal_Char());
}
