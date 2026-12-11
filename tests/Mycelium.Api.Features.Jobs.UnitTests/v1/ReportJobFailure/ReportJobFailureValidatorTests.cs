using Mycelium.Api.Features.Jobs.UnitTests.TestSupport;
using Mycelium.Api.Features.Jobs.v1.ReportJobFailure;
using Mycelium.Contracts.Dto.Device.Jobs;

namespace Mycelium.Api.Features.Jobs.UnitTests.v1.ReportJobFailure;

public class ReportJobFailureValidatorTests
{
    private static readonly DateTime Started = new(2026, 12, 3, 10, 0, 0, DateTimeKind.Utc);
    private readonly ReportJobFailureValidator _validator = new(TestHttpContextAccessorFactory.ForDevice(1));

    private static ReportJobFailureCommand Command(int deviceId = 1, string key = "disk-cleanup", JobRunStatus status = JobRunStatus.Failed, int completedAfterSeconds = 5) =>
        new(deviceId, key, new JobRunEnvelopeDto(null, status, Started, Started.AddSeconds(completedAfterSeconds), "boom"));

    [Test]
    public void Validate_FailedRun_IsValid() => Assert.That(_validator.Validate(Command()).IsValid, Is.True);

    [Test]
    public void Validate_TimedOutRun_IsValid() => Assert.That(_validator.Validate(Command(status: JobRunStatus.TimedOut)).IsValid, Is.True);

    [TestCase(JobRunStatus.Succeeded)]
    [TestCase(JobRunStatus.Pending)]
    [TestCase(JobRunStatus.Running)]
    public void Validate_OtherStatuses_AreInvalid(JobRunStatus status) =>
        Assert.That(_validator.Validate(Command(status: status)).IsValid, Is.False);

    [Test]
    public void Validate_OtherDevice_IsInvalid() => Assert.That(_validator.Validate(Command(deviceId: 2)).IsValid, Is.False);

    [TestCase("nope")]
    [TestCase("disk")]
    public void Validate_UnknownKeyOrCollector_IsInvalid(string key) => Assert.That(_validator.Validate(Command(key: key)).IsValid, Is.False);

    [Test]
    public void Validate_CompletedBeforeStarted_IsInvalid() => Assert.That(_validator.Validate(Command(completedAfterSeconds: -1)).IsValid, Is.False);
}
