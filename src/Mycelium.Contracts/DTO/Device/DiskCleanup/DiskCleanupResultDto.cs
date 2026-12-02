namespace Mycelium.Contracts.DTO.Device.DiskCleanup;

public sealed record DiskCleanupResultDto(
    DateTime StartedAt,
    DateTime CompletedAt,
    List<DiskCleanupTargetDto> Targets,
    List<string> Errors);
