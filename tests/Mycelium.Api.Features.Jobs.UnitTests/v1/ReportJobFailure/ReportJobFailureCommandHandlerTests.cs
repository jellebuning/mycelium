using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Features.Jobs.UnitTests.TestSupport;
using Mycelium.Api.Features.Jobs.v1.ReportJobFailure;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;
using JobRunStatus = Mycelium.Contracts.Dto.Device.Jobs.JobRunStatus;

namespace Mycelium.Api.Features.Jobs.UnitTests.v1.ReportJobFailure;

public class ReportJobFailureCommandHandlerTests
{
    private static readonly DateTime Started = new(2026, 12, 3, 10, 0, 0, DateTimeKind.Utc);

    private static ReportJobFailureCommandHandler CreateHandler(AppDbContext dbContext) =>
        new(new DeviceRepository(dbContext), [new DiskCleanupRunRepository(dbContext)], new UnitOfWork(dbContext));

    private static JobRunEnvelopeDto Envelope(int? runId, JobRunStatus status = JobRunStatus.Failed, string? error = "boom") =>
        new(runId, status, Started, Started.AddSeconds(5), error);

    [Test]
    public async Task Handle_FailsTheExistingPendingRun()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, Started);
        var pending = new DiskCleanupRun { DeviceId = device.Id, StartedAt = Started.AddSeconds(-2), Status = Persistence.Entities.JobRunStatus.Pending };
        dbContext.DiskCleanupRuns.Add(pending);
        await dbContext.SaveChangesAsync();

        var result = await CreateHandler(dbContext).Handle(new ReportJobFailureCommand(device.Id, "disk-cleanup", Envelope(pending.Id)), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        var run = await dbContext.DiskCleanupRuns.SingleAsync();
        Assert.That(run.Status, Is.EqualTo(Persistence.Entities.JobRunStatus.Failed));
        Assert.That(run.Error, Is.EqualTo("boom"));
        Assert.That(run.CompletedAt, Is.EqualTo(Started.AddSeconds(5)));
    }

    [Test]
    public async Task Handle_TimedOutRun_IsStoredAsTimedOut()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, Started);
        var pending = new DiskCleanupRun { DeviceId = device.Id, StartedAt = Started, Status = Persistence.Entities.JobRunStatus.Running };
        dbContext.DiskCleanupRuns.Add(pending);
        await dbContext.SaveChangesAsync();

        await CreateHandler(dbContext).Handle(new ReportJobFailureCommand(device.Id, "disk-cleanup", Envelope(pending.Id, JobRunStatus.TimedOut)), CancellationToken.None);

        Assert.That((await dbContext.DiskCleanupRuns.SingleAsync()).Status, Is.EqualTo(Persistence.Entities.JobRunStatus.TimedOut));
    }

    [Test]
    public async Task Handle_WithoutARunId_CreatesAFailedRun()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, Started);

        var result = await CreateHandler(dbContext).Handle(new ReportJobFailureCommand(device.Id, "disk-cleanup", Envelope(null)), CancellationToken.None);

        var run = await dbContext.DiskCleanupRuns.SingleAsync();
        Assert.That(run.Status, Is.EqualTo(Persistence.Entities.JobRunStatus.Failed));
        Assert.That(result.Value, Is.InstanceOf<JobRunEnvelopeDto>());
        Assert.That(((JobRunEnvelopeDto)result.Value!).RunId, Is.EqualTo(run.Id));
    }

    [Test]
    public async Task Handle_LongErrorIsTruncated()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, Started);

        await CreateHandler(dbContext).Handle(new ReportJobFailureCommand(device.Id, "disk-cleanup", Envelope(null, error: new string('x', 5000))), CancellationToken.None);

        Assert.That((await dbContext.DiskCleanupRuns.SingleAsync()).Error, Has.Length.EqualTo(2000));
    }

    [Test]
    public async Task Handle_UnknownRunOfThisDevice_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, Started);
        var other = await TestDevices.AddAsync(dbContext, Started);
        var run = new DiskCleanupRun { DeviceId = other.Id, StartedAt = Started, Status = Persistence.Entities.JobRunStatus.Pending };
        dbContext.DiskCleanupRuns.Add(run);
        await dbContext.SaveChangesAsync();

        var result = await CreateHandler(dbContext).Handle(new ReportJobFailureCommand(device.Id, "disk-cleanup", Envelope(run.Id)), CancellationToken.None);

        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
        Assert.That((await dbContext.DiskCleanupRuns.SingleAsync()).Status, Is.EqualTo(Persistence.Entities.JobRunStatus.Pending));
    }

    [Test]
    public async Task Handle_JobWithoutRunHistory_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, Started);

        var result = await CreateHandler(dbContext).Handle(new ReportJobFailureCommand(device.Id, "restart", Envelope(null)), CancellationToken.None);

        Assert.That(result.Error!.Code, Is.EqualTo("Job.NotFound"));
    }

    [Test]
    public async Task Handle_UnknownDevice_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();

        var result = await CreateHandler(dbContext).Handle(new ReportJobFailureCommand(9, "disk-cleanup", Envelope(null)), CancellationToken.None);

        Assert.That(result.Error!.Code, Is.EqualTo("Device.NotFound"));
    }
}
