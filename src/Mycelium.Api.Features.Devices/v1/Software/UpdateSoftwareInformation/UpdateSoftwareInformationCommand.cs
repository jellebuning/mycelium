using Mediator;
using Mycelium.Contracts.Dto.Device.Software;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.Software.UpdateSoftwareInformation;

public sealed record UpdateSoftwareInformationCommand(int DeviceId, List<SoftwareDto> Software) : ICommand<Result<List<SoftwareDto>>>;
