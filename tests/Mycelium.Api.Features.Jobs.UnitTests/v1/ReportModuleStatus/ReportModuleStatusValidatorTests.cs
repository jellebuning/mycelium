using Mycelium.Api.Features.Jobs.UnitTests.TestSupport;
using Mycelium.Api.Features.Jobs.v1.ReportModuleStatus;
using Mycelium.Contracts.Dto.Device.Jobs;

namespace Mycelium.Api.Features.Jobs.UnitTests.v1.ReportModuleStatus;

public class ReportModuleStatusValidatorTests
{
    private readonly ReportModuleStatusValidator _validator = new(TestHttpContextAccessorFactory.ForDevice(1));

    private static ReportModuleStatusCommand Command(int deviceId = 1, string key = "disk", string bodyKey = "disk") =>
        new(deviceId, key, new ModuleStatusDto(bodyKey, true, null, null, null));

    [Test]
    public void Validate_KnownModuleOfTheCallingDevice_IsValid() => Assert.That(_validator.Validate(Command()).IsValid, Is.True);

    [Test]
    public void Validate_OtherDevice_IsInvalid() => Assert.That(_validator.Validate(Command(deviceId: 2)).IsValid, Is.False);

    [Test]
    public void Validate_UnknownModule_IsInvalid() => Assert.That(_validator.Validate(Command(key: "nope", bodyKey: "nope")).IsValid, Is.False);

    [Test]
    public void Validate_BodyForAnotherModule_IsInvalid() => Assert.That(_validator.Validate(Command(bodyKey: "software")).IsValid, Is.False);
}
