using Mycelium.Api.Persistence.Entities;
using JobDefinitionDto = Mycelium.Contracts.Dto.Device.Jobs.JobDefinitionDto;
using JobTriggerType = Mycelium.Contracts.Dto.Device.Jobs.JobTriggerType;
using ContractJobKind = Mycelium.Contracts.Dto.Device.Jobs.JobKind;

namespace Mycelium.Api.Features.Jobs.Common;

public static class JobDefinitionMapper
{
    /// <summary>The definition a device actually runs: the organisation default with the device override applied (null inherits).</summary>
    public static JobDefinitionDto ToEffectiveDto(this JobDefinition definition, DeviceJobOverride? deviceOverride) => new(
        definition.Key,
        definition.Kind.ToDto(),
        definition.Triggers.ToDto(),
        deviceOverride?.Cron ?? definition.Cron,
        deviceOverride?.TimeoutSeconds ?? definition.TimeoutSeconds,
        deviceOverride?.Enabled ?? definition.Enabled);

    public static JobTriggers ToTriggers(this JobTriggerType triggers)
    {
        var result = JobTriggers.None;
        if (triggers.HasFlag(JobTriggerType.OnStartup))
        {
            result |= JobTriggers.OnStartup;
        }

        if (triggers.HasFlag(JobTriggerType.Scheduled))
        {
            result |= JobTriggers.Scheduled;
        }

        if (triggers.HasFlag(JobTriggerType.OnCommand))
        {
            result |= JobTriggers.OnCommand;
        }

        return result;
    }

    public static ContractJobKind ToDto(this JobKind kind) => kind switch
    {
        JobKind.Collector => ContractJobKind.Collector,
        JobKind.Job => ContractJobKind.Job,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
    };

    public static JobTriggerType ToDto(this JobTriggers triggers)
    {
        var result = JobTriggerType.None;
        if (triggers.HasFlag(JobTriggers.OnStartup))
        {
            result |= JobTriggerType.OnStartup;
        }

        if (triggers.HasFlag(JobTriggers.Scheduled))
        {
            result |= JobTriggerType.Scheduled;
        }

        if (triggers.HasFlag(JobTriggers.OnCommand))
        {
            result |= JobTriggerType.OnCommand;
        }

        return result;
    }
}
