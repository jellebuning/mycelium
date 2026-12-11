namespace Mycelium.Api.Features.Devices.v1.Devices.GetAllDevices.Dto;

public sealed class DevicesResponse
{
    public Guid OrganisationHash { get; set; }
    public int ActiveDevices { get; set; }
    public int TotalDevices { get; set; }
    public List<DeviceSummaryDto> Devices { get; set; } = [];
}
