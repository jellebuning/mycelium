using Mycelium.Worker.Modules.DiskCleanup.Abstractions.FileSystem;
using Mycelium.Worker.Modules.DiskCleanup.Abstractions.Cleaning;

namespace Mycelium.Worker.Modules.DiskCleanup.UnitTests.FileSystem;

public class PhysicalFileSystemTests
{
    private string root = null!;

    [SetUp]
    public void SetUp()
    {
        root = Path.Combine(Path.GetTempPath(), "mycelium-cleanup-" + Guid.NewGuid());
        Directory.CreateDirectory(root);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(root))
        {
            Directory.Delete(root, true);
        }
    }

    [Test]
    public void Clean_LinkToDirectoryOutsideTarget_NeverDeletesTheLinkedFiles()
    {
        var target = Directory.CreateDirectory(Path.Combine(root, "target")).FullName;
        var outside = Directory.CreateDirectory(Path.Combine(root, "outside")).FullName;
        var secret = Path.Combine(outside, "secret.txt");
        File.WriteAllText(secret, "keep me");
        File.SetLastWriteTimeUtc(secret, DateTime.UtcNow.AddDays(-30));

        var oldFile = Path.Combine(target, "old.tmp");
        File.WriteAllText(oldFile, "delete me");
        File.SetLastWriteTimeUtc(oldFile, DateTime.UtcNow.AddDays(-30));

        var link = Path.Combine(target, "link");
        try
        {
            Directory.CreateSymbolicLink(link, outside);
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            Assert.Ignore("Creating symbolic links is not permitted in this environment");
        }

        var result = new DirectoryCleaner(new PhysicalFileSystem())
            .Clean(target, TimeSpan.FromHours(24), DateTime.UtcNow, CancellationToken.None);

        Assert.That(File.Exists(secret), Is.True);
        Assert.That(File.Exists(oldFile), Is.False);
        Assert.That(Directory.Exists(target), Is.True);
        Assert.That(new DirectoryInfo(link).LinkTarget, Is.Not.Null);
        Assert.That(result.FilesSkipped, Is.EqualTo(1));
        Assert.That(result.FilesDeleted, Is.EqualTo(1));
    }

    [Test]
    public void IsLink_RegularDirectory_ReturnsFalse()
    {
        Assert.That(new PhysicalFileSystem().IsLink(root), Is.False);
    }
}
