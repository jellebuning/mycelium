namespace Mycelium.Contracts.Dto.Device.Jobs;

public sealed record UpdateJobDefinitionRequest(JobTriggerType Triggers, string? Cron, int TimeoutSeconds, bool Enabled);
