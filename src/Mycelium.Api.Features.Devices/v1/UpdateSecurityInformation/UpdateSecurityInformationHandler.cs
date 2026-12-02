using Mediator;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Devices.Common;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.DTO.Device.Security;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.UpdateSecurityInformation;

public sealed class UpdateSecurityInformationHandler(IDeviceRepository devices, IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
    : ICommandHandler<UpdateSecurityInformationCommand, Result<SecurityDto>>
{
    public async ValueTask<Result<SecurityDto>> Handle(UpdateSecurityInformationCommand command, CancellationToken cancellationToken)
    {
        var accessError = DeviceAccessGuard.Validate(httpContextAccessor.HttpContext?.User, command.DeviceId);
        if (accessError is not null)
        {
            return accessError;
        }

        var device = await devices.GetByIdWithSecurityAsync(command.DeviceId, cancellationToken);

        if (device is null)
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {command.DeviceId} was not found.");
        }

        var info = command.SecurityInfo;
        device.UpdateSecurity(new DeviceSecurity
        {
            LastScan = info.LastSecurityScanDto.LastScan,
            Duration = info.LastSecurityScanDto.Duration,
            AntivirusEnabled = info.AntivirusEnabled,
            LastAntivirusUpdate = info.LastAntivirusUpdate,
            LastAntispywareUpdate = info.LastAntispywareUpdate,
            RealTimeProtectionEnabled = info.RealTimeProtectionEnabled,
            NisEnabled = info.NisEnabled,
            TamperProtectionEnabled = info.TamperProtectionEnabled,
            AntispywareEnabled = info.AntispywareEnabled,
            IsVirtualMachine = info.IsVirtualMachine,
            DomainFirewallEnabled = info.FirewallSettingsDto.DomainFirewallEnabled,
            PrivateFirewallEnabled = info.FirewallSettingsDto.PrivateFirewallEnabled,
            PublicFirewallEnabled = info.FirewallSettingsDto.PublicFirewallEnabled
        });

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return device.DeviceSecurity.ToDto();
    }
}
