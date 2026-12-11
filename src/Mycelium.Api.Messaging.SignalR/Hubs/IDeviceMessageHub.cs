using Mycelium.Contracts.DeviceMessages;

namespace Mycelium.Api.Messaging.SignalR.Hubs;

public interface IDeviceMessageHub
{
    Task RunJobMessage(RunJobMessage runJobMessage);
}
