using Mycelium.Contracts.DTO.Device.DiskCleanup;
using Mycelium.Contracts.DeviceMessages;

namespace Mycelium.WorkerService.Core.DiskCleanup;

public sealed record DiskCleanupReport(List<DiskCleanupTargetDto> Targets, List<string> Errors);

public interface IDiskCleaner
{
    Task<DiskCleanupReport> Clean(DiskCleanupMessage message, CancellationToken cancellationToken);
}
