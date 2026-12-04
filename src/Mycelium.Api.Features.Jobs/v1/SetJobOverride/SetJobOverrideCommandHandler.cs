using Mediator;
using Mycelium.Api.Features.Jobs.Common;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.SetJobOverride;

public sealed class SetJobOverrideCommandHandler(
    IDeviceRepository devices,
    IDeviceJobOverrideRepository overrides,
    JobDefinitionResolver resolver,
    IUnitOfWork unitOfWork)
    : ICommandHandler<SetJobOverrideCommand, Result<JobDefinitionDto>>
{
    public async ValueTask<Result<JobDefinitionDto>> Handle(SetJobOverrideCommand command, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(command.DeviceId, cancellationToken);
        if (device is null)
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {command.DeviceId} was not found.");
        }

        var request = command.Request;
        var deviceOverride = await overrides.GetAsync(device.Id, command.Key, cancellationToken);
        if (deviceOverride is null)
        {
            deviceOverride = new DeviceJobOverride { DeviceId = device.Id, Key = command.Key };
            await overrides.AddAsync(deviceOverride, cancellationToken);
        }

        deviceOverride.Enabled = request.Enabled;
        deviceOverride.Cron = request.Cron;
        deviceOverride.TimeoutSeconds = request.TimeoutSeconds;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var effective = await resolver.GetEffectiveDefinitionsAsync(device.OrganisationId, device.Id, cancellationToken);
        return effective.First(definition => definition.Key == command.Key);
    }
}
