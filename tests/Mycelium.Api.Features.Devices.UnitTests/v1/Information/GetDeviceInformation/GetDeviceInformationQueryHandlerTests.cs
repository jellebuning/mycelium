using Mycelium.Api.Features.Devices.v1.Information.GetDeviceInformation;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Api.TestSupport;
using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Information.GetDeviceInformation;

public class GetDeviceInformationQueryHandlerTests
{
    [Test]
    public async Task Handle_DeviceNotFound_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var handler = new GetDeviceInformationQueryHandler(new DeviceRepository(dbContext));

        var result = await handler.Handle(new GetDeviceInformationQuery(1), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }

    [Test]
    public async Task Handle_DeviceFound_MapsDeviceInformation()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = new Device
        {
            Name = "MyPc",
            CreatedOn = DateTime.UtcNow,
            LastActive = DateTime.UtcNow,
            DeviceInformation = new DeviceInformation
            {
                OsName = "Windows",
                OsVersion = "11",
                Version = "23H2",
                ProductName = "XPS",
                Processor = "i7",
                InstalledRam = "32GB",
                GraphicsCard = "RTX",
                Manufacturer = "Dell"
            }
        };
        dbContext.Devices.Add(device);
        await dbContext.SaveChangesAsync();

        var handler = new GetDeviceInformationQueryHandler(new DeviceRepository(dbContext));
        var result = await handler.Handle(new GetDeviceInformationQuery(device.Id), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.GetSuccessValue().DeviceName, Is.EqualTo("MyPc"));
        Assert.That(result.GetSuccessValue().OsName, Is.EqualTo("Windows"));
        Assert.That(result.GetSuccessValue().OsVersion, Is.EqualTo("11"));
        Assert.That(result.GetSuccessValue().Version, Is.EqualTo("23H2"));
        Assert.That(result.GetSuccessValue().ProductName, Is.EqualTo("XPS"));
        Assert.That(result.GetSuccessValue().Processor, Is.EqualTo("i7"));
        Assert.That(result.GetSuccessValue().InstalledRam, Is.EqualTo("32GB"));
        Assert.That(result.GetSuccessValue().GraphicsCard, Is.EqualTo("RTX"));
        Assert.That(result.GetSuccessValue().Manufacturer, Is.EqualTo("Dell"));
    }
}
