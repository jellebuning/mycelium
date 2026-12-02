using Mediator;
using Mycelium.Contracts.DTO.Device.Information;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.UpdateDeviceInformation;

public sealed record UpdateDeviceInformationCommand(int DeviceId, InformationDto DeviceInfo) : ICommand<Result<InformationDto>>;
