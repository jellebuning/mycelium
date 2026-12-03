using Mycelium.Contracts.DeviceMessages;
using Mycelium.WorkerService.Common.Helpers;
using Mycelium.WorkerService.Core.DiskCleanup;
using Mycelium.WorkerService.Core.DiskCleanup.Models;
using Mycelium.WorkerService.Core.Linux.DiskCleanup;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.WorkerService.Core.Linux.UnitTests.DiskCleanup;

public class LinuxDiskCleanerTests
{
    private static readonly DiskCleanupMessage Message = new(TimeSpan.FromHours(24), TimeSpan.FromDays(7));

    private IFileSystem fileSystem = null!;
    private IProcessRunner processRunner = null!;
    private IProcessHandle process = null!;
    private LinuxDiskCleaner cleaner = null!;

    [SetUp]
    public void SetUp()
    {
        fileSystem = Substitute.For<IFileSystem>();
        fileSystem.GetEntries(Arg.Any<string>()).Returns([]);
        process = Substitute.For<IProcessHandle>();
        process.ExitCode.Returns(0);
        process.ReadToEnd().Returns(string.Empty);
        processRunner = Substitute.For<IProcessRunner>();
        processRunner.Start(Arg.Any<string>(), Arg.Any<string>()).Returns(process);
        cleaner = new LinuxDiskCleaner(fileSystem, processRunner);
    }

    [Test]
    public async Task Clean_KeepsSocketsLockFilesHiddenEntriesAndSystemdPrivateDirectories()
    {
        var old = DateTime.UtcNow.AddDays(-5);
        fileSystem.DirectoryExists("/tmp").Returns(true);
        fileSystem.GetEntries("/tmp").Returns(
        [
            new FileSystemEntry("/tmp/.s.PGSQL.5432", false, false, 0, old),
            new FileSystemEntry("/tmp/.X11-unix", true, false, 0, old),
            new FileSystemEntry("/tmp/app.sock", false, false, 0, old),
            new FileSystemEntry("/tmp/app.pid", false, false, 5, old),
            new FileSystemEntry("/tmp/db.lock", false, false, 0, old),
            new FileSystemEntry("/tmp/systemd-private-abc", true, false, 0, old),
            new FileSystemEntry("/tmp/old.dat", false, false, 400, old)
        ]);

        var report = await cleaner.Clean(Message, CancellationToken.None);

        fileSystem.Received(1).DeleteFile("/tmp/old.dat");
        fileSystem.Received(1).DeleteFile(Arg.Any<string>());
        fileSystem.DidNotReceive().DeleteEmptyDirectory(Arg.Any<string>());
        fileSystem.DidNotReceive().GetEntries("/tmp/systemd-private-abc");
        Assert.That(report.Targets[0].FilesSkipped, Is.EqualTo(6));
    }

    [Test]
    public async Task Clean_AlwaysCleansTmpAndVarTmp()
    {
        fileSystem.DirectoryExists("/tmp").Returns(true);
        fileSystem.DirectoryExists("/var/tmp").Returns(true);
        fileSystem.GetEntries("/tmp").Returns(
        [
            new FileSystemEntry("/tmp/old.dat", false, false, 400, DateTime.UtcNow.AddDays(-5))
        ]);

        var report = await cleaner.Clean(Message, CancellationToken.None);

        Assert.That(report.Targets.Select(t => t.Target), Is.EqualTo(new[] { "/tmp", "/var/tmp" }));
        Assert.That(report.Targets[0].BytesFreed, Is.EqualTo(400));
        fileSystem.Received(1).DeleteFile("/tmp/old.dat");
        processRunner.DidNotReceiveWithAnyArgs().Start(default!, default!);
    }

    [Test]
    public async Task Clean_WithApt_RunsAptCleanAndMeasuresFreedBytes()
    {
        fileSystem.FileExists("/usr/bin/apt-get").Returns(true);
        fileSystem.DirectoryExists("/var/cache/apt/archives").Returns(true);
        var calls = 0;
        fileSystem.GetEntries("/var/cache/apt/archives").Returns(_ => ++calls == 1
            ? [new FileSystemEntry("/var/cache/apt/archives/a.deb", false, false, 1000, DateTime.UtcNow)]
            : []);

        var report = await cleaner.Clean(Message, CancellationToken.None);

        processRunner.Received(1).Start("/usr/bin/apt-get", "clean");
        var target = report.Targets.Single(t => t.Target == "apt clean");
        Assert.That(target.BytesFreed, Is.EqualTo(1000));
    }

    [Test]
    public async Task Clean_WithDnfOnly_RunsDnfCleanAll()
    {
        fileSystem.FileExists("/usr/bin/dnf").Returns(true);

        var report = await cleaner.Clean(Message, CancellationToken.None);

        processRunner.Received(1).Start("/usr/bin/dnf", "clean all");
        processRunner.DidNotReceive().Start("/usr/bin/apt-get", Arg.Any<string>());
        Assert.That(report.Targets.Any(t => t.Target == "dnf clean all"), Is.True);
    }

    [Test]
    public async Task Clean_WithJournalctl_VacuumsUsingConfiguredRetention()
    {
        fileSystem.FileExists("/usr/bin/journalctl").Returns(true);

        await cleaner.Clean(Message, CancellationToken.None);

        processRunner.Received(1).Start("/usr/bin/journalctl", "--vacuum-time=604800s");
    }

    [Test]
    public async Task Clean_CommandExitsNonZero_RecordsErrorAndContinues()
    {
        fileSystem.FileExists("/usr/bin/apt-get").Returns(true);
        fileSystem.FileExists("/usr/bin/journalctl").Returns(true);
        process.ExitCode.Returns(100);

        var report = await cleaner.Clean(Message, CancellationToken.None);

        Assert.That(report.Targets.SelectMany(t => t.Errors).ToList(), Has.Count.EqualTo(2));
        Assert.That(report.Targets.Select(t => t.Target), Does.Contain("journalctl vacuum"));
    }

    [Test]
    public async Task Clean_CommandCannotStart_RecordsErrorInsteadOfThrowing()
    {
        fileSystem.FileExists("/usr/bin/apt-get").Returns(true);
        processRunner.Start(Arg.Any<string>(), Arg.Any<string>()).Returns(_ => throw new InvalidOperationException("no such file"));

        var report = await cleaner.Clean(Message, CancellationToken.None);

        Assert.That(report.Targets.SelectMany(t => t.Errors).Single(), Does.Contain("no such file"));
    }
}
