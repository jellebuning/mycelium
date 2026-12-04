using Mycelium.Contracts.Dto.Device.DiskCleanup;

namespace Mycelium.Worker.Modules.DiskCleanup.Abstractions.Cleaning;

/// <summary>Platform strategy that cleans the temporary locations of one OS.</summary>
public interface IDiskCleaner
{
    Task<DiskCleanupResultDto> Clean(DiskCleanupOptions options, CancellationToken cancellationToken);
}
