using FluentValidation;
using Mycelium.Api.Features.Devices.v1.PingDevice;
using Mycelium.Api.Features.Devices.v1.ReportDiskCleanupResult;
using Mycelium.Api.Features.Devices.v1.UpdateDeviceInformation;
using Mycelium.Api.Features.Devices.v1.UpdateDisks;
using Mycelium.Api.Features.Devices.v1.UpdateSecurityInformation;
using Mycelium.Api.Features.Devices.v1.UpdateSoftwareInformation;
using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.Common;

public class DeviceSelfAccessValidatorTests
{
    private static IEnumerable<TestCaseData> CommandsForAnotherDevice()
    {
        var accessor = TestHttpContextAccessorFactory.ForDevice(1);

        yield return new TestCaseData(new PingDeviceValidator(accessor), new PingDeviceCommand(2)).SetName("PingDevice");
        yield return new TestCaseData(new ReportDiskCleanupResultValidator(accessor), new ReportDiskCleanupResultCommand(2, null!)).SetName("ReportDiskCleanupResult");
        yield return new TestCaseData(new UpdateDeviceInformationValidator(accessor), new UpdateDeviceInformationCommand(2, null!)).SetName("UpdateDeviceInformation");
        yield return new TestCaseData(new UpdateDisksValidator(accessor), new UpdateDisksCommand(2, [])).SetName("UpdateDisks");
        yield return new TestCaseData(new UpdateSecurityInformationValidator(accessor), new UpdateSecurityInformationCommand(2, null!)).SetName("UpdateSecurityInformation");
        yield return new TestCaseData(new UpdateSoftwareInformationValidator(accessor), new UpdateSoftwareInformationCommand(2, [])).SetName("UpdateSoftwareInformation");
    }

    [TestCaseSource(nameof(CommandsForAnotherDevice))]
    public void CommandForAnotherDevice_FailsWithOnlyTheForbiddenError(IValidator validator, object command)
    {
        var result = validator.Validate(new ValidationContext<object>(command));

        var failure = result.Errors.Single();
        Assert.That(((Error)failure.CustomState).Type, Is.EqualTo(ErrorType.Forbidden));
    }
}
