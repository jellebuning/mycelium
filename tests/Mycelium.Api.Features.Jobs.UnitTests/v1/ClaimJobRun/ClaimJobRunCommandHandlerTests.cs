using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Features.Jobs.UnitTests.TestSupport;
using Mycelium.Api.Features.Jobs.v1.ClaimJobRun;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.UnitTests.v1.ClaimJobRun;

public class ClaimJobRunCommandHandlerTests
{
    private static readonly DateTime Now = new(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);

    private static ClaimJobRunCommandHandler CreateHandler(AppDbContext dbContext) =>
        new([new DiskCleanupRunRepository(dbContext)], new UnitOfWork(dbContext));

    private static async Task<DiskCleanupRun> AddRunAsync(AppDbContext dbContext, int deviceId, JobRunStatus status)
    {
        var run = new DiskCleanupRun { DeviceId = deviceId, StartedAt = Now, Status = status };
        dbContext.DiskCleanupRuns.Add(run);
        await dbContext.SaveChangesAsync();
        return run;
    }

    private static ErrorType ErrorTypeOf(Result<RunJobMessage> result) => ((Error)result.Value!).Type;

    [Test]
    public async Task Handle_PendingRun_BecomesRunningAndIsReturned()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, Now);
        var run = await AddRunAsync(dbContext, device.Id, JobRunStatus.Pending);

        var result = await CreateHandler(dbContext).Handle(new ClaimJobRunCommand(device.Id, "disk-cleanup", run.Id), CancellationToken.None);

        Assert.That(result.Value, Is.EqualTo(new RunJobMessage(run.Id, "disk-cleanup")));
        Assert.That((await dbContext.DiskCleanupRuns.SingleAsync()).Status, Is.EqualTo(JobRunStatus.Running));
    }

    [Test]
    public async Task Handle_SecondClaimOfTheSameRun_IsAConflict()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, Now);
        var run = await AddRunAsync(dbContext, device.Id, JobRunStatus.Pending);
        var handler = CreateHandler(dbContext);
        await handler.Handle(new ClaimJobRunCommand(device.Id, "disk-cleanup", run.Id), CancellationToken.None);

        var second = await handler.Handle(new ClaimJobRunCommand(device.Id, "disk-cleanup", run.Id), CancellationToken.None);

        Assert.That(ErrorTypeOf(second), Is.EqualTo(ErrorType.Conflict));
    }

    [TestCase(JobRunStatus.Running)]
    [TestCase(JobRunStatus.Succeeded)]
    [TestCase(JobRunStatus.Failed)]
    public async Task Handle_RunThatIsNotPending_IsAConflictAndStaysAsItWas(JobRunStatus status)
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, Now);
        var run = await AddRunAsync(dbContext, device.Id, status);

        var result = await CreateHandler(dbContext).Handle(new ClaimJobRunCommand(device.Id, "disk-cleanup", run.Id), CancellationToken.None);

        Assert.That(ErrorTypeOf(result), Is.EqualTo(ErrorType.Conflict));
        Assert.That((await dbContext.DiskCleanupRuns.SingleAsync()).Status, Is.EqualTo(status));
    }

    [Test]
    public async Task Handle_RunOfAnotherDevice_IsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, Now);
        var run = await AddRunAsync(dbContext, device.Id + 1, JobRunStatus.Pending);

        var result = await CreateHandler(dbContext).Handle(new ClaimJobRunCommand(device.Id, "disk-cleanup", run.Id), CancellationToken.None);

        Assert.That(ErrorTypeOf(result), Is.EqualTo(ErrorType.NotFound));
        Assert.That((await dbContext.DiskCleanupRuns.SingleAsync()).Status, Is.EqualTo(JobRunStatus.Pending));
    }

    [TestCase("disk-cleanup", 99)]
    [TestCase("nope", 1)]
    public async Task Handle_UnknownRunOrJob_IsNotFound(string key, int runId)
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, Now);

        var result = await CreateHandler(dbContext).Handle(new ClaimJobRunCommand(device.Id, key, runId), CancellationToken.None);

        Assert.That(ErrorTypeOf(result), Is.EqualTo(ErrorType.NotFound));
    }
}
