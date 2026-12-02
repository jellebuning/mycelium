namespace Mycelium.Contracts.DTO.Device.DiskCleanup;

public sealed record DiskCleanupRunDto(
    int Id,
    int DeviceId,
    DateTime StartedAt,
    DateTime CompletedAt,
    long BytesFreed,
    int FilesDeleted,
    int FilesSkipped,
    List<DiskCleanupTargetDto> Targets,
    List<string> Errors);
