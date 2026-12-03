namespace Mycelium.Api.Features.Devices.v1.DiskCleanup;

public sealed record DiskCleanupRequest(int? MinimumAgeHours, int? JournalRetentionDays);
