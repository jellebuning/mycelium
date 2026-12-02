namespace Mycelium.Contracts.DTO.Device.DiskCleanup;

public sealed record DiskCleanupTargetDto(string Target, long BytesFreed, int FilesDeleted, int FilesSkipped);
