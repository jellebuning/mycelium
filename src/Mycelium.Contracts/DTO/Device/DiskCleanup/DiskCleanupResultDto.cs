namespace Mycelium.Contracts.Dto.Device.DiskCleanup;

public sealed record DiskCleanupResultDto(
    DateTime StartedAt,
    DateTime CompletedAt,
    List<DiskCleanupTargetDto> Targets);
