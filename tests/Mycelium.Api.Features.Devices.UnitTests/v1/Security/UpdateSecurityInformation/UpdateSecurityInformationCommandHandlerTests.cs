using Mycelium.Api.Features.Devices.v1.Security.UpdateSecurityInformation;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Api.TestSupport;
using Mycelium.Contracts.Dto.Device.Security;
using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Security.UpdateSecurityInformation;

public class UpdateSecurityInformationCommandHandlerTests
{
    private static SecurityDto CreateSecurityDto() => new()
    {
        LastSecurityScanDto = new LastSecurityScanDto { LastScan = DateTime.UtcNow, Duration = TimeSpan.FromMinutes(3) },
        AntivirusEnabled = true,
        RealTimeProtectionEnabled = true,
        NisEnabled = true,
        TamperProtectionEnabled = true,
        AntispywareEnabled = true,
        IsVirtualMachine = false,
        FirewallSettingsDto = new FirewallSettingsDto
        {
            DomainFirewallEnabled = true,
            PrivateFirewallEnabled = true,
            PublicFirewallEnabled = false
        }
    };

    [Test]
    public async Task Handle_DeviceNotFound_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var handler = new UpdateSecurityInformationCommandHandler(new DeviceRepository(dbContext), new UnitOfWork(dbContext));

        var result = await handler.Handle(new UpdateSecurityInformationCommand(1, CreateSecurityDto()), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }

    [Test]
    public async Task Handle_DeviceFound_UpdatesSecurityAndFirewallFields()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = new Device { Name = "MyPc", CreatedOn = DateTime.UtcNow, LastActive = DateTime.UtcNow };
        dbContext.Devices.Add(device);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateSecurityInformationCommandHandler(new DeviceRepository(dbContext), new UnitOfWork(dbContext));
        var dto = CreateSecurityDto();

        var result = await handler.Handle(new UpdateSecurityInformationCommand(device.Id, dto), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.GetSuccessValue().AntivirusEnabled, Is.EqualTo(dto.AntivirusEnabled));
        Assert.That(device.DeviceSecurity.AntivirusEnabled, Is.True);
        Assert.That(device.DeviceSecurity.DomainFirewallEnabled, Is.True);
        Assert.That(device.DeviceSecurity.PrivateFirewallEnabled, Is.True);
        Assert.That(device.DeviceSecurity.PublicFirewallEnabled, Is.False);
        Assert.That(device.DeviceSecurity.LastScan, Is.EqualTo(dto.LastSecurityScanDto.LastScan));
    }
}
