using Mediator;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.Dto.Device.Disks;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.Disks.GetDisks;

public sealed class GetDisksQueryHandler(IDeviceRepository devices)
    : IQueryHandler<GetDisksQuery, Result<List<DiskDto>>>
{
    public async ValueTask<Result<List<DiskDto>>> Handle(GetDisksQuery query, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdWithDisksAsync(query.DeviceId, cancellationToken);

        if (device is null)
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {query.DeviceId} was not found.");
        }

        return device.Disks.Select(disk => disk.ToDto()).ToList();
    }
}
