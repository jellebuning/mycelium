
namespace Mycelium.Contracts.DTO.Device.Registration;

public class RegisterDeviceRequest
{
    public required Guid OrganisationHash { get; set; }
    public required string Name { get; set; }
}
