using Mycelium.Api.Features.Devices.v1.Disks.ReportDiskCleanupResult;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Contracts.Dto.Device.Jobs;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Disks.ReportDiskCleanupResult;

public class ReportDiskCleanupResultValidatorTests
{
    private static readonly DateTime Started = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
    private readonly ReportDiskCleanupResultValidator validator = new(TestHttpContextAccessorFactory.ForDevice(1));

    private static ReportDiskCleanupResultCommand Command(DateTime completed, DiskCleanupResultDto? result) =>
        new(1, new JobRunReportDto<DiskCleanupResultDto>(null, Started, completed, result!));

    [Test]
    public void Validate_ValidResult_IsValid()
    {
        var command = Command(Started.AddMinutes(1), new DiskCleanupResultDto([new DiskCleanupTargetDto("/tmp", 1, 1, 0, [])]));

        Assert.That(validator.Validate(command).IsValid, Is.True);
    }

    [Test]
    public void Validate_CompletedBeforeStarted_IsInvalid()
    {
        var command = Command(Started.AddMinutes(-1), new DiskCleanupResultDto([]));

        Assert.That(validator.Validate(command).IsValid, Is.False);
    }

    [Test]
    public void Validate_MissingResult_IsInvalidWithoutThrowing()
    {
        Assert.That(validator.Validate(Command(Started, null)).IsValid, Is.False);
    }

    [Test]
    public void Validate_NullTargets_IsInvalidWithoutThrowing()
    {
        Assert.That(validator.Validate(Command(Started, new DiskCleanupResultDto(null!))).IsValid, Is.False);
    }

    [Test]
    public void Validate_NullTargetElement_IsInvalidWithoutThrowing()
    {
        Assert.That(validator.Validate(Command(Started, new DiskCleanupResultDto([null!]))).IsValid, Is.False);
    }

    [Test]
    public void Validate_TargetWithoutAName_IsInvalid()
    {
        Assert.That(validator.Validate(Command(Started, new DiskCleanupResultDto([new DiskCleanupTargetDto(" ", 0, 0, 0, [])]))).IsValid, Is.False);
    }

    [Test]
    public void Validate_NegativeTargetCounts_IsInvalid()
    {
        Assert.That(validator.Validate(Command(Started, new DiskCleanupResultDto([new DiskCleanupTargetDto("/tmp", -1, 0, 0, [])]))).IsValid, Is.False);
    }
}
