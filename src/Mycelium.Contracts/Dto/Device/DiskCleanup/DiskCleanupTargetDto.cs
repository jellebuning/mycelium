namespace Mycelium.Contracts.Dto.Device.DiskCleanup;

public sealed record DiskCleanupTargetDto(string Target, long BytesFreed, int FilesDeleted, int FilesSkipped, List<string> Errors);
