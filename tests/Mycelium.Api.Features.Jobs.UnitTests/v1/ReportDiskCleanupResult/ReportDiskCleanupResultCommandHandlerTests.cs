using Mycelium.Api.Features.Jobs.UnitTests.TestSupport;
using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Features.Jobs.v1.ReportDiskCleanupResult;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;
using NUnit.Framework;
using JobRunStatus = Mycelium.Api.Persistence.Entities.JobRunStatus;

namespace Mycelium.Api.Features.Jobs.UnitTests.v1.ReportDiskCleanupResult;

public class ReportDiskCleanupResultCommandHandlerTests
{
    private static readonly DateTime Started = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    private static ReportDiskCleanupResultCommandHandler CreateHandler(AppDbContext dbContext) =>
        new(new DeviceRepository(dbContext), new DiskCleanupRunRepository(dbContext), new UnitOfWork(dbContext));

    private static JobRunReportDto<DiskCleanupResultDto> Report(int? runId, params DiskCleanupTargetDto[] targets) =>
        new(runId, Started, Started.AddMinutes(2), new DiskCleanupResultDto(targets.ToList()));

    private static async Task<int> AddDeviceAsync(AppDbContext dbContext)
    {
        dbContext.Devices.Add(new Device { Name = "Device", OrganisationId = 1 });
        await dbContext.SaveChangesAsync();
        return dbContext.Devices.Single().Id;
    }

    [Test]
    public async Task Handle_StoresRunWithTargetsAndTheirErrors()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var deviceId = await AddDeviceAsync(dbContext);
        var report = Report(null, new DiskCleanupTargetDto("/tmp", 100, 3, 1, ["first"]), new DiskCleanupTargetDto("/var/tmp", 50, 2, 0, []));

        var result = await CreateHandler(dbContext).Handle(new ReportDiskCleanupResultCommand(deviceId, report), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        var run = await dbContext.DiskCleanupRuns.Include(r => r.Targets).SingleAsync();
        Assert.That(run.DeviceId, Is.EqualTo(deviceId));
        Assert.That(run.Status, Is.EqualTo(JobRunStatus.Succeeded));
        Assert.That(run.BytesFreed, Is.EqualTo(150));
        Assert.That(run.FilesDeleted, Is.EqualTo(5));
        Assert.That(run.FilesSkipped, Is.EqualTo(1));
        Assert.That(run.StartedAt, Is.EqualTo(Started));
        Assert.That(run.CompletedAt, Is.EqualTo(Started.AddMinutes(2)));
        Assert.That(run.Targets.Single(t => t.Target == "/tmp").Errors, Is.EqualTo(new[] { "first" }));
        Assert.That(run.Targets.Select(t => t.Target), Is.EquivalentTo(new[] { "/tmp", "/var/tmp" }));
    }

    [Test]
    public async Task Handle_WithTheIdOfAPendingRun_CompletesThatRunInsteadOfCreatingANewOne()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var deviceId = await AddDeviceAsync(dbContext);
        var pending = new DiskCleanupRun { DeviceId = deviceId, StartedAt = Started.AddMinutes(-1), Status = JobRunStatus.Pending };
        dbContext.DiskCleanupRuns.Add(pending);
        await dbContext.SaveChangesAsync();

        var result = await CreateHandler(dbContext).Handle(
            new ReportDiskCleanupResultCommand(deviceId, Report(pending.Id, new DiskCleanupTargetDto("/tmp", 10, 1, 0, []))),
            CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        var run = await dbContext.DiskCleanupRuns.Include(r => r.Targets).SingleAsync();
        Assert.That(run.Id, Is.EqualTo(pending.Id));
        Assert.That(run.Status, Is.EqualTo(JobRunStatus.Succeeded));
        Assert.That(run.StartedAt, Is.EqualTo(Started));
        Assert.That(run.Targets, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task Handle_UnknownRun_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var deviceId = await AddDeviceAsync(dbContext);

        var result = await CreateHandler(dbContext).Handle(new ReportDiskCleanupResultCommand(deviceId, Report(99)), CancellationToken.None);

        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
        Assert.That(await dbContext.DiskCleanupRuns.AnyAsync(), Is.False);
    }

    [Test]
    public async Task Handle_UnknownDevice_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();

        var result = await CreateHandler(dbContext).Handle(new ReportDiskCleanupResultCommand(7, Report(null)), CancellationToken.None);

        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }
}
