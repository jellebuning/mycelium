using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Worker.Modules.Disks.Abstractions.Cleaning;
using Mycelium.Worker.Modules.Disks.Jobs;
using NSubstitute;

namespace Mycelium.Worker.Modules.Disks.UnitTests.Jobs;

public class DiskCleanupJobTests
{
    private IDiskCleaner cleaner = null!;

    [SetUp]
    public void SetUp() => cleaner = Substitute.For<IDiskCleaner>();

    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new DiskCleanupJob(cleaner).Key, Is.EqualTo("disk-cleanup"));
    }

    [Test]
    public async Task Run_ReturnsTheCleanerResult()
    {
        var expected = new DiskCleanupResultDto([new DiskCleanupTargetDto("/tmp", 100, 2, 1, ["warning"])]);
        cleaner.Clean(DiskCleanupJob.Options, Arg.Any<CancellationToken>()).Returns(expected);

        var result = await new DiskCleanupJob(cleaner).RunAsync(CancellationToken.None);

        Assert.That(result, Is.SameAs(expected));
    }

    [Test]
    public async Task Run_CleanerThrows_PropagatesSoTheRunIsReportedAsFailed()
    {
        cleaner.Clean(Arg.Any<DiskCleanupOptions>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<DiskCleanupResultDto>(new InvalidOperationException("boom")));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => new DiskCleanupJob(cleaner).RunAsync(CancellationToken.None));

        Assert.That(exception!.Message, Is.EqualTo("boom"));
    }

    [Test]
    public void Options_KeepFilesYoungerThanADay()
    {
        Assert.That(DiskCleanupJob.Options.MinimumAge, Is.GreaterThanOrEqualTo(TimeSpan.FromHours(24)));
    }
}
