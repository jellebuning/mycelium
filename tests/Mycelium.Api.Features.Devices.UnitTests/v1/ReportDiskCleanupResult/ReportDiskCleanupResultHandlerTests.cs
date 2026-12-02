using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Features.Devices.v1.ReportDiskCleanupResult;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.DTO.Device.DiskCleanup;
using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.ReportDiskCleanupResult;

public class ReportDiskCleanupResultHandlerTests
{
    private static readonly DateTime Started = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    [Test]
    public async Task Handle_StoresRunWithTotalsAndTargets()
    {
        await using var dbContext = TestDbContextFactory.Create();
        dbContext.Devices.Add(new Device { Name = "Device", OrganisationId = 1 });
        await dbContext.SaveChangesAsync();
        var deviceId = dbContext.Devices.Single().Id;
        var handler = new ReportDiskCleanupResultHandler(new DeviceRepository(dbContext), new DiskCleanupRunRepository(dbContext), new UnitOfWork(dbContext), TestHttpContextAccessorFactory.ForDevice(deviceId));
        var dto = new DiskCleanupResultDto(
            Started,
            Started.AddMinutes(2),
            [new DiskCleanupTargetDto("/tmp", 100, 3, 1), new DiskCleanupTargetDto("/var/tmp", 50, 2, 0)],
            ["first", "second"]);

        var result = await handler.Handle(new ReportDiskCleanupResultCommand(deviceId, dto), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        var run = await dbContext.DiskCleanupRuns.Include(r => r.Targets).SingleAsync();
        Assert.That(run.DeviceId, Is.EqualTo(deviceId));
        Assert.That(run.BytesFreed, Is.EqualTo(150));
        Assert.That(run.FilesDeleted, Is.EqualTo(5));
        Assert.That(run.FilesSkipped, Is.EqualTo(1));
        Assert.That(run.StartedAt, Is.EqualTo(Started));
        Assert.That(run.CompletedAt, Is.EqualTo(Started.AddMinutes(2)));
        Assert.That(run.Errors, Is.EqualTo($"first{Environment.NewLine}second"));
        Assert.That(run.Targets.Select(t => t.Target), Is.EquivalentTo(new[] { "/tmp", "/var/tmp" }));
    }

    [Test]
    public async Task Handle_NoErrors_StoresNullErrors()
    {
        await using var dbContext = TestDbContextFactory.Create();
        dbContext.Devices.Add(new Device { Name = "Device", OrganisationId = 1 });
        await dbContext.SaveChangesAsync();
        var deviceId = dbContext.Devices.Single().Id;
        var handler = new ReportDiskCleanupResultHandler(new DeviceRepository(dbContext), new DiskCleanupRunRepository(dbContext), new UnitOfWork(dbContext), TestHttpContextAccessorFactory.ForDevice(deviceId));

        await handler.Handle(
            new ReportDiskCleanupResultCommand(deviceId, new DiskCleanupResultDto(Started, Started, [], [])),
            CancellationToken.None);

        Assert.That((await dbContext.DiskCleanupRuns.SingleAsync()).Errors, Is.Null);
    }

    [Test]
    public async Task Handle_ReportForAnotherDevice_ReturnsForbiddenAndStoresNothing()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var handler = new ReportDiskCleanupResultHandler(new DeviceRepository(dbContext), new DiskCleanupRunRepository(dbContext), new UnitOfWork(dbContext), TestHttpContextAccessorFactory.ForDevice(1));

        var result = await handler.Handle(
            new ReportDiskCleanupResultCommand(2, new DiskCleanupResultDto(Started, Started, [], [])),
            CancellationToken.None);

        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.Forbidden));
        Assert.That(await dbContext.DiskCleanupRuns.CountAsync(), Is.Zero);
    }

    [Test]
    public async Task Handle_UnknownDevice_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var handler = new ReportDiskCleanupResultHandler(new DeviceRepository(dbContext), new DiskCleanupRunRepository(dbContext), new UnitOfWork(dbContext), TestHttpContextAccessorFactory.ForDevice(7));

        var result = await handler.Handle(
            new ReportDiskCleanupResultCommand(7, new DiskCleanupResultDto(Started, Started, [], [])),
            CancellationToken.None);

        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }
}
