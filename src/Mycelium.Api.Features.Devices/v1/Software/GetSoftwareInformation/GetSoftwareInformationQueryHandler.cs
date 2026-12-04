using Mediator;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.Dto.Device.Software;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.Software.GetSoftwareInformation;

public sealed class GetSoftwareInformationQueryHandler(IDeviceRepository devices)
    : IQueryHandler<GetSoftwareInformationQuery, Result<List<SoftwareDto>>>
{
    public async ValueTask<Result<List<SoftwareDto>>> Handle(GetSoftwareInformationQuery query, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdWithSoftwareAsync(query.DeviceId, cancellationToken);

        if (device is null)
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {query.DeviceId} was not found.");
        }

        return device.Software
            .Select(software => software.ToDto())
            .OrderBy(software => software.Name)
            .ToList();
    }
}
