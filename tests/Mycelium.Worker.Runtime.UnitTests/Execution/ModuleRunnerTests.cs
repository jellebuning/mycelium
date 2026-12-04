using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Runtime.Api;
using Mycelium.Worker.Runtime.Execution;
using Mycelium.Worker.Runtime.UnitTests.TestSupport;
using NSubstitute;

namespace Mycelium.Worker.Runtime.UnitTests.Execution;

[TestFixture]
internal sealed class ModuleRunnerTests
{
    private IWorkerApi _workerApi = null!;
    private IDeviceApiClient _deviceApi = null!;
    private FakeTimeProvider _time = null!;
    private ModuleRunner _runner = null!;

    [SetUp]
    public void SetUp()
    {
        _workerApi = Substitute.For<IWorkerApi>();
        _deviceApi = Substitute.For<IDeviceApiClient>();
        _time = new FakeTimeProvider();
        _runner = new ModuleRunner(_workerApi, _deviceApi, _time, NullLogger<ModuleRunner>.Instance);
    }

    private static JobDefinitionDto Definition(string key, JobKind kind, int timeoutSeconds = 30) =>
        new(key, kind, JobTriggerType.OnCommand, null, timeoutSeconds, true);

    [Test]
    public async Task Collector_success_reports_last_success()
    {
        var collector = new FakeCollector("disk");

        await _runner.RunAsync(collector, Definition("disk", JobKind.Collector), null, CancellationToken.None);

        await _workerApi.Received(1).ReportModuleStatusAsync(
            Arg.Is<ModuleStatusDto>(s => s.Key == "disk" && s.Supported && s.LastSuccessAt != null && s.LastError == null),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Collector_failure_is_isolated_and_visible_in_status()
    {
        var collector = new FakeCollector("disk") { OnCollect = _ => throw new InvalidOperationException("boom") };

        await _runner.RunAsync(collector, Definition("disk", JobKind.Collector), null, CancellationToken.None);

        await _workerApi.Received(1).ReportModuleStatusAsync(
            Arg.Is<ModuleStatusDto>(s => s.LastError == "boom" && s.LastErrorAt != null),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Job_that_reports_its_own_result_sends_nothing_more()
    {
        var job = new FakeJob("restart") { OnRun = _ => Task.FromResult<Error?>(null) };

        await _runner.RunAsync(job, Definition("restart", JobKind.Job), 5, CancellationToken.None);

        await _workerApi.DidNotReceiveWithAnyArgs().ReportRunFailureAsync(default!, default!, default);
    }

    [Test]
    public async Task Job_exception_is_reported_as_failed_run()
    {
        var job = new FakeJob("restart") { OnRun = _ => throw new InvalidOperationException("nope") };

        await _runner.RunAsync(job, Definition("restart", JobKind.Job), 5, CancellationToken.None);

        await _workerApi.Received(1).ReportRunFailureAsync(
            "restart",
            Arg.Is<JobRunEnvelopeDto>(e => e.RunId == 5 && e.Status == JobRunStatus.Failed && e.Error == "nope"),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Job_that_exceeds_its_timeout_ends_as_timed_out()
    {
        var job = new FakeJob("disk-cleanup")
        {
            OnRun = async ct =>
            {
                await Task.Delay(Timeout.Infinite, ct);
                return null;
            }
        };

        var run = _runner.RunAsync(job, Definition("disk-cleanup", JobKind.Job, timeoutSeconds: 10), 7, CancellationToken.None);
        _time.Advance(TimeSpan.FromSeconds(11));
        await run;

        await _workerApi.Received(1).ReportRunFailureAsync(
            "disk-cleanup",
            Arg.Is<JobRunEnvelopeDto>(e => e.RunId == 7 && e.Status == JobRunStatus.TimedOut),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Overlapping_command_run_is_rejected_while_one_is_active()
    {
        var release = new TaskCompletionSource();
        var job = new FakeJob("disk-cleanup") { OnRun = async _ => { await release.Task; return null; } };
        var definition = Definition("disk-cleanup", JobKind.Job);

        var first = _runner.RunAsync(job, definition, 1, CancellationToken.None);
        await _runner.RunAsync(job, definition, 2, CancellationToken.None);
        release.SetResult();
        await first;

        Assert.That(job.Runs, Is.EqualTo(1));
        await _workerApi.Received(1).ReportRunFailureAsync(
            "disk-cleanup",
            Arg.Is<JobRunEnvelopeDto>(e => e.RunId == 2 && e.Status == JobRunStatus.Failed),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Cancellation_of_the_worker_reports_nothing()
    {
        using var cts = new CancellationTokenSource();
        var job = new FakeJob("restart") { OnRun = async ct => { await cts.CancelAsync(); ct.ThrowIfCancellationRequested(); return null; } };

        await _runner.RunAsync(job, Definition("restart", JobKind.Job), 3, cts.Token);

        await _workerApi.DidNotReceiveWithAnyArgs().ReportRunFailureAsync(default!, default!, default);
    }
}
