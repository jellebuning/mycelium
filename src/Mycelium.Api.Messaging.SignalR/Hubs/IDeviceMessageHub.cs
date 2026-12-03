using Mycelium.Contracts.DeviceMessages;

namespace Mycelium.Api.Messaging.SignalR.Hubs;

public interface IDeviceMessageHub
{
    Task RestartDeviceMessage(RestartDeviceMessage restartDeviceMessage);
    Task SecurityScanMessage(SecurityScanMessage securityScanMessage);
    Task DiskCleanupMessage(DiskCleanupMessage diskCleanupMessage);
    Task<RemoteAccessResponseMessage> RemoteAccessMessage(RemoteAccessMessage remoteAccessMessage);
}
