using Microsoft.Extensions.Time.Testing;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Runtime.UnitTests.TestSupport;
using NSubstitute;

namespace Mycelium.Worker.Runtime.UnitTests.Jobs;

[TestFixture]
internal sealed class JobTests
{
    private IDeviceApiClient _api = null!;
    private FakeTimeProvider _time = null!;
    private JobContext _context = null!;

    [SetUp]
    public void SetUp()
    {
        _api = Substitute.For<IDeviceApiClient>();
        _time = new FakeTimeProvider();
        _context = new JobContext(12, _time.GetUtcNow().UtcDateTime);
    }

    [Test]
    public async Task Success_posts_the_result_with_the_run_envelope_to_the_result_path()
    {
        var job = new TestJob(new TestResult(3), _api, _time);
        _time.Advance(TimeSpan.FromSeconds(5));

        var error = await job.ExecuteAsync(_context, CancellationToken.None);

        Assert.That(error, Is.Null);
        await _api.Received(1).PostAsync(
            "test/result",
            Arg.Is<JobRunReportDto<TestResult>>(r => r.RunId == 12 && r.Result.Count == 3 && r.CompletedAt - r.StartedAt == TimeSpan.FromSeconds(5)),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Error_is_returned_and_nothing_is_posted()
    {
        var job = new TestJob(Error.Failure("Test.Broken", "it broke"), _api, _time);

        var error = await job.ExecuteAsync(_context, CancellationToken.None);

        Assert.That(error?.Code, Is.EqualTo("Test.Broken"));
        await _api.DidNotReceiveWithAnyArgs().PostAsync<JobRunReportDto<TestResult>>(default!, default!, default);
    }
}
