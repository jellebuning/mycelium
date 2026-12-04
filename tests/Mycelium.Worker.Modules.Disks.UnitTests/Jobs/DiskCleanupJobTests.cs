using Microsoft.Extensions.Time.Testing;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.Disks.Abstractions.Cleaning;
using Mycelium.Worker.Modules.Disks.Jobs;
using NSubstitute;

namespace Mycelium.Worker.Modules.Disks.UnitTests.Jobs;

public class DiskCleanupJobTests
{
    private IDeviceApiClient api = null!;
    private IDiskCleaner cleaner = null!;
    private JobContext context = null!;

    [SetUp]
    public void SetUp()
    {
        api = Substitute.For<IDeviceApiClient>();
        cleaner = Substitute.For<IDiskCleaner>();
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero));
        context = new JobContext(7, clock.GetUtcNow().UtcDateTime);
    }

    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new DiskCleanupJob(Substitute.For<IDiskCleaner>(), Substitute.For<IDeviceApiClient>(), TimeProvider.System).Key, Is.EqualTo("disk-cleanup"));
    }

    [Test]
    public async Task Execute_PostsTheCleanerResultToTheResultEndpoint()
    {
        var result = new DiskCleanupResultDto([new DiskCleanupTargetDto("/tmp", 100, 2, 1, ["warning"])]);
        cleaner.Clean(DiskCleanupJob.Options, Arg.Any<CancellationToken>()).Returns(result);

        var error = await new DiskCleanupJob(cleaner, api, TimeProvider.System).ExecuteAsync(context, CancellationToken.None);

        Assert.That(error, Is.Null);
        await api.Received(1).PostAsync(
            "disk-cleanup/result",
            Arg.Is<JobRunReportDto<DiskCleanupResultDto>>(r => r.Result == result),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Execute_CleanerThrows_PostsTheErrorAsATargetInsteadOfThrowing()
    {
        cleaner.Clean(Arg.Any<DiskCleanupOptions>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<DiskCleanupResultDto>(new InvalidOperationException("boom")));

        var error = await new DiskCleanupJob(cleaner, api, TimeProvider.System).ExecuteAsync(context, CancellationToken.None);

        Assert.That(error, Is.Null);
        await api.Received(1).PostAsync(
            "disk-cleanup/result",
            Arg.Is<JobRunReportDto<DiskCleanupResultDto>>(r =>
                r.Result.Targets.Single().Target == "cleanup" && r.Result.Targets.Single().Errors.Single() == "boom"),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public void Options_KeepFilesYoungerThanADay()
    {
        Assert.That(DiskCleanupJob.Options.MinimumAge, Is.GreaterThanOrEqualTo(TimeSpan.FromHours(24)));
    }
}
