namespace Mycelium.Contracts.Dto.Device.Jobs;

/// <summary>The effective definition for one device: the organisation default merged with the device override.</summary>
public sealed record JobDefinitionDto(
    string Key,
    JobKind Kind,
    JobTriggerType Triggers,
    string? Cron,
    int TimeoutSeconds,
    bool Enabled);
