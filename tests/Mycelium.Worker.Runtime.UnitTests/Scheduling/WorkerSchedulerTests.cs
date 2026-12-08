using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Runtime.Api;
using Mycelium.Worker.Runtime.Scheduling;
using Mycelium.Worker.Runtime.UnitTests.TestSupport;
using NSubstitute;

namespace Mycelium.Worker.Runtime.UnitTests.Scheduling;

[TestFixture]
internal sealed class WorkerSchedulerTests
{
    private IJobDefinitionsApi _definitionsApi = null!;
    private IModuleStatusApi _moduleStatusApi = null!;
    private IJobRunsApi _jobRunsApi = null!;
    private FakeTimeProvider _time = null!;

    [SetUp]
    public void SetUp()
    {
        _definitionsApi = Substitute.For<IJobDefinitionsApi>();
        _moduleStatusApi = Substitute.For<IModuleStatusApi>();
        _jobRunsApi = Substitute.For<IJobRunsApi>();
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 1, 1, 0, 0, 30, TimeSpan.Zero));
    }

    private WorkerScheduler Create(IEnumerable<IWorkerModule> modules, params JobDefinitionDto[] definitions)
    {
        _definitionsApi.GetDefinitionsAsync(Arg.Any<CancellationToken>()).Returns(definitions);
        return new WorkerScheduler(modules, _definitionsApi, _moduleStatusApi, _jobRunsApi, _time, NullLoggerFactory.Instance);
    }

    private static JobDefinitionDto Def(string key, JobKind kind, JobTriggerType triggers, string? cron = null, bool enabled = true) =>
        new(key, kind, triggers, cron, 30, enabled);

    [Test]
    public async Task Startup_trigger_runs_once_and_nothing_else()
    {
        var job = new FakeJob("time-sync");
        var scheduler = Create([job], Def("time-sync", JobKind.Job, JobTriggerType.OnStartup));

        await scheduler.StartAsync(CancellationToken.None);
        await scheduler.ExecuteTask!;

        Assert.That(job.Runs, Is.EqualTo(1));
    }

    [Test]
    public async Task Cron_trigger_runs_at_every_occurrence()
    {
        var collector = new FakeCollector("disk");
        var scheduler = Create([collector], Def("disk", JobKind.Collector, JobTriggerType.Scheduled, cron: "* * * * *"));

        await scheduler.StartAsync(CancellationToken.None);
        await AdvanceUntilAsync(() => collector.Runs == 1);
        Assert.That(_time.GetUtcNow(), Is.EqualTo(new DateTimeOffset(2026, 1, 1, 0, 1, 0, TimeSpan.Zero)));
        await AdvanceUntilAsync(() => collector.Runs == 2);
        Assert.That(_time.GetUtcNow(), Is.EqualTo(new DateTimeOffset(2026, 1, 1, 0, 2, 0, TimeSpan.Zero)));
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(collector.Runs, Is.EqualTo(2));
    }

    [Test]
    public async Task Disabled_and_unknown_definitions_never_run()
    {
        var disabled = new FakeJob("restart");
        var undefined = new FakeJob("other");
        var scheduler = Create([disabled, undefined], Def("restart", JobKind.Job, JobTriggerType.OnStartup, enabled: false));

        await scheduler.StartAsync(CancellationToken.None);
        await scheduler.ExecuteTask!;

        Assert.That(disabled.Runs + undefined.Runs, Is.Zero);
    }

    [Test]
    public async Task Invalid_cron_expression_never_runs()
    {
        var collector = new FakeCollector("disk");
        var scheduler = Create([collector], Def("disk", JobKind.Collector, JobTriggerType.Scheduled, cron: "not a cron"));

        await scheduler.StartAsync(CancellationToken.None);
        await scheduler.ExecuteTask!;

        Assert.That(collector.Runs, Is.Zero);
    }

    [Test]
    public async Task Unreachable_api_at_start_is_retried_until_the_definitions_arrive()
    {
        var job = new FakeJob("time-sync");
        var calls = 0;
        _definitionsApi.GetDefinitionsAsync(Arg.Any<CancellationToken>()).Returns<IReadOnlyList<JobDefinitionDto>>(_ =>
            ++calls < 3
                ? throw new HttpRequestException()
                : [Def("time-sync", JobKind.Job, JobTriggerType.OnStartup)]);
        var scheduler = new WorkerScheduler([job], _definitionsApi, _moduleStatusApi, _jobRunsApi, _time, NullLoggerFactory.Instance);

        await scheduler.StartAsync(CancellationToken.None);
        await AdvanceUntilAsync(() => job.Runs == 1);
        await scheduler.ExecuteTask!;

        Assert.That(calls, Is.EqualTo(3));
    }

    [Test]
    public async Task Command_runs_the_job_with_the_run_id()
    {
        var job = new FakeJob("restart");
        var scheduler = Create([job], Def("restart", JobKind.Job, JobTriggerType.OnCommand));
        await scheduler.StartAsync(CancellationToken.None);
        await scheduler.ExecuteTask!;

        await scheduler.RunCommandAsync(9, "restart", CancellationToken.None);

        Assert.That(job.Runs, Is.EqualTo(1));
    }

    [Test]
    public async Task Command_for_a_job_that_is_not_registered_fails_the_run()
    {
        var scheduler = Create([new FakeJob("restart")], Def("restart", JobKind.Job, JobTriggerType.OnCommand));

        await scheduler.RunCommandAsync(9, "time-sync", CancellationToken.None);

        await _jobRunsApi.Received(1).ReportFailureAsync(
            "time-sync",
            Arg.Is<JobRunEnvelopeDto>(e => e.RunId == 9 && e.Status == JobRunStatus.Failed && e.Error!.Contains("not available")),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Command_for_a_job_without_a_definition_fails_the_run()
    {
        var job = new FakeJob("restart");
        var scheduler = Create([job]);

        await scheduler.RunCommandAsync(9, "restart", CancellationToken.None);

        Assert.That(job.Runs, Is.Zero);
        await _jobRunsApi.Received(1).ReportFailureAsync(
            "restart", Arg.Is<JobRunEnvelopeDto>(e => e.RunId == 9 && e.Status == JobRunStatus.Failed), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Command_when_the_definitions_cannot_be_fetched_fails_the_run()
    {
        var job = new FakeJob("restart");
        var scheduler = Create([job], Def("restart", JobKind.Job, JobTriggerType.OnCommand));
        _definitionsApi.GetDefinitionsAsync(Arg.Any<CancellationToken>()).Returns<IReadOnlyList<JobDefinitionDto>>(_ => throw new HttpRequestException());

        await scheduler.RunCommandAsync(9, "restart", CancellationToken.None);

        Assert.That(job.Runs, Is.Zero);
        await _jobRunsApi.Received(1).ReportFailureAsync(
            "restart", Arg.Is<JobRunEnvelopeDto>(e => e.RunId == 9 && e.Status == JobRunStatus.Failed), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Command_uses_the_current_definitions_and_not_the_ones_from_startup()
    {
        var job = new FakeJob("restart");
        var scheduler = Create([job]);
        await scheduler.StartAsync(CancellationToken.None);
        await scheduler.ExecuteTask!;
        _definitionsApi.GetDefinitionsAsync(Arg.Any<CancellationToken>()).Returns([Def("restart", JobKind.Job, JobTriggerType.OnCommand)]);

        await scheduler.RunCommandAsync(9, "restart", CancellationToken.None);

        Assert.That(job.Runs, Is.EqualTo(1));
    }

    /// <summary>Advances the fake clock in small steps, so it does not matter when the scheduler registers its timer.</summary>
    private async Task AdvanceUntilAsync(Func<bool> condition)
    {
        for (var i = 0; i < 120 && !condition(); i++)
        {
            _time.Advance(TimeSpan.FromSeconds(1));
            await Task.Delay(5);
        }

        Assert.That(condition(), Is.True, "Condition was not met in time.");
    }

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        for (var i = 0; i < 200 && !condition(); i++)
        {
            await Task.Delay(10);
        }

        Assert.That(condition(), Is.True, "Condition was not met in time.");
    }
}
