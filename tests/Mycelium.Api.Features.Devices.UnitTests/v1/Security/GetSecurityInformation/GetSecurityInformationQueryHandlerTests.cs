using Mycelium.Api.Features.Devices.v1.Security.GetSecurityInformation;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Api.TestSupport;
using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Security.GetSecurityInformation;

public class GetSecurityInformationQueryHandlerTests
{
    [Test]
    public async Task Handle_DeviceNotFound_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var handler = new GetSecurityInformationQueryHandler(new DeviceRepository(dbContext));

        var result = await handler.Handle(new GetSecurityInformationQuery(1), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }

    [Test]
    public async Task Handle_DeviceFound_MapsSecurityAndFirewallInformation()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var lastScan = DateTime.UtcNow.AddDays(-1);
        var device = new Device
        {
            Name = "MyPc",
            CreatedOn = DateTime.UtcNow,
            LastActive = DateTime.UtcNow,
            DeviceSecurity = new DeviceSecurity
            {
                LastScan = lastScan,
                Duration = TimeSpan.FromMinutes(5),
                AntivirusEnabled = true,
                RealTimeProtectionEnabled = true,
                NisEnabled = true,
                TamperProtectionEnabled = true,
                AntispywareEnabled = true,
                IsVirtualMachine = false,
                DomainFirewallEnabled = true,
                PrivateFirewallEnabled = false,
                PublicFirewallEnabled = true
            }
        };
        dbContext.Devices.Add(device);
        await dbContext.SaveChangesAsync();

        var handler = new GetSecurityInformationQueryHandler(new DeviceRepository(dbContext));
        var result = await handler.Handle(new GetSecurityInformationQuery(device.Id), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.GetSuccessValue().LastSecurityScanDto.LastScan, Is.EqualTo(lastScan));
        Assert.That(result.GetSuccessValue().LastSecurityScanDto.Duration, Is.EqualTo(TimeSpan.FromMinutes(5)));
        Assert.That(result.GetSuccessValue().AntivirusEnabled, Is.True);
        Assert.That(result.GetSuccessValue().FirewallSettingsDto.DomainFirewallEnabled, Is.True);
        Assert.That(result.GetSuccessValue().FirewallSettingsDto.PrivateFirewallEnabled, Is.False);
        Assert.That(result.GetSuccessValue().FirewallSettingsDto.PublicFirewallEnabled, Is.True);
    }
}
