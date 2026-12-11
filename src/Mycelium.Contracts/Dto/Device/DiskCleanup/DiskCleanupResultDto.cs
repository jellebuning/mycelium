namespace Mycelium.Contracts.Dto.Device.DiskCleanup;

/// <summary>The typed result of a disk cleanup run. Timing and run id travel in the surrounding job run report.</summary>
public sealed record DiskCleanupResultDto(List<DiskCleanupTargetDto> Targets);
