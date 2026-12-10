using Mediator;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.Dto.Device.Information;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.Information.UpdateDeviceInformation;

public sealed class UpdateDeviceInformationCommandHandler(IDeviceRepository devices, IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateDeviceInformationCommand, Result<InformationDto>>
{
    public async ValueTask<Result<InformationDto>> Handle(UpdateDeviceInformationCommand command, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdWithInformationAsync(command.DeviceId, cancellationToken);

        if (device is null)
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {command.DeviceId} was not found.");
        }

        var info = command.DeviceInfo;
        device.UpdateInformation(info.DeviceName, new DeviceInformation
        {
            OsName = info.OsName,
            OsVersion = info.OsVersion,
            Version = info.Version,
            ProductName = info.ProductName,
            Processor = info.Processor,
            InstalledRam = info.InstalledRam,
            GraphicsCard = info.GraphicsCard,
            Manufacturer = info.Manufacturer
        });

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return device.ToInformationDto();
    }
}
