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
    private IWorkerApi _workerApi = null!;
    private FakeTimeProvider _time = null!;

    [SetUp]
    public void SetUp()
    {
        _workerApi = Substitute.For<IWorkerApi>();
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 1, 1, 0, 0, 30, TimeSpan.Zero));
    }

    private WorkerScheduler Create(IEnumerable<IWorkerModule> modules, params JobDefinitionDto[] definitions)
    {
        _workerApi.GetDefinitionsAsync(Arg.Any<CancellationToken>()).Returns(definitions);
        return new WorkerScheduler(modules, _workerApi, Substitute.For<IDeviceApiClient>(), _time, NullLoggerFactory.Instance);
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
    public async Task Unsupported_module_is_reported_and_never_runs()
    {
        var job = new FakeJob("restart", supported: false);
        var scheduler = Create([job], Def("restart", JobKind.Job, JobTriggerType.OnStartup | JobTriggerType.OnCommand));

        await scheduler.StartAsync(CancellationToken.None);
        await scheduler.ExecuteTask!;

        Assert.That(job.Runs, Is.Zero);
        await _workerApi.Received(1).ReportModuleStatusAsync(
            Arg.Is<ModuleStatusDto>(s => s.Key == "restart" && !s.Supported), Arg.Any<CancellationToken>());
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
    public async Task Unreachable_api_at_start_runs_nothing()
    {
        var job = new FakeJob("time-sync");
        _workerApi.GetDefinitionsAsync(Arg.Any<CancellationToken>()).Returns<IReadOnlyList<JobDefinitionDto>>(_ => throw new HttpRequestException());
        var scheduler = new WorkerScheduler([job], _workerApi, Substitute.For<IDeviceApiClient>(), _time, NullLoggerFactory.Instance);

        await scheduler.StartAsync(CancellationToken.None);
        await scheduler.ExecuteTask!;

        Assert.That(job.Runs, Is.Zero);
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

    [TestCase("unknown", JobTriggerType.OnCommand, true)]
    [TestCase("restart", JobTriggerType.OnStartup, true)]
    [TestCase("restart", JobTriggerType.OnCommand, false)]
    public async Task Command_for_unknown_or_not_runnable_job_fails_the_run(string key, JobTriggerType triggers, bool enabled)
    {
        var job = new FakeJob("restart");
        var scheduler = Create([job], Def("restart", JobKind.Job, triggers, enabled: enabled));
        await scheduler.StartAsync(CancellationToken.None);
        await scheduler.ExecuteTask!;

        var runsBefore = job.Runs;
        await scheduler.RunCommandAsync(9, key, CancellationToken.None);

        Assert.That(job.Runs, Is.EqualTo(runsBefore));
        await _workerApi.Received(1).ReportRunFailureAsync(
            key, Arg.Is<JobRunEnvelopeDto>(e => e.RunId == 9 && e.Status == JobRunStatus.Failed), Arg.Any<CancellationToken>());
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
