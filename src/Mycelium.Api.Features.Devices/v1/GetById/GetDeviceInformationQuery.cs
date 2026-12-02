using Mediator;
using Mycelium.Contracts.DTO.Device.Information;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.GetById;

public sealed record GetDeviceInformationQuery(int DeviceId) : IQuery<Result<InformationDto>>;
