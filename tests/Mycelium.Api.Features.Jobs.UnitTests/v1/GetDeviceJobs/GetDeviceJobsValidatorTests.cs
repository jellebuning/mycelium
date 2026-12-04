using Mycelium.Api.Features.Jobs.UnitTests.TestSupport;
using Mycelium.Api.Features.Jobs.v1.GetDeviceJobs;

namespace Mycelium.Api.Features.Jobs.UnitTests.v1.GetDeviceJobs;

public class GetDeviceJobsValidatorTests
{
    private readonly GetDeviceJobsValidator _validator = new(TestHttpContextAccessorFactory.ForDevice(1));

    [Test]
    public void Validate_CallingDevice_IsValid() => Assert.That(_validator.Validate(new GetDeviceJobsQuery(1)).IsValid, Is.True);

    [Test]
    public void Validate_OtherDevice_IsInvalid() => Assert.That(_validator.Validate(new GetDeviceJobsQuery(2)).IsValid, Is.False);
}
