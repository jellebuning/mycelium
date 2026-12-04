using Microsoft.Extensions.Time.Testing;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.DiskCleanup.Abstractions.Cleaning;
using Mycelium.Worker.Modules.DiskCleanup.Jobs;
using NSubstitute;

namespace Mycelium.Worker.Modules.DiskCleanup.UnitTests.Jobs;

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
        context = new JobContext(7, clock.GetUtcNow().UtcDateTime, api, clock);
    }

    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new DiskCleanupJob().Key, Is.EqualTo("disk-cleanup"));
    }

    [Test]
    public void WithoutACleaner_IsUnsupported()
    {
        Assert.That(new DiskCleanupJob().IsSupported, Is.False);
    }

    [Test]
    public void WithACleaner_IsSupported()
    {
        Assert.That(new DiskCleanupJob(cleaner).IsSupported, Is.True);
    }

    [Test]
    public async Task Execute_PostsTheCleanerResultToTheResultEndpoint()
    {
        var result = new DiskCleanupResultDto([new DiskCleanupTargetDto("/tmp", 100, 2, 1, ["warning"])]);
        cleaner.Clean(DiskCleanupJob.Options, Arg.Any<CancellationToken>()).Returns(result);

        var error = await new DiskCleanupJob(cleaner).ExecuteAsync(context, CancellationToken.None);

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

        var error = await new DiskCleanupJob(cleaner).ExecuteAsync(context, CancellationToken.None);

        Assert.That(error, Is.Null);
        await api.Received(1).PostAsync(
            "disk-cleanup/result",
            Arg.Is<JobRunReportDto<DiskCleanupResultDto>>(r =>
                r.Result.Targets.Single().Target == "cleanup" && r.Result.Targets.Single().Errors.Single() == "boom"),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Execute_WithoutACleaner_ReturnsAnErrorAndPostsNothing()
    {
        var error = await new DiskCleanupJob().ExecuteAsync(context, CancellationToken.None);

        Assert.That(error, Is.Not.Null);
        await api.DidNotReceiveWithAnyArgs().PostAsync<JobRunReportDto<DiskCleanupResultDto>>(default!, default!, default);
    }

    [Test]
    public void Options_KeepFilesYoungerThanADay()
    {
        Assert.That(DiskCleanupJob.Options.MinimumAge, Is.GreaterThanOrEqualTo(TimeSpan.FromHours(24)));
    }
}
