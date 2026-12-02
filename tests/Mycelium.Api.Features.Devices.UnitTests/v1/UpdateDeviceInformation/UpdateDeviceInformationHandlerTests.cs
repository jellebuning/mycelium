using Mycelium.Api.Features.Devices.v1.UpdateDeviceInformation;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Api.TestSupport;
using Mycelium.Contracts.DTO.Device.Information;
using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.UpdateDeviceInformation;

public class UpdateDeviceInformationHandlerTests
{
    [Test]
    public async Task Handle_AccessGuardFails_ReturnsForbidden()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var handler = new UpdateDeviceInformationHandler(new DeviceRepository(dbContext), new UnitOfWork(dbContext), TestHttpContextAccessorFactory.ForDevice(2));

        var result = await handler.Handle(new UpdateDeviceInformationCommand(1, new InformationDto()), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.Forbidden));
    }

    [Test]
    public async Task Handle_DeviceNotFound_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var handler = new UpdateDeviceInformationHandler(new DeviceRepository(dbContext), new UnitOfWork(dbContext), TestHttpContextAccessorFactory.ForDevice(1));

        var result = await handler.Handle(new UpdateDeviceInformationCommand(1, new InformationDto()), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }

    [Test]
    public async Task Handle_DeviceNameProvided_UpdatesDeviceNameAndInformation()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = new Device { Name = "OldName", CreatedOn = DateTime.UtcNow, LastActive = DateTime.UtcNow };
        dbContext.Devices.Add(device);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateDeviceInformationHandler(new DeviceRepository(dbContext), new UnitOfWork(dbContext), TestHttpContextAccessorFactory.ForDevice(device.Id));
        var info = new InformationDto { DeviceName = "NewName", OsName = "Windows", OsVersion = "11" };

        var result = await handler.Handle(new UpdateDeviceInformationCommand(device.Id, info), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.GetSuccessValue().OsName, Is.EqualTo(info.OsName));
        Assert.That(device.Name, Is.EqualTo("NewName"));
        Assert.That(device.DeviceInformation.OsName, Is.EqualTo("Windows"));
        Assert.That(device.DeviceInformation.OsVersion, Is.EqualTo("11"));
    }

    [Test]
    public async Task Handle_DeviceNameNull_KeepsExistingDeviceName()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = new Device { Name = "OldName", CreatedOn = DateTime.UtcNow, LastActive = DateTime.UtcNow };
        dbContext.Devices.Add(device);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateDeviceInformationHandler(new DeviceRepository(dbContext), new UnitOfWork(dbContext), TestHttpContextAccessorFactory.ForDevice(device.Id));
        var info = new InformationDto { DeviceName = null };

        var result = await handler.Handle(new UpdateDeviceInformationCommand(device.Id, info), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(device.Name, Is.EqualTo("OldName"));
    }
}
