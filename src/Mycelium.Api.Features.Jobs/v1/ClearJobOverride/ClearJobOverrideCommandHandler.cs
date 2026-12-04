using Mediator;
using Mycelium.Api.Features.Jobs.Common;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.ClearJobOverride;

public sealed class ClearJobOverrideCommandHandler(
    IDeviceRepository devices,
    IDeviceJobOverrideRepository overrides,
    JobDefinitionResolver resolver,
    IUnitOfWork unitOfWork)
    : ICommandHandler<ClearJobOverrideCommand, Result<JobDefinitionDto>>
{
    public async ValueTask<Result<JobDefinitionDto>> Handle(ClearJobOverrideCommand command, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(command.DeviceId, cancellationToken);
        if (device is null)
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {command.DeviceId} was not found.");
        }

        var deviceOverride = await overrides.GetAsync(device.Id, command.Key, cancellationToken);
        if (deviceOverride is not null)
        {
            overrides.Remove(deviceOverride);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var effective = await resolver.GetEffectiveDefinitionsAsync(device.OrganisationId, device.Id, cancellationToken);
        var definition = effective.FirstOrDefault(d => d.Key == command.Key);
        if (definition is null)
        {
            return Error.NotFound("Job.NotFound", $"Job '{command.Key}' does not exist.");
        }

        return definition;
    }
}
