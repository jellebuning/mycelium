using Mycelium.Contracts.Dto.Device.Information;

namespace Mycelium.Worker.Modules.DeviceInfo.Abstractions.Reading;

/// <summary>Reads the hardware and OS information of the current OS. One implementation per supported platform.</summary>
public interface IDeviceInfoReader
{
    InformationDto Read();
}
