namespace Mycelium.Api.Features.Devices.v1.Devices.GetAllDevices.Dto;

public sealed class DeviceSummaryDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime LastActive { get; set; }
}
