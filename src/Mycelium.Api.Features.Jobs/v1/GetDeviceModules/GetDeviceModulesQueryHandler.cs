using Mediator;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.GetDeviceModules;

public sealed class GetDeviceModulesQueryHandler(IDeviceRepository devices, IModuleStatusRepository statuses)
    : IQueryHandler<GetDeviceModulesQuery, Result<List<ModuleStatusDto>>>
{
    public async ValueTask<Result<List<ModuleStatusDto>>> Handle(GetDeviceModulesQuery query, CancellationToken cancellationToken)
    {
        if (!await devices.ExistsByIdAsync(query.DeviceId, cancellationToken))
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {query.DeviceId} was not found.");
        }

        var all = await statuses.GetByDeviceAsync(query.DeviceId, cancellationToken);
        return all
            .OrderBy(status => status.Key)
            .Select(status => new ModuleStatusDto(status.Key, status.Supported, status.LastSuccessAt, status.LastErrorAt, status.LastError))
            .ToList();
    }
}
