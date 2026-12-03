using Mycelium.Api.Features.Devices.v1.ReportDiskCleanupResult;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.ReportDiskCleanupResult;

public class ReportDiskCleanupResultValidatorTests
{
    private static readonly DateTime Started = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
    private readonly ReportDiskCleanupResultValidator validator = new(TestHttpContextAccessorFactory.ForDevice(1));

    [Test]
    public void Validate_ValidResult_IsValid()
    {
        var command = new ReportDiskCleanupResultCommand(1, new DiskCleanupResultDto(Started, Started.AddMinutes(1), [new DiskCleanupTargetDto("/tmp", 1, 1, 0, [])]));

        Assert.That(validator.Validate(command).IsValid, Is.True);
    }

    [Test]
    public void Validate_CompletedBeforeStarted_IsInvalid()
    {
        var command = new ReportDiskCleanupResultCommand(1, new DiskCleanupResultDto(Started, Started.AddMinutes(-1), []));

        Assert.That(validator.Validate(command).IsValid, Is.False);
    }

    [Test]
    public void Validate_NullTargets_IsInvalidWithoutThrowing()
    {
        var command = new ReportDiskCleanupResultCommand(1, new DiskCleanupResultDto(Started, Started, null!));

        Assert.That(validator.Validate(command).IsValid, Is.False);
    }

    [Test]
    public void Validate_NullTargetElement_IsInvalidWithoutThrowing()
    {
        var command = new ReportDiskCleanupResultCommand(1, new DiskCleanupResultDto(Started, Started, [null!]));

        Assert.That(validator.Validate(command).IsValid, Is.False);
    }

    [Test]
    public void Validate_TargetWithoutAName_IsInvalid()
    {
        var command = new ReportDiskCleanupResultCommand(1, new DiskCleanupResultDto(Started, Started, [new DiskCleanupTargetDto(" ", 0, 0, 0, [])]));

        Assert.That(validator.Validate(command).IsValid, Is.False);
    }

    [Test]
    public void Validate_NegativeTargetCounts_IsInvalid()
    {
        var command = new ReportDiskCleanupResultCommand(1, new DiskCleanupResultDto(Started, Started, [new DiskCleanupTargetDto("/tmp", -1, 0, 0, [])]));

        Assert.That(validator.Validate(command).IsValid, Is.False);
    }
}
