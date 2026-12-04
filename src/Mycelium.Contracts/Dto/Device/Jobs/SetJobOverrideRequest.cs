namespace Mycelium.Contracts.Dto.Device.Jobs;

/// <summary>Per-device override of an organisation default. A null value inherits the default.</summary>
public sealed record SetJobOverrideRequest(bool? Enabled, string? Cron, int? TimeoutSeconds);
