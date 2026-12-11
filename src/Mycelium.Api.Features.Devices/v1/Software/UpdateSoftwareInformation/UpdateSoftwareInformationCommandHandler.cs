using Mediator;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.Dto.Device.Software;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.Software.UpdateSoftwareInformation;

public sealed class UpdateSoftwareInformationCommandHandler(IDeviceRepository devices, IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateSoftwareInformationCommand, Result<List<SoftwareDto>>>
{
    public async ValueTask<Result<List<SoftwareDto>>> Handle(UpdateSoftwareInformationCommand command, CancellationToken cancellationToken)
    {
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
