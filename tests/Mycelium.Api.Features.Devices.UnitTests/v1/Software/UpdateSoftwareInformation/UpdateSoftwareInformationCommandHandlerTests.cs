using Mycelium.Api.Features.Devices.v1.Software.UpdateSoftwareInformation;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Api.TestSupport;
using Mycelium.Contracts.Dto.Device.Software;
using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Software.UpdateSoftwareInformation;

public class UpdateSoftwareInformationCommandHandlerTests
{
    [Test]
    public async Task Handle_DeviceNotFound_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var handler = new UpdateSoftwareInformationCommandHandler(new DeviceRepository(dbContext), new UnitOfWork(dbContext));

        var result = await handler.Handle(new UpdateSoftwareInformationCommand(1, []), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }

    [Test]
    public async Task Handle_NewSoftwareName_AddsSoftware()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = new Device { Name = "MyPc", CreatedOn = DateTime.UtcNow, LastActive = DateTime.UtcNow };
        dbContext.Devices.Add(device);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateSoftwareInformationCommandHandler(new DeviceRepository(dbContext), new UnitOfWork(dbContext));
        var software = new List<SoftwareDto> { new() { Name = "Chrome" } };

        var result = await handler.Handle(new UpdateSoftwareInformationCommand(device.Id, software), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.GetSuccessValue().Select(item => item.Name), Is.EquivalentTo(software.Select(item => item.Name)));
        Assert.That(dbContext.DeviceSoftware.Single().Name, Is.EqualTo("Chrome"));
    }

    [Test]
    public async Task Handle_ExistingSoftwareName_DoesNotDuplicate()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = new Device { Name = "MyPc", CreatedOn = DateTime.UtcNow, LastActive = DateTime.UtcNow };
        device.Software.Add(new DeviceSoftware { Name = "Chrome" });
        dbContext.Devices.Add(device);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateSoftwareInformationCommandHandler(new DeviceRepository(dbContext), new UnitOfWork(dbContext));
        var software = new List<SoftwareDto> { new() { Name = "Chrome" } };

        var result = await handler.Handle(new UpdateSoftwareInformationCommand(device.Id, software), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(dbContext.DeviceSoftware.Count(), Is.EqualTo(1));
    }
}
