using Mycelium.Contracts.DeviceMessages;

namespace Mycelium.Api.Messaging.Abstractions;

public interface IDeviceMessenger
{
    /// <summary>Tells the device to run a job for an existing run. Returns false when the device is not connected.</summary>
    Task<bool> SendRunJobAsync(int deviceId, RunJobMessage message, CancellationToken cancellationToken = default);
}
