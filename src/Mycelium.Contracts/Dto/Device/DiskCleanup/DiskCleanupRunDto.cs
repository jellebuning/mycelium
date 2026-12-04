using Mycelium.Contracts.Dto.Device.Jobs;

namespace Mycelium.Contracts.Dto.Device.DiskCleanup;

public sealed record DiskCleanupRunDto(
    int Id,
    int DeviceId,
    DateTime StartedAt,
    DateTime? CompletedAt,
    JobRunStatus Status,
    string? Error,
    long BytesFreed,
    int FilesDeleted,
    int FilesSkipped,
    List<DiskCleanupTargetDto> Targets);
