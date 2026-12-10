using Mycelium.Api.Features.Jobs.UnitTests.TestSupport;
using Mycelium.Api.Features.Jobs.v1.GetPendingRuns;

namespace Mycelium.Api.Features.Jobs.UnitTests.v1.GetPendingRuns;

public class GetPendingRunsValidatorTests
{
    private readonly GetPendingRunsValidator _validator = new(TestHttpContextAccessorFactory.ForDevice(1));

    [Test]
    public void Validate_TheCallingDevice_IsValid() => Assert.That(_validator.Validate(new GetPendingRunsQuery(1)).IsValid, Is.True);

    [Test]
    public void Validate_AnotherDevice_IsInvalid() => Assert.That(_validator.Validate(new GetPendingRunsQuery(2)).IsValid, Is.False);
}
