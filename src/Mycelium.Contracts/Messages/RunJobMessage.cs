namespace Mycelium.Contracts.DeviceMessages;

/// <summary>The single command the API sends to a device: run the job with this key for the given run.</summary>
public sealed record RunJobMessage(int RunId, string JobKey);
