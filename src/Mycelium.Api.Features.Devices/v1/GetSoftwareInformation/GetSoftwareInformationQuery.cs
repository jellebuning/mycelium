using Mediator;
using Mycelium.Contracts.Dto.Device.Software;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.GetSoftwareInformation;

public sealed record GetSoftwareInformationQuery(int DeviceId) : IQuery<Result<List<SoftwareDto>>>;
