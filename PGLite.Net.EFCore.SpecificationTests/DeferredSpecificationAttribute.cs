using Microsoft.EntityFrameworkCore.TestUtilities.Xunit;

namespace PGLiteNet.SpecificationTests;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true)]
internal sealed class DeferredSpecificationAttribute(string reason) : Attribute, ITestCondition
{
    public ValueTask<bool> IsMetAsync() =>
        ValueTask.FromResult(Environment.GetEnvironmentVariable("PGLITE_RUN_DEFERRED_EF_SPECS") == "1");

    public string SkipReason => reason;
}
