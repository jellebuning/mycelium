using Mycelium.Contracts.DeviceMessages;
using Mycelium.WorkerService.Core.DiskCleanup;
using Mycelium.WorkerService.Core.DiskCleanup.Models;
using Mycelium.WorkerService.Core.Windows.DiskCleanup;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.WorkerService.Core.Windows.UnitTests.DiskCleanup;

public class WindowsDiskCleanerTests
{
    private const string WindowsDirectory = "windows";
    private const string UsersDirectory = "users";
    private static readonly DiskCleanupMessage Message = new(TimeSpan.FromHours(24), TimeSpan.FromDays(7));

    private IFileSystem fileSystem = null!;
    private WindowsDiskCleaner cleaner = null!;

    [SetUp]
    public void SetUp()
    {
        fileSystem = Substitute.For<IFileSystem>();
        fileSystem.DirectoryExists(Arg.Any<string>()).Returns(true);
        fileSystem.GetEntries(Arg.Any<string>()).Returns([]);
        cleaner = new WindowsDiskCleaner(fileSystem, WindowsDirectory, UsersDirectory);
    }

    [Test]
    public async Task Clean_TargetsWindowsTempAndEachUserProfileTempFolder()
    {
        fileSystem.GetEntries(UsersDirectory).Returns(
        [
            new FileSystemEntry(Path.Combine(UsersDirectory, "alice"), true, false, 0, DateTime.UtcNow),
            new FileSystemEntry(Path.Combine(UsersDirectory, "bob"), true, false, 0, DateTime.UtcNow)
        ]);

        var report = await cleaner.Clean(Message, CancellationToken.None);

        Assert.That(report.Targets.Select(t => t.Target), Is.EqualTo(new[]
        {
            Path.Combine(WindowsDirectory, "Temp"),
            Path.Combine(UsersDirectory, "alice", "AppData", "Local", "Temp"),
            Path.Combine(UsersDirectory, "bob", "AppData", "Local", "Temp")
        }));
    }

    [Test]
    public async Task Clean_SkipsProfilesWhoseAppDataIsALink()
    {
        fileSystem.GetEntries(UsersDirectory).Returns(
        [
            new FileSystemEntry(Path.Combine(UsersDirectory, "mallory"), true, false, 0, DateTime.UtcNow),
            new FileSystemEntry(Path.Combine(UsersDirectory, "alice"), true, false, 0, DateTime.UtcNow)
        ]);
        fileSystem.IsLink(Path.Combine(UsersDirectory, "mallory", "AppData")).Returns(true);

        var report = await cleaner.Clean(Message, CancellationToken.None);

        Assert.That(report.Targets.Select(t => t.Target), Is.EqualTo(new[]
        {
            Path.Combine(WindowsDirectory, "Temp"),
            Path.Combine(UsersDirectory, "alice", "AppData", "Local", "Temp")
        }));
    }

    [Test]
    public async Task Clean_SkipsLinkedProfileFoldersAndFiles()
    {
        fileSystem.GetEntries(UsersDirectory).Returns(
        [
            new FileSystemEntry(Path.Combine(UsersDirectory, "All Users"), true, true, 0, DateTime.UtcNow),
            new FileSystemEntry(Path.Combine(UsersDirectory, "desktop.ini"), false, false, 10, DateTime.UtcNow),
            new FileSystemEntry(Path.Combine(UsersDirectory, "alice"), true, false, 0, DateTime.UtcNow)
        ]);

        var report = await cleaner.Clean(Message, CancellationToken.None);

        Assert.That(report.Targets.Select(t => t.Target), Is.EqualTo(new[]
        {
            Path.Combine(WindowsDirectory, "Temp"),
            Path.Combine(UsersDirectory, "alice", "AppData", "Local", "Temp")
        }));
    }

    [Test]
    public async Task Clean_UsersDirectoryUnreadable_StillCleansWindowsTempAndReportsError()
    {
        fileSystem.GetEntries(UsersDirectory).Returns(_ => throw new UnauthorizedAccessException("denied"));

        var report = await cleaner.Clean(Message, CancellationToken.None);

        Assert.That(report.Targets.Select(t => t.Target), Is.EqualTo(new[] { UsersDirectory, Path.Combine(WindowsDirectory, "Temp") }));
        Assert.That(report.Targets.Single(t => t.Target == UsersDirectory).Errors, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task Clean_ReportsFreedBytesAndCountsPerTarget()
    {
        var windowsTemp = Path.Combine(WindowsDirectory, "Temp");
        var oldFile = Path.Combine(windowsTemp, "old.tmp");
        fileSystem.GetEntries(windowsTemp).Returns(
        [
            new FileSystemEntry(oldFile, false, false, 250, DateTime.UtcNow.AddDays(-5))
        ]);

        var report = await cleaner.Clean(Message, CancellationToken.None);

        var target = report.Targets.Single(t => t.Target == windowsTemp);
        Assert.That(target.BytesFreed, Is.EqualTo(250));
        Assert.That(target.FilesDeleted, Is.EqualTo(1));
        fileSystem.Received(1).DeleteFile(oldFile);
    }
}
