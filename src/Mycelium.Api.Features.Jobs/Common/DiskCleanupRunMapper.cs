using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.Dto.Device.DiskCleanup;

namespace Mycelium.Api.Features.Jobs.Common;

public static class DiskCleanupRunMapper
{
    extension(DiskCleanupRun run)
    {
        public DiskCleanupRunDto ToDto() => new(
            run.Id,
            run.DeviceId,
            run.StartedAt,
            run.CompletedAt,
            run.Status.ToDto(),
            run.Error,
            run.BytesFreed,
            run.FilesDeleted,
            run.FilesSkipped,
            run.Targets.Select(target => new DiskCleanupTargetDto(target.Target, target.BytesFreed, target.FilesDeleted, target.FilesSkipped, target.Errors)).ToList());
    }
}
