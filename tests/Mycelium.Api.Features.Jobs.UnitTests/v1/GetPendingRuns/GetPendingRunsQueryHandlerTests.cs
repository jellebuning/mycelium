using Microsoft.Extensions.Time.Testing;
using Mycelium.Api.Features.Jobs.UnitTests.TestSupport;
using Mycelium.Api.Features.Jobs.v1.GetPendingRuns;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.UnitTests.v1.GetPendingRuns;

public class GetPendingRunsQueryHandlerTests
{
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 12, 3, 12, 0, 0, TimeSpan.Zero));

    private GetPendingRunsQueryHandler CreateHandler(AppDbContext dbContext) =>
        new(new DeviceRepository(dbContext), [new DiskCleanupRunRepository(dbContext), new TimeSyncRunRepository(dbContext)], _time);

    private async Task AddRunAsync(AppDbContext dbContext, int deviceId, JobRunStatus status, TimeSpan age)
    {
        dbContext.DiskCleanupRuns.Add(new DiskCleanupRun { DeviceId = deviceId, Status = status, StartedAt = _time.GetUtcNow().UtcDateTime - age });
        await dbContext.SaveChangesAsync();
    }

    private static List<RunJobMessage> Messages(Result<List<RunJobMessage>> result) => (List<RunJobMessage>)result.Value!;

    [Test]
    public async Task Handle_ReturnsTheRecentPendingRunsOfEveryJobOfTheDevice()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, _time.GetUtcNow().UtcDateTime);
        await AddRunAsync(dbContext, device.Id, JobRunStatus.Pending, TimeSpan.FromMinutes(1));
        dbContext.TimeSyncRuns.Add(new TimeSyncRun { DeviceId = device.Id, Status = JobRunStatus.Pending, StartedAt = _time.GetUtcNow().UtcDateTime - TimeSpan.FromSeconds(10) });
        await dbContext.SaveChangesAsync();

        var result = await CreateHandler(dbContext).Handle(new GetPendingRunsQuery(device.Id), CancellationToken.None);

        Assert.That(Messages(result).Select(message => message.JobKey), Is.EquivalentTo(new[] { "disk-cleanup", "time-sync" }));
    }

    [Test]
    public async Task Handle_LeavesOutRunsThatAreOldStartedFinishedOrOfAnotherDevice()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, _time.GetUtcNow().UtcDateTime);
        await AddRunAsync(dbContext, device.Id, JobRunStatus.Pending, GetPendingRunsQueryHandler.MaxAge + TimeSpan.FromSeconds(1));
        await AddRunAsync(dbContext, device.Id, JobRunStatus.Running, TimeSpan.FromSeconds(5));
        await AddRunAsync(dbContext, device.Id, JobRunStatus.Succeeded, TimeSpan.FromSeconds(5));
        await AddRunAsync(dbContext, device.Id + 1, JobRunStatus.Pending, TimeSpan.FromSeconds(5));

        var result = await CreateHandler(dbContext).Handle(new GetPendingRunsQuery(device.Id), CancellationToken.None);

        Assert.That(Messages(result), Is.Empty);
    }

    [Test]
    public async Task Handle_UnknownDevice_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();

        var result = await CreateHandler(dbContext).Handle(new GetPendingRunsQuery(99), CancellationToken.None);

        Assert.That(result.Value, Is.InstanceOf<Error>().With.Property(nameof(Error.Type)).EqualTo(ErrorType.NotFound));
    }
}
