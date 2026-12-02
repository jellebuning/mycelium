using Mediator;
using Mycelium.Contracts.DTO.Device.Commands;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.DiskCleanup;

public sealed record DiskCleanupCommand(int DeviceId, int UserId, int? MinimumAgeHours, int? JournalRetentionDays) : ICommand<Result<DeviceCommandDto>>;
