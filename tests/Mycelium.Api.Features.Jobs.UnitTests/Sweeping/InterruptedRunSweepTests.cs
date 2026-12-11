using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Mycelium.Api.Features.Jobs.Catalog;
using Mycelium.Api.Features.Jobs.Sweeping;
using Mycelium.Api.Features.Jobs.UnitTests.TestSupport;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Features.Jobs.UnitTests.Sweeping;

public class InterruptedRunSweepTests
{
    private FakeTimeProvider _time = null!;
    private TimeSpan _cutoff;

    [SetUp]
    public void SetUp()
    {
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 3, 12, 0, 0, TimeSpan.Zero));
        _cutoff = TimeSpan.FromSeconds(JobCatalog.Find("disk-cleanup")!.TimeoutSeconds) + InterruptedRunSweep.GracePeriod;
    }

    private InterruptedRunSweep CreateSweep(AppDbContext dbContext) =>
        new([new DiskCleanupRunRepository(dbContext)], new UnitOfWork(dbContext), _time);

    private async Task<DiskCleanupRun> AddRunAsync(AppDbContext dbContext, JobRunStatus status, TimeSpan age)
    {
        var device = dbContext.Devices.FirstOrDefault() ?? await TestDevices.AddAsync(dbContext, _time.GetUtcNow().UtcDateTime);
        var run = new DiskCleanupRun { DeviceId = device.Id, StartedAt = _time.GetUtcNow().UtcDateTime - age, Status = status };
        dbContext.DiskCleanupRuns.Add(run);
        await dbContext.SaveChangesAsync();
        return run;
    }

    [TestCase(JobRunStatus.Pending)]
    [TestCase(JobRunStatus.Running)]
    public async Task Sweep_FailsUnfinishedRunsPastTheirTimeoutAndGracePeriod(JobRunStatus status)
    {
        await using var dbContext = TestDbContextFactory.Create();
        var run = await AddRunAsync(dbContext, status, _cutoff + TimeSpan.FromSeconds(1));

        var swept = await CreateSweep(dbContext).SweepAsync(CancellationToken.None);

        Assert.That(swept, Is.EqualTo(1));
        await dbContext.Entry(run).ReloadAsync();
        Assert.That(run.Status, Is.EqualTo(JobRunStatus.Failed));
        Assert.That(run.Error, Is.EqualTo(InterruptedRunSweep.InterruptedError));
        Assert.That(run.CompletedAt, Is.EqualTo(_time.GetUtcNow().UtcDateTime));
    }

    [Test]
    public async Task Sweep_LeavesRecentRunsAlone()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var run = await AddRunAsync(dbContext, JobRunStatus.Running, _cutoff - TimeSpan.FromSeconds(1));

        var swept = await CreateSweep(dbContext).SweepAsync(CancellationToken.None);

        Assert.That(swept, Is.Zero);
        await dbContext.Entry(run).ReloadAsync();
        Assert.That(run.Status, Is.EqualTo(JobRunStatus.Running));
    }

    [TestCase(JobRunStatus.Succeeded)]
    [TestCase(JobRunStatus.Failed)]
    [TestCase(JobRunStatus.TimedOut)]
    public async Task Sweep_LeavesFinishedRunsAlone(JobRunStatus status)
    {
        await using var dbContext = TestDbContextFactory.Create();
        var run = await AddRunAsync(dbContext, status, TimeSpan.FromDays(3));

        var swept = await CreateSweep(dbContext).SweepAsync(CancellationToken.None);

        Assert.That(swept, Is.Zero);
        await dbContext.Entry(run).ReloadAsync();
        Assert.That(run.Status, Is.EqualTo(status));
        Assert.That(run.Error, Is.Null);
    }

    [Test]
    public async Task Sweep_WithNothingToDo_ReturnsZero()
    {
        await using var dbContext = TestDbContextFactory.Create();

        Assert.That(await CreateSweep(dbContext).SweepAsync(CancellationToken.None), Is.Zero);
        Assert.That(await dbContext.DiskCleanupRuns.AnyAsync(), Is.False);
    }
}
