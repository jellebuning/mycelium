using Mycelium.Api.Features.Devices.v1.PingDevice;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Api.TestSupport;
using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.PingDevice;

public class PingDeviceHandlerTests
{
    [Test]
    public async Task Handle_AccessGuardFails_ReturnsForbidden()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var handler = new PingDeviceHandler(new DeviceRepository(dbContext), new UnitOfWork(dbContext), TimeProvider.System, TestHttpContextAccessorFactory.ForDevice(2));

        var result = await handler.Handle(new PingDeviceCommand(1), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.Forbidden));
    }

    [Test]
    public async Task Handle_DeviceNotFound_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var handler = new PingDeviceHandler(new DeviceRepository(dbContext), new UnitOfWork(dbContext), TimeProvider.System, TestHttpContextAccessorFactory.ForDevice(1));

        var result = await handler.Handle(new PingDeviceCommand(1), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }

    [Test]
    public async Task Handle_DeviceFound_UpdatesLastActive()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = new Device { Name = "MyPc", CreatedOn = DateTime.UtcNow, LastActive = DateTime.UtcNow.AddDays(-1) };
        dbContext.Devices.Add(device);
        await dbContext.SaveChangesAsync();

        var before = DateTime.UtcNow;
        var handler = new PingDeviceHandler(new DeviceRepository(dbContext), new UnitOfWork(dbContext), TimeProvider.System, TestHttpContextAccessorFactory.ForDevice(device.Id));

        var result = await handler.Handle(new PingDeviceCommand(device.Id), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.GetSuccessValue().DeviceId, Is.EqualTo(device.Id));
        Assert.That(device.LastActive, Is.GreaterThanOrEqualTo(before));
    }
}
