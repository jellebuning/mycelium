using Mycelium.Worker.Modules.DiskCleanup.Abstractions.Cleaning;
using Mycelium.Worker.Modules.DiskCleanup.UnitTests.FileSystem;

namespace Mycelium.Worker.Modules.DiskCleanup.UnitTests.Cleaning;

public class DirectoryCleanerTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
    private static readonly TimeSpan MinimumAge = TimeSpan.FromHours(24);
    private static readonly DateTime Old = Now - TimeSpan.FromDays(3);
    private static readonly DateTime Recent = Now - TimeSpan.FromHours(1);

    private FakeFileSystem fileSystem = null!;
    private DirectoryCleaner cleaner = null!;

    [SetUp]
    public void SetUp()
    {
        fileSystem = new FakeFileSystem();
        fileSystem.AddDirectory("/tmp", Old);
        cleaner = new DirectoryCleaner(fileSystem);
    }

    [Test]
    public void Clean_DeletesOnlyFilesOlderThanMinimumAge()
    {
        fileSystem.AddFile("/tmp/old.log", 100, Old);
        fileSystem.AddFile("/tmp/recent.log", 50, Recent);

        var result = cleaner.Clean("/tmp", MinimumAge, Now, CancellationToken.None);

        Assert.That(fileSystem.Exists("/tmp/old.log"), Is.False);
        Assert.That(fileSystem.Exists("/tmp/recent.log"), Is.True);
        Assert.That(result.BytesFreed, Is.EqualTo(100));
        Assert.That(result.FilesDeleted, Is.EqualTo(1));
        Assert.That(result.FilesSkipped, Is.Zero);
    }

    [Test]
    public void Clean_FileExactlyAtCutoff_IsDeleted()
    {
        fileSystem.AddFile("/tmp/boundary.log", 10, Now - MinimumAge);

        var result = cleaner.Clean("/tmp", MinimumAge, Now, CancellationToken.None);

        Assert.That(result.FilesDeleted, Is.EqualTo(1));
    }

    [Test]
    public void Clean_NeverDeletesTheTargetDirectoryItself()
    {
        fileSystem.AddFile("/tmp/old.log", 100, Old);

        cleaner.Clean("/tmp", MinimumAge, Now, CancellationToken.None);

        Assert.That(fileSystem.DirectoryExists("/tmp"), Is.True);
    }

    [Test]
    public void Clean_RecursesAndRemovesEmptiedOldSubdirectories()
    {
        fileSystem.AddDirectory("/tmp/cache", Old);
        fileSystem.AddFile("/tmp/cache/a.bin", 30, Old);

        var result = cleaner.Clean("/tmp", MinimumAge, Now, CancellationToken.None);

        Assert.That(fileSystem.Exists("/tmp/cache/a.bin"), Is.False);
        Assert.That(fileSystem.Exists("/tmp/cache"), Is.False);
        Assert.That(result.FilesDeleted, Is.EqualTo(1));
    }

    [Test]
    public void Clean_KeepsSubdirectoriesThatStillContainRecentFiles()
    {
        fileSystem.AddDirectory("/tmp/work", Old);
        fileSystem.AddFile("/tmp/work/old.bin", 30, Old);
        fileSystem.AddFile("/tmp/work/new.bin", 30, Recent);

        cleaner.Clean("/tmp", MinimumAge, Now, CancellationToken.None);

        Assert.That(fileSystem.Exists("/tmp/work/old.bin"), Is.False);
        Assert.That(fileSystem.Exists("/tmp/work/new.bin"), Is.True);
        Assert.That(fileSystem.DirectoryExists("/tmp/work"), Is.True);
    }

    [Test]
    public void Clean_KeepsEmptySubdirectoriesThatAreRecent()
    {
        fileSystem.AddDirectory("/tmp/fresh", Recent);

        cleaner.Clean("/tmp", MinimumAge, Now, CancellationToken.None);

        Assert.That(fileSystem.DirectoryExists("/tmp/fresh"), Is.True);
    }

    [Test]
    public void Clean_DoesNotFollowLinksToDirectoriesOutsideTheTarget()
    {
        fileSystem.AddDirectory("/outside", Old);
        fileSystem.AddFile("/outside/secret.txt", 500, Old);
        fileSystem.AddDirectory("/tmp/link", Old, isLink: true);

        var result = cleaner.Clean("/tmp", MinimumAge, Now, CancellationToken.None);

        Assert.That(fileSystem.Exists("/outside/secret.txt"), Is.True);
        Assert.That(fileSystem.Exists("/tmp/link"), Is.True);
        Assert.That(fileSystem.EnumeratedDirectories, Does.Not.Contain("/outside"));
        Assert.That(fileSystem.EnumeratedDirectories, Does.Not.Contain("/tmp/link"));
        Assert.That(result.FilesSkipped, Is.EqualTo(1));
        Assert.That(result.BytesFreed, Is.Zero);
    }

    [Test]
    public void Clean_LockedFile_IsSkippedAndCountedAndRunContinues()
    {
        fileSystem.AddFile("/tmp/a-locked.log", 100, Old);
        fileSystem.AddFile("/tmp/b-free.log", 40, Old);
        fileSystem.LockedFiles.Add("/tmp/a-locked.log");

        var result = cleaner.Clean("/tmp", MinimumAge, Now, CancellationToken.None);

        Assert.That(fileSystem.Exists("/tmp/a-locked.log"), Is.True);
        Assert.That(fileSystem.Exists("/tmp/b-free.log"), Is.False);
        Assert.That(result.FilesSkipped, Is.EqualTo(1));
        Assert.That(result.FilesDeleted, Is.EqualTo(1));
        Assert.That(result.BytesFreed, Is.EqualTo(40));
    }

    [Test]
    public void Clean_DirectoryThatBecomesALinkAfterItWasListed_IsNotEntered()
    {
        fileSystem.AddDirectory("/tmp/swapped", Old);
        fileSystem.AddFile("/tmp/swapped/old.log", 100, Old);
        fileSystem.LinksOnRecheck.Add("/tmp/swapped");

        var result = cleaner.Clean("/tmp", MinimumAge, Now, CancellationToken.None);

        Assert.That(fileSystem.Exists("/tmp/swapped/old.log"), Is.True);
        Assert.That(fileSystem.EnumeratedDirectories, Does.Not.Contain("/tmp/swapped"));
        Assert.That(result.FilesSkipped, Is.EqualTo(1));
    }

    [Test]
    public void Clean_ProtectedEntries_AreKeptAndCountedAsSkipped()
    {
        var protectedCleaner = new DirectoryCleaner(fileSystem, entry => entry.FullPath.EndsWith(".keep"));
        fileSystem.AddFile("/tmp/a.keep", 10, Old);
        fileSystem.AddFile("/tmp/b.log", 20, Old);

        var result = protectedCleaner.Clean("/tmp", MinimumAge, Now, CancellationToken.None);

        Assert.That(fileSystem.Exists("/tmp/a.keep"), Is.True);
        Assert.That(fileSystem.Exists("/tmp/b.log"), Is.False);
        Assert.That(result.FilesSkipped, Is.EqualTo(1));
        Assert.That(result.FilesDeleted, Is.EqualTo(1));
    }

    [Test]
    public void Clean_TargetThatIsALink_IsNotCleanedAndReportsAnError()
    {
        fileSystem.AddDirectory("/linked", Old, isLink: true);
        fileSystem.AddFile("/linked/old.log", 100, Old);

        var result = cleaner.Clean("/linked", MinimumAge, Now, CancellationToken.None);

        Assert.That(fileSystem.Exists("/linked/old.log"), Is.True);
        Assert.That(result.Errors, Has.Count.EqualTo(1));
    }

    [Test]
    public void Clean_MissingTarget_ReturnsEmptyResult()
    {
        var result = cleaner.Clean("/does-not-exist", MinimumAge, Now, CancellationToken.None);

        Assert.That(result.FilesDeleted, Is.Zero);
        Assert.That(result.Errors, Is.Empty);
    }

    [Test]
    public void Clean_UnreadableSubdirectory_ReportsErrorAndContinues()
    {
        fileSystem.AddDirectory("/tmp/denied", Old);
        fileSystem.DeniedDirectories.Add("/tmp/denied");
        fileSystem.AddFile("/tmp/old.log", 10, Old);

        var result = cleaner.Clean("/tmp", MinimumAge, Now, CancellationToken.None);

        Assert.That(result.Errors, Has.Count.EqualTo(1));
        Assert.That(fileSystem.DirectoryExists("/tmp/denied"), Is.True);
        Assert.That(result.FilesDeleted, Is.EqualTo(1));
    }

    [Test]
    public void Clean_Cancelled_Throws()
    {
        fileSystem.AddFile("/tmp/old.log", 10, Old);
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Assert.Throws<OperationCanceledException>(() => cleaner.Clean("/tmp", MinimumAge, Now, cts.Token));
    }

    [Test]
    public void Measure_SumsFilesRecursivelyAndSkipsLinks()
    {
        fileSystem.AddFile("/tmp/a.bin", 100, Old);
        fileSystem.AddDirectory("/tmp/sub", Old);
        fileSystem.AddFile("/tmp/sub/b.bin", 200, Old);
        fileSystem.AddDirectory("/tmp/link", Old, isLink: true);
        fileSystem.AddFile("/tmp/link/c.bin", 999, Old);

        var total = cleaner.Measure("/tmp", CancellationToken.None);

        Assert.That(total, Is.EqualTo(300));
    }
}
