using Mediator;
using Mycelium.Api.Features.Jobs.Common;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.GetDeviceJobs;

public sealed class GetDeviceJobsQueryHandler(IDeviceRepository devices, JobDefinitionResolver resolver)
    : IQueryHandler<GetDeviceJobsQuery, Result<List<JobDefinitionDto>>>
{
    public async ValueTask<Result<List<JobDefinitionDto>>> Handle(GetDeviceJobsQuery query, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(query.DeviceId, cancellationToken);
        if (device is null)
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {query.DeviceId} was not found.");
        }

        return await resolver.GetEffectiveDefinitionsAsync(device.OrganisationId, device.Id, cancellationToken);
    }
}
