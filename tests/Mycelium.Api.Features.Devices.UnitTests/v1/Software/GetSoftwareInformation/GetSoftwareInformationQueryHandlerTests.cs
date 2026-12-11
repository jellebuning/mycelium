using Mycelium.Api.Features.Devices.v1.Software.GetSoftwareInformation;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Api.TestSupport;
using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Software.GetSoftwareInformation;

public class GetSoftwareInformationQueryHandlerTests
{
    [Test]
    public async Task Handle_DeviceNotFound_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var handler = new GetSoftwareInformationQueryHandler(new DeviceRepository(dbContext));

        var result = await handler.Handle(new GetSoftwareInformationQuery(1), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }

    [Test]
    public async Task Handle_DeviceFound_ReturnsSoftwareOrderedByName()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = new Device { Name = "MyPc", CreatedOn = DateTime.UtcNow, LastActive = DateTime.UtcNow };
        device.Software.Add(new DeviceSoftware { Name = "Zed" });
        device.Software.Add(new DeviceSoftware { Name = "Alpha" });
        dbContext.Devices.Add(device);
        await dbContext.SaveChangesAsync();

        var handler = new GetSoftwareInformationQueryHandler(new DeviceRepository(dbContext));
        var result = await handler.Handle(new GetSoftwareInformationQuery(device.Id), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.GetSuccessValue().Select(s => s.Name), Is.EqualTo(["Alpha", "Zed"]));
    }
}
