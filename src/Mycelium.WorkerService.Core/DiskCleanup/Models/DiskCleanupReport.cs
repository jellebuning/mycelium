using Mycelium.Contracts.Dto.Device.DiskCleanup;

namespace Mycelium.WorkerService.Core.DiskCleanup.Models;

public sealed record DiskCleanupReport(List<DiskCleanupTargetDto> Targets);
