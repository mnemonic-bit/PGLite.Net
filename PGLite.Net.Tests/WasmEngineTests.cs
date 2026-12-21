using AwesomeAssertions;
using PGLiteNet.Binding;

namespace PGLiteNet.Tests;

public class WasmEngineTests
{
    [Theory]
    [InlineData(null, "pglite.wasm")]
    [InlineData("pglite.wasm", "pglite.wasm")]
    [InlineData("pglite.data", "pglite.data")]
    [InlineData("pglite.data.manifest.json", "pglite.data.manifest.json")]
    public void MissingWasmAssetsTellUserToInstallAnEngine(string? missingAsset, string expectedAsset)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            if (missingAsset is not null)
            {
                foreach (var asset in new[] { "pglite.wasm", "pglite.data", "pglite.data.manifest.json" })
                {
                    if (asset != missingAsset)
                        File.WriteAllText(Path.Combine(directory.FullName, asset), "");
                }
            }

            var loadEngine = () => new PgLiteWasmBinding(directory.FullName, PGLiteStorage.Temporary);
            var error = loadEngine.Should().ThrowExactly<FileNotFoundException>().Which;
            error.FileName.Should().Be(Path.Combine(directory.FullName, expectedAsset));
            error.Message.Should().Contain("Install a PGLite.Net.Engine.Postgres<Major> NuGet package")
                .And.Contain("PGLite.Net.Engine.Postgres17");
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
