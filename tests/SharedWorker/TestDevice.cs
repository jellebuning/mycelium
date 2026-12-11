using Mycelium.Worker.Abstractions.Api;
using NSubstitute;

namespace Mycelium.Worker.Testing;

internal static class TestDevice
{
    public static IDeviceIdentity Identity(int deviceId = 7)
    {
        var identity = Substitute.For<IDeviceIdentity>();
        identity.DeviceId.Returns(deviceId);
        return identity;
    }
}
