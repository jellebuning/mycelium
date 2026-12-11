namespace Mycelium.Worker.Abstractions.Api;

/// <summary>The id the API gave this device. Throws until the device is registered, so read it when a call is made and not before.</summary>
public interface IDeviceIdentity
{
    int DeviceId { get; }
}
