
namespace Mycelium.Contracts.Dto.Device.Registration;

public class RegisterDeviceRequest
{
    public required Guid OrganisationHash { get; set; }
    public required string Name { get; set; }
}
