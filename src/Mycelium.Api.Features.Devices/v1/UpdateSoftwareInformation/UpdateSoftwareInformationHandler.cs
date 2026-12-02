using Mediator;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Devices.Common;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.DTO.Device.Software;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.UpdateSoftwareInformation;

public sealed class UpdateSoftwareInformationHandler(IDeviceRepository devices, IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
    : ICommandHandler<UpdateSoftwareInformationCommand, Result<List<SoftwareDto>>>
{
    public async ValueTask<Result<List<SoftwareDto>>> Handle(UpdateSoftwareInformationCommand command, CancellationToken cancellationToken)
    {
        var accessError = DeviceAccessGuard.Validate(httpContextAccessor.HttpContext?.User, command.DeviceId);
        if (accessError is not null)
        {
            return accessError;
        }

        var device = await devices.GetByIdWithSoftwareAsync(command.DeviceId, cancellationToken);

        if (device is null)
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {command.DeviceId} was not found.");
        }

        device.ReportSoftware(command.Software.Select(software => software.Name));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return device.Software
            .Select(software => software.ToDto())
            .OrderBy(software => software.Name)
            .ToList();
    }
}
