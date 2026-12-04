namespace Mycelium.Contracts.Dto.Device.Jobs;

public sealed record JobRunStartedDto(int RunId, int DeviceId, string JobKey, DateTime RequestedAt);
