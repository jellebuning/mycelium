using Mediator;
using Mycelium.Contracts.Dto.Device.Information;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.Information.UpdateDeviceInformation;

public sealed record UpdateDeviceInformationCommand(int DeviceId, InformationDto DeviceInfo) : ICommand<Result<InformationDto>>;
