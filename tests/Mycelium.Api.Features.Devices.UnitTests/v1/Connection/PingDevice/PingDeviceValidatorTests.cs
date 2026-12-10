using Mycelium.Api.Features.Devices.v1.Connection.PingDevice;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Connection.PingDevice;

public class PingDeviceValidatorTests
{
    private static PingDeviceValidator ValidatorFor(int deviceId) => new(TestHttpContextAccessorFactory.ForDevice(deviceId));

    [Test]
    public void Validate_DeviceIdZero_IsInvalid()
    {
        var result = ValidatorFor(0).Validate(new PingDeviceCommand(0));

        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    public void Validate_DeviceIdNegative_IsInvalid()
    {
        var result = ValidatorFor(-1).Validate(new PingDeviceCommand(-1));

        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    public void Validate_DeviceIdPositive_IsValid()
    {
        var result = ValidatorFor(1).Validate(new PingDeviceCommand(1));

        Assert.That(result.IsValid, Is.True);
    }
}
