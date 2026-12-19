using AwesomeAssertions;
using PGLiteNet.Protocol;

namespace PGLiteNet.Tests;

public sealed class StorageTests : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("pglite-storage-tests-");

    [Fact]
    public void DiskReopensDatabaseWithoutAnExplicitSave()
    {
        var storage = PGLiteStorage.Disk(Path.Combine(_directory.FullName, "database"));
        using (var db = new PGLite(storage))
        {
            db.Query("CREATE TABLE items (id int PRIMARY KEY); INSERT INTO items VALUES (1)");
            db.Query("SELECT pg_switch_wal()");
            using var concurrent = new PGLite(storage);
            Action start = concurrent.LoadWasm;
            start.Should().Throw<IOException>();
            db.Query("BEGIN; INSERT INTO items VALUES (2)");
        }

        using var reopened = new PGLite(storage);
        reopened.Query("SELECT id FROM items").Rows.Should().ContainSingle().Which.Should().Equal("1");
    }

    [Theory]
    [InlineData("DATABASE template1")]
    [InlineData("ROLE postgres")]
    public void DiskPreservesConfiguredSearchPath(string scope)
    {
        var storage = PGLiteStorage.Disk(Path.Combine(_directory.FullName, "database"));
        using (var db = new PGLite(storage))
        {
            db.Query("CREATE SCHEMA custom; CREATE TABLE custom.items (id int); INSERT INTO custom.items VALUES (1)");
            db.Query($"ALTER {scope} SET search_path TO custom");
        }

        using var reopened = new PGLite(storage);
        reopened.Query("SHOW search_path").Rows.Should().ContainSingle().Which.Should().Equal("custom");
        reopened.Query("SELECT id FROM items").Rows.Should().ContainSingle().Which.Should().Equal("1");
    }

    [Fact]
    public void HybridLoadsOnlyTheLastExplicitSave()
    {
        var path = Path.Combine(_directory.FullName, "database.tar.gz");
        var storage = PGLiteStorage.Hybrid(path);
        using (var db = new PGLite(storage))
        {
            db.Query("CREATE TABLE items (id int PRIMARY KEY); INSERT INTO items VALUES (1)");
            File.Exists(path).Should().BeFalse();
            db.SaveToDisk();
            db.Query("INSERT INTO items VALUES (2)");
        }

        using var reopened = new PGLite(storage);
        reopened.Query("SELECT id FROM items").Rows.Should().ContainSingle().Which.Should().Equal("1");
    }

    [Fact]
    public void HybridRefusesToSaveOpenAndFailedTransactions()
    {
        var path = Path.Combine(_directory.FullName, "database.tar.gz");
        var storage = PGLiteStorage.Hybrid(path);
        using var db = new PGLite(storage);
        db.Query("CREATE TABLE items (id int PRIMARY KEY); INSERT INTO items VALUES (1)");
        db.SaveToDisk();
        var original = File.ReadAllBytes(path);
        db.Query("BEGIN; INSERT INTO items VALUES (2)");

        Action save = db.SaveToDisk;
        save.Should().Throw<InvalidOperationException>();
        db.Query("SELECT id FROM items ORDER BY id").Rows.Select(row => row[0]).Should().Equal("1", "2");

        Action fail = () => db.Query("INSERT INTO items VALUES (2)");
        fail.Should().Throw<PGLiteException>();
        save.Should().Throw<InvalidOperationException>();
        File.ReadAllBytes(path).Should().Equal(original);

        db.Query("ROLLBACK");
        db.SaveToDisk();
        using var reopened = new PGLite(storage);
        reopened.Query("SELECT id FROM items").Rows.Should().ContainSingle().Which.Should().Equal("1");
    }

    [Fact]
    public void HybridReplacesRatherThanOverwritingAnOpenArchive()
    {
        var path = Path.Combine(_directory.FullName, "database.tar.gz");
        var storage = PGLiteStorage.Hybrid(path);
        using var db = new PGLite(storage);
        db.Query("CREATE TABLE items (id int); INSERT INTO items VALUES (1)");
        db.SaveToDisk();
        var original = File.ReadAllBytes(path);
        using var previous = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);

        db.Query("INSERT INTO items VALUES (2)");
        db.SaveToDisk();

        using var contents = new MemoryStream();
        previous.CopyTo(contents);
        contents.ToArray().Should().Equal(original);
        _directory.GetFiles().Select(file => file.Name).Should().Equal("database.tar.gz");
        using var reopened = new PGLite(storage);
        reopened.Query("SELECT id FROM items ORDER BY id").Rows.Select(row => row[0]).Should().Equal("1", "2");
    }

    public void Dispose() => _directory.Delete(recursive: true);
}
