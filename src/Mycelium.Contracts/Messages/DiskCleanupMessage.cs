namespace Mycelium.Contracts.DeviceMessages;

public sealed record DiskCleanupMessage(TimeSpan MinimumAge, TimeSpan JournalRetention);
