using Mycelium.Contracts.DeviceMessages;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.WorkerService.Core.DiskCleanup.Models;

namespace Mycelium.WorkerService.Core.DiskCleanup;

public interface IDiskCleaner
{
    Task<DiskCleanupReport> Clean(DiskCleanupMessage message, CancellationToken cancellationToken);
}
