using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Mycelium.Api.Features.Jobs.UnitTests.TestSupport;
using Mycelium.Api.Features.Jobs.v1.RunJob;
using Mycelium.Api.Messaging.Abstractions;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.Contracts.Results;
using NSubstitute;

namespace Mycelium.Api.Features.Jobs.UnitTests.v1.RunJob;

public class RunJobCommandHandlerTests
{
    private FakeTimeProvider _time = null!;
    private IDeviceMessenger _messenger = null!;

    [SetUp]
    public void SetUp()
    {
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 3, 10, 0, 0, TimeSpan.Zero));
        _messenger = Substitute.For<IDeviceMessenger>();
    }

    private RunJobCommandHandler CreateHandler(AppDbContext dbContext) => new(
        new DeviceRepository(dbContext),
        [new DiskCleanupRunRepository(dbContext)],
        TestResolver.Create(dbContext),
        _messenger,
        new UnitOfWork(dbContext),
        _time);

    private Task<Device> AddOnlineDeviceAsync(AppDbContext dbContext) => TestDevices.AddAsync(dbContext, _time.GetUtcNow().UtcDateTime);

    [Test]
    public async Task Handle_CreatesAPendingRunAndSendsTheGenericCommand()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await AddOnlineDeviceAsync(dbContext);
        _messenger.SendRunJobAsync(device.Id, Arg.Any<RunJobMessage>(), Arg.Any<CancellationToken>()).Returns(true);

        var result = await CreateHandler(dbContext).Handle(new RunJobCommand(device.Id, "disk-cleanup"), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        var run = await dbContext.DiskCleanupRuns.SingleAsync();
        Assert.That(run.Status, Is.EqualTo(JobRunStatus.Pending));
        Assert.That(run.DeviceId, Is.EqualTo(device.Id));
        await _messenger.Received(1).SendRunJobAsync(device.Id, new RunJobMessage(run.Id, "disk-cleanup"), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_UnknownOrCollectorKey_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await AddOnlineDeviceAsync(dbContext);
        var handler = CreateHandler(dbContext);

        var unknown = await handler.Handle(new RunJobCommand(device.Id, "nope"), CancellationToken.None);
        var collector = await handler.Handle(new RunJobCommand(device.Id, "disk"), CancellationToken.None);

        Assert.That(unknown.Error!.Type, Is.EqualTo(ErrorType.NotFound));
        Assert.That(collector.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }

    [Test]
    public async Task Handle_UnknownDevice_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();

        var result = await CreateHandler(dbContext).Handle(new RunJobCommand(42, "disk-cleanup"), CancellationToken.None);

        Assert.That(result.Error!.Code, Is.EqualTo("Device.NotFound"));
    }

    [Test]
    public async Task Handle_OfflineDevice_FailsFastWithoutARunOrACommand()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, _time.GetUtcNow().UtcDateTime - Device.OnlineWindow - TimeSpan.FromSeconds(1));

        var result = await CreateHandler(dbContext).Handle(new RunJobCommand(device.Id, "disk-cleanup"), CancellationToken.None);

        Assert.That(result.Error!.Code, Is.EqualTo("Device.Offline"));
        Assert.That(await dbContext.DiskCleanupRuns.AnyAsync(), Is.False);
        await _messenger.DidNotReceiveWithAnyArgs().SendRunJobAsync(default, default!, default);
    }

    [Test]
    public async Task Handle_DisabledForTheDevice_ReturnsConflict()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await AddOnlineDeviceAsync(dbContext);
        dbContext.DeviceJobOverrides.Add(new DeviceJobOverride { DeviceId = device.Id, Key = "disk-cleanup", Enabled = false });
        await dbContext.SaveChangesAsync();

        var result = await CreateHandler(dbContext).Handle(new RunJobCommand(device.Id, "disk-cleanup"), CancellationToken.None);

        Assert.That(result.Error!.Code, Is.EqualTo("Job.NotRunnable"));
    }

    [Test]
    public async Task Handle_JobWithoutRunHistoryYet_ReturnsConflict()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await AddOnlineDeviceAsync(dbContext);

        var result = await CreateHandler(dbContext).Handle(new RunJobCommand(device.Id, "restart"), CancellationToken.None);

        Assert.That(result.Error!.Code, Is.EqualTo("Job.NotSupported"));
    }

    [Test]
    public async Task Handle_WhileTheJobIsAlreadyRunning_ReturnsConflict()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await AddOnlineDeviceAsync(dbContext);
        dbContext.DiskCleanupRuns.Add(new DiskCleanupRun { DeviceId = device.Id, StartedAt = _time.GetUtcNow().UtcDateTime, Status = JobRunStatus.Running });
        await dbContext.SaveChangesAsync();

        var result = await CreateHandler(dbContext).Handle(new RunJobCommand(device.Id, "disk-cleanup"), CancellationToken.None);

        Assert.That(result.Error!.Code, Is.EqualTo("Job.AlreadyRunning"));
        Assert.That(await dbContext.DiskCleanupRuns.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task Handle_WhenTheDeviceIsNotConnected_FailsTheRunAndReturnsConflict()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await AddOnlineDeviceAsync(dbContext);
        _messenger.SendRunJobAsync(device.Id, Arg.Any<RunJobMessage>(), Arg.Any<CancellationToken>()).Returns(false);

        var result = await CreateHandler(dbContext).Handle(new RunJobCommand(device.Id, "disk-cleanup"), CancellationToken.None);

        Assert.That(result.Error!.Code, Is.EqualTo("Device.NotConnected"));
        var run = await dbContext.DiskCleanupRuns.SingleAsync();
        Assert.That(run.Status, Is.EqualTo(JobRunStatus.Failed));
        Assert.That(run.Error, Is.EqualTo("Device is not connected"));
        Assert.That(run.CompletedAt, Is.Not.Null);
    }
}
