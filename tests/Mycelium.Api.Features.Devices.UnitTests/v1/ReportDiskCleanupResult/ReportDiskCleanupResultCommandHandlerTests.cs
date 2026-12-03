using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Features.Devices.v1.ReportDiskCleanupResult;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.ReportDiskCleanupResult;

public class ReportDiskCleanupResultCommandHandlerTests
{
    private static readonly DateTime Started = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    [Test]
    public async Task Handle_StoresRunWithTargetsAndTheirErrors()
    {
        await using var dbContext = TestDbContextFactory.Create();
        dbContext.Devices.Add(new Device { Name = "Device", OrganisationId = 1 });
        await dbContext.SaveChangesAsync();
        var deviceId = dbContext.Devices.Single().Id;
        var handler = new ReportDiskCleanupResultCommandHandler(new DeviceRepository(dbContext), new DiskCleanupRunRepository(dbContext), new UnitOfWork(dbContext));
        var dto = new DiskCleanupResultDto(
            Started,
            Started.AddMinutes(2),
            [new DiskCleanupTargetDto("/tmp", 100, 3, 1, ["first"]), new DiskCleanupTargetDto("/var/tmp", 50, 2, 0, [])]);

        var result = await handler.Handle(new ReportDiskCleanupResultCommand(deviceId, dto), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        var run = await dbContext.DiskCleanupRuns.Include(r => r.Targets).SingleAsync();
        Assert.That(run.DeviceId, Is.EqualTo(deviceId));
        Assert.That(run.BytesFreed, Is.EqualTo(150));
        Assert.That(run.FilesDeleted, Is.EqualTo(5));
        Assert.That(run.FilesSkipped, Is.EqualTo(1));
        Assert.That(run.StartedAt, Is.EqualTo(Started));
        Assert.That(run.CompletedAt, Is.EqualTo(Started.AddMinutes(2)));
        Assert.That(run.Targets.Single(t => t.Target == "/tmp").Errors, Is.EqualTo(new[] { "first" }));
        Assert.That(run.Targets.Select(t => t.Target), Is.EquivalentTo(new[] { "/tmp", "/var/tmp" }));
    }

    [Test]
    public async Task Handle_UnknownDevice_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var handler = new ReportDiskCleanupResultCommandHandler(new DeviceRepository(dbContext), new DiskCleanupRunRepository(dbContext), new UnitOfWork(dbContext));

        var result = await handler.Handle(
            new ReportDiskCleanupResultCommand(7, new DiskCleanupResultDto(Started, Started, [])),
            CancellationToken.None);

        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }
}
