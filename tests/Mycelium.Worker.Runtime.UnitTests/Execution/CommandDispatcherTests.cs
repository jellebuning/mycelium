using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Runtime.Api;
using Mycelium.Worker.Runtime.Execution;
using Mycelium.Worker.Runtime.UnitTests.TestSupport;
using NSubstitute;

namespace Mycelium.Worker.Runtime.UnitTests.Execution;

[TestFixture]
internal sealed class CommandDispatcherTests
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
        _jobRunsApi.ClaimAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(true);
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 1, 1, 0, 0, 30, TimeSpan.Zero));
    }

    private CommandDispatcher Create(IEnumerable<IWorkerModule> modules, params JobDefinitionDto[] definitions)
    {
        _definitionsApi.GetDefinitionsAsync(Arg.Any<CancellationToken>()).Returns(definitions);
        var runner = new ModuleRunner(modules, _moduleStatusApi, _jobRunsApi, _time, NullLogger<ModuleRunner>.Instance);
        return new CommandDispatcher(modules, _definitionsApi, _jobRunsApi, runner, _time, NullLogger<CommandDispatcher>.Instance);
    }

    private static JobDefinitionDto Def(string key, JobKind kind, JobTriggerType triggers, string? cron = null, bool enabled = true) =>
        new(key, kind, triggers, cron, 30, enabled);

    [Test]
    public async Task Command_runs_the_job_with_the_run_id()
    {
        var job = new FakeJob("restart");
        var dispatcher = Create([job], Def("restart", JobKind.Job, JobTriggerType.OnCommand));

        await dispatcher.RunCommandAsync(9, "restart", CancellationToken.None);

        Assert.That(job.Runs, Is.EqualTo(1));
    }

    [Test]
    public async Task Command_claims_the_run_before_it_starts_the_job()
    {
        var job = new FakeJob("restart");
        var dispatcher = Create([job], Def("restart", JobKind.Job, JobTriggerType.OnCommand));

        await dispatcher.RunCommandAsync(9, "restart", CancellationToken.None);

        await _jobRunsApi.Received(1).ClaimAsync("restart", 9, Arg.Any<CancellationToken>());
        Assert.That(job.Runs, Is.EqualTo(1));
    }

    [Test]
    public async Task Command_for_a_run_that_was_claimed_before_does_not_start_the_job_again()
    {
        _jobRunsApi.ClaimAsync("restart", 9, Arg.Any<CancellationToken>()).Returns(false);
        var job = new FakeJob("restart");
        var dispatcher = Create([job], Def("restart", JobKind.Job, JobTriggerType.OnCommand));

        await dispatcher.RunCommandAsync(9, "restart", CancellationToken.None);

        Assert.That(job.Runs, Is.EqualTo(0));
        await _jobRunsApi.DidNotReceiveWithAnyArgs().ReportFailureAsync(default!, default!, default);
    }

    [Test]
    public async Task Pending_runs_are_claimed_and_started()
    {
        _jobRunsApi.GetPendingAsync(Arg.Any<CancellationToken>()).Returns([new RunJobMessage(3, "restart"), new RunJobMessage(4, "time-sync")]);
        var restart = new FakeJob("restart");
        var timeSync = new FakeJob("time-sync");
        var dispatcher = Create([restart, timeSync], Def("restart", JobKind.Job, JobTriggerType.OnCommand), Def("time-sync", JobKind.Job, JobTriggerType.OnCommand));

        await dispatcher.RunPendingAsync(CancellationToken.None);

        Assert.That(restart.Runs, Is.EqualTo(1));
        Assert.That(timeSync.Runs, Is.EqualTo(1));
        await _jobRunsApi.Received(1).ClaimAsync("restart", 3, Arg.Any<CancellationToken>());
        await _jobRunsApi.Received(1).ClaimAsync("time-sync", 4, Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Claims_are_made_one_at_a_time_so_the_same_run_cannot_be_claimed_twice()
    {
        var inFlight = 0;
        var mostInFlight = 0;
        _jobRunsApi.ClaimAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(async _ =>
        {
            mostInFlight = Math.Max(mostInFlight, Interlocked.Increment(ref inFlight));
            await Task.Delay(20);
            Interlocked.Decrement(ref inFlight);
            return true;
        });
        var dispatcher = Create([new FakeJob("restart"), new FakeJob("time-sync")], Def("restart", JobKind.Job, JobTriggerType.OnCommand), Def("time-sync", JobKind.Job, JobTriggerType.OnCommand));

        await Task.WhenAll(dispatcher.RunCommandAsync(1, "restart", CancellationToken.None), dispatcher.RunCommandAsync(2, "time-sync", CancellationToken.None));

        Assert.That(mostInFlight, Is.EqualTo(1));
    }

    [Test]
    public async Task Command_for_a_job_that_is_not_registered_fails_the_run()
    {
        var dispatcher = Create([new FakeJob("restart")], Def("restart", JobKind.Job, JobTriggerType.OnCommand));

        await dispatcher.RunCommandAsync(9, "time-sync", CancellationToken.None);

        await _jobRunsApi.Received(1).ReportFailureAsync(
            "time-sync",
            Arg.Is<JobRunEnvelopeDto>(e => e.RunId == 9 && e.Status == JobRunStatus.Failed && e.Error!.Contains("not available")),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Command_for_a_job_without_a_definition_fails_the_run()
    {
        var job = new FakeJob("restart");
        var dispatcher = Create([job]);

        await dispatcher.RunCommandAsync(9, "restart", CancellationToken.None);

        Assert.That(job.Runs, Is.Zero);
        await _jobRunsApi.Received(1).ReportFailureAsync(
            "restart", Arg.Is<JobRunEnvelopeDto>(e => e.RunId == 9 && e.Status == JobRunStatus.Failed), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Command_when_the_definitions_cannot_be_fetched_fails_the_run()
    {
        var job = new FakeJob("restart");
        var dispatcher = Create([job], Def("restart", JobKind.Job, JobTriggerType.OnCommand));
        _definitionsApi.GetDefinitionsAsync(Arg.Any<CancellationToken>()).Returns<IReadOnlyList<JobDefinitionDto>>(_ => throw new HttpRequestException());

        await dispatcher.RunCommandAsync(9, "restart", CancellationToken.None);

        Assert.That(job.Runs, Is.Zero);
        await _jobRunsApi.Received(1).ReportFailureAsync(
            "restart", Arg.Is<JobRunEnvelopeDto>(e => e.RunId == 9 && e.Status == JobRunStatus.Failed), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Command_uses_the_current_definitions_and_not_the_ones_from_startup()
    {
        var job = new FakeJob("restart");
        var dispatcher = Create([job]);
        _definitionsApi.GetDefinitionsAsync(Arg.Any<CancellationToken>()).Returns([Def("restart", JobKind.Job, JobTriggerType.OnCommand)]);

        await dispatcher.RunCommandAsync(9, "restart", CancellationToken.None);

        Assert.That(job.Runs, Is.EqualTo(1));
    }
}
