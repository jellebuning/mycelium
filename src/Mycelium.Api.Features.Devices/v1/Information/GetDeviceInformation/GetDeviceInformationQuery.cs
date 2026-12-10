using Mediator;
using Mycelium.Contracts.Dto.Device.Information;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.Information.GetDeviceInformation;

public sealed record GetDeviceInformationQuery(int DeviceId) : IQuery<Result<InformationDto>>;
