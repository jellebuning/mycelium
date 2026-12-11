using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Runtime.Api;
using Mycelium.Worker.Runtime.Execution;
using Mycelium.Worker.Runtime.UnitTests.TestSupport;
using NSubstitute;

namespace Mycelium.Worker.Runtime.UnitTests.Execution;

[TestFixture]
internal sealed class ModuleRunnerTests
{
    private IModuleStatusApi _moduleStatusApi = null!;
    private IJobRunsApi _jobRunsApi = null!;
    private FakeTimeProvider _time = null!;

    [SetUp]
    public void SetUp()
    {
        _moduleStatusApi = Substitute.For<IModuleStatusApi>();
        _jobRunsApi = Substitute.For<IJobRunsApi>();
        _time = new FakeTimeProvider();
    }

    private ModuleRunner Runner(params IWorkerModule[] modules) =>
        new(modules, _moduleStatusApi, _jobRunsApi, _time, NullLogger<ModuleRunner>.Instance);

    private static JobDefinitionDto Definition(string key, JobKind kind, int timeoutSeconds = 30) =>
        new(key, kind, JobTriggerType.OnCommand, null, timeoutSeconds, true);

    [Test]
    public async Task Collector_success_reports_last_success()
    {
        var collector = new FakeCollector("disk");

        await Runner(collector).RunAsync(collector, Definition("disk", JobKind.Collector), null, CancellationToken.None);

        await _moduleStatusApi.Received(1).ReportAsync(
            Arg.Is<ModuleStatusDto>(s => s.Key == "disk" && s.Supported && s.LastSuccessAt != null && s.LastError == null),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Collector_failure_is_isolated_and_visible_in_status()
    {
        var collector = new FakeCollector("disk") { OnCollect = _ => throw new InvalidOperationException("boom") };

        await Runner(collector).RunAsync(collector, Definition("disk", JobKind.Collector), null, CancellationToken.None);

        await _moduleStatusApi.Received(1).ReportAsync(
            Arg.Is<ModuleStatusDto>(s => s.LastError == "boom" && s.LastErrorAt != null),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Job_result_is_posted_with_the_run_id_and_timing()
    {
        var result = new RestartResultDto();
        var job = new FakeJob("restart") { OnRun = _ => Task.FromResult<object>(result) };

        await Runner(job).RunAsync(job, Definition("restart", JobKind.Job), 5, CancellationToken.None);

        await _jobRunsApi.Received(1).ReportResultAsync(
            "restart",
            Arg.Is<JobRunReportDto<object>>(r => r.RunId == 5 && ReferenceEquals(r.Result, result) && r.CompletedAt >= r.StartedAt),
            Arg.Any<CancellationToken>());
        await _jobRunsApi.DidNotReceiveWithAnyArgs().ReportFailureAsync(default!, default!, default);
    }

    [Test]
    public async Task Job_exception_is_reported_as_failed_run()
    {
        var job = new FakeJob("restart") { OnRun = _ => throw new InvalidOperationException("nope") };

        await Runner(job).RunAsync(job, Definition("restart", JobKind.Job), 5, CancellationToken.None);

        await _jobRunsApi.Received(1).ReportFailureAsync(
            "restart",
            Arg.Is<JobRunEnvelopeDto>(e => e.RunId == 5 && e.Status == JobRunStatus.Failed && e.Error == "nope"),
            Arg.Any<CancellationToken>());
        await _jobRunsApi.DidNotReceiveWithAnyArgs().ReportResultAsync(default!, default!, default);
    }

    [Test]
    public async Task Job_that_exceeds_its_timeout_ends_as_timed_out()
    {
        var job = new FakeJob("disk-cleanup")
        {
            OnRun = async ct =>
            {
                await Task.Delay(Timeout.Infinite, ct);
                return new RestartResultDto();
            }
        };

        var run = Runner(job).RunAsync(job, Definition("disk-cleanup", JobKind.Job, timeoutSeconds: 10), 7, CancellationToken.None);
        _time.Advance(TimeSpan.FromSeconds(11));
        await run;

        await _jobRunsApi.Received(1).ReportFailureAsync(
            "disk-cleanup",
            Arg.Is<JobRunEnvelopeDto>(e => e.RunId == 7 && e.Status == JobRunStatus.TimedOut),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Overlapping_runs_of_the_same_module_are_serialized()
    {
        var release = new TaskCompletionSource();
        var running = 0;
        var maxRunning = 0;
        var job = new FakeJob("disk-cleanup")
        {
            OnRun = async _ =>
            {
                maxRunning = Math.Max(maxRunning, Interlocked.Increment(ref running));
                await release.Task;
                Interlocked.Decrement(ref running);
                return new RestartResultDto();
            }
        };
        var definition = Definition("disk-cleanup", JobKind.Job);
        var runner = Runner(job);

        var first = runner.RunAsync(job, definition, 1, CancellationToken.None);
        var second = runner.RunAsync(job, definition, 2, CancellationToken.None);
        await Task.Delay(50);
        release.SetResult();
        await Task.WhenAll(first, second);

        Assert.That(job.Runs, Is.EqualTo(2));
        Assert.That(maxRunning, Is.EqualTo(1));
    }

    [TestCase(typeof(HttpRequestException))]
    [TestCase(typeof(TaskCanceledException))]
    public async Task A_report_that_cannot_be_sent_is_logged_and_neither_thrown_nor_turned_into_a_failure(Type exception)
    {
        _jobRunsApi.ReportResultAsync(default!, default!, default).ReturnsForAnyArgs(Task.FromException((Exception)Activator.CreateInstance(exception)!));
        var job = new FakeJob("restart");

        await Runner(job).RunAsync(job, Definition("restart", JobKind.Job), 5, CancellationToken.None);

        Assert.That(job.Runs, Is.EqualTo(1));
        await _jobRunsApi.DidNotReceiveWithAnyArgs().ReportFailureAsync(default!, default!, default);
    }

    [Test]
    public async Task Cancellation_of_the_worker_reports_nothing()
    {
        using var cts = new CancellationTokenSource();
        var job = new FakeJob("restart") { OnRun = async ct => { await cts.CancelAsync(); ct.ThrowIfCancellationRequested(); return new RestartResultDto(); } };

        await Runner(job).RunAsync(job, Definition("restart", JobKind.Job), 3, cts.Token);

        await _jobRunsApi.DidNotReceiveWithAnyArgs().ReportFailureAsync(default!, default!, default);
    }
}
