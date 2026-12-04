namespace Mycelium.Worker.Modules.DiskCleanup.Abstractions.Cleaning;

/// <param name="MinimumAge">Files younger than this are never deleted.</param>
/// <param name="JournalRetention">How much journal history the Linux cleaner keeps.</param>
public sealed record DiskCleanupOptions(TimeSpan MinimumAge, TimeSpan JournalRetention);
