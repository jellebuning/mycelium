using Mycelium.Api.Features.Devices.v1.Disks.GetDisks;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Api.TestSupport;
using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Disks.GetDisks;

public class GetDisksQueryHandlerTests
{
    [Test]
    public async Task Handle_DeviceNotFound_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var handler = new GetDisksQueryHandler(new DeviceRepository(dbContext));

        var result = await handler.Handle(new GetDisksQuery(1), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }

    [Test]
    public async Task Handle_DeviceFound_MapsDisks()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = new Device { Name = "MyPc", CreatedOn = DateTime.UtcNow, LastActive = DateTime.UtcNow };
        device.Disks.Add(new DeviceDisk { Name = "C:", IsOsDisk = true, Used = 100, Size = 500, HealthStatus = "OK" });
        dbContext.Devices.Add(device);
        await dbContext.SaveChangesAsync();

        var handler = new GetDisksQueryHandler(new DeviceRepository(dbContext));
        var result = await handler.Handle(new GetDisksQuery(device.Id), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        var disk = result.GetSuccessValue().Single();
        Assert.That(disk.Name, Is.EqualTo("C:"));
        Assert.That(disk.IsOsDisk, Is.True);
        Assert.That(disk.Used, Is.EqualTo(100));
        Assert.That(disk.Size, Is.EqualTo(500));
        Assert.That(disk.HealthStatus, Is.EqualTo("OK"));
    }
}
