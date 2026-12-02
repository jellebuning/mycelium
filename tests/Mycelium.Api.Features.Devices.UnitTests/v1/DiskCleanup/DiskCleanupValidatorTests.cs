using Mycelium.Api.Features.Devices.v1.DiskCleanup;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.DiskCleanup;

public class DiskCleanupValidatorTests
{
    private readonly DiskCleanupValidator validator = new();

    [Test]
    public void Validate_NoOptions_IsValid()
    {
        Assert.That(validator.Validate(new DiskCleanupCommand(1, 1, null, null)).IsValid, Is.True);
    }

    [TestCase(1)]
    [TestCase(24)]
    [TestCase(8760)]
    public void Validate_MinimumAgeInRange_IsValid(int hours)
    {
        Assert.That(validator.Validate(new DiskCleanupCommand(1, 1, hours, null)).IsValid, Is.True);
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(8761)]
    public void Validate_MinimumAgeOutOfRange_IsInvalid(int hours)
    {
        Assert.That(validator.Validate(new DiskCleanupCommand(1, 1, hours, null)).IsValid, Is.False);
    }

    [TestCase(1)]
    [TestCase(365)]
    public void Validate_JournalRetentionInRange_IsValid(int days)
    {
        Assert.That(validator.Validate(new DiskCleanupCommand(1, 1, null, days)).IsValid, Is.True);
    }

    [TestCase(0)]
    [TestCase(366)]
    public void Validate_JournalRetentionOutOfRange_IsInvalid(int days)
    {
        Assert.That(validator.Validate(new DiskCleanupCommand(1, 1, null, days)).IsValid, Is.False);
    }
}
