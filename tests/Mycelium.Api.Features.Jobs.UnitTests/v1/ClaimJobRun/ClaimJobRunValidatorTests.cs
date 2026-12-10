using Mycelium.Api.Features.Jobs.UnitTests.TestSupport;
using Mycelium.Api.Features.Jobs.v1.ClaimJobRun;

namespace Mycelium.Api.Features.Jobs.UnitTests.v1.ClaimJobRun;

public class ClaimJobRunValidatorTests
{
    private readonly ClaimJobRunValidator _validator = new(TestHttpContextAccessorFactory.ForDevice(1));

    [Test]
    public void Validate_TheCallingDevice_IsValid() => Assert.That(_validator.Validate(new ClaimJobRunCommand(1, "disk-cleanup", 5)).IsValid, Is.True);

    [Test]
    public void Validate_AnotherDevice_IsInvalid() => Assert.That(_validator.Validate(new ClaimJobRunCommand(2, "disk-cleanup", 5)).IsValid, Is.False);
}
