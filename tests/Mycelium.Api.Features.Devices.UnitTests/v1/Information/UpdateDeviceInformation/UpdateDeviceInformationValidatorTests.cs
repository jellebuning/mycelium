using Mycelium.Api.Features.Devices.v1.Information.UpdateDeviceInformation;
using Mycelium.Contracts.Dto.Device.Information;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Information.UpdateDeviceInformation;

public class UpdateDeviceInformationValidatorTests
{
    private static UpdateDeviceInformationValidator ValidatorFor(int deviceId) => new(TestHttpContextAccessorFactory.ForDevice(deviceId));

    [Test]
    public void Validate_DeviceIdZero_IsInvalid()
    {
        var result = ValidatorFor(0).Validate(new UpdateDeviceInformationCommand(0, new InformationDto()));

        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    public void Validate_DeviceInfoNull_IsInvalid()
    {
        var result = ValidatorFor(1).Validate(new UpdateDeviceInformationCommand(1, null!));

        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = ValidatorFor(1).Validate(new UpdateDeviceInformationCommand(1, new InformationDto()));

        Assert.That(result.IsValid, Is.True);
    }
}
