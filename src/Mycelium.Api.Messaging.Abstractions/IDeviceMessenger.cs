using Mycelium.Contracts.DeviceMessages;

namespace Mycelium.Api.Messaging.Abstractions;

public interface IDeviceMessenger
{
    Task<bool> SendSecurityScanRequestAsync(int deviceId, CancellationToken cancellationToken = default);
    Task<bool> SendRestartRequestAsync(int deviceId, CancellationToken cancellationToken = default);
    Task<bool> SendDiskCleanupRequestAsync(int deviceId, DiskCleanupMessage message, CancellationToken cancellationToken = default);
    Task<bool> SendRemoteAccessRequestAsync(int deviceId, CancellationToken cancellationToken = default);
}
