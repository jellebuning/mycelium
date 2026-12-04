using Mycelium.Api.Features.Jobs.Catalog;
using Mycelium.Api.Features.Jobs.UnitTests.TestSupport;
using Mycelium.Api.Features.Jobs.v1.GetDeviceJobs;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.UnitTests.v1.GetDeviceJobs;

public class GetDeviceJobsQueryHandlerTests
{
    [Test]
    public async Task Handle_ReturnsTheEffectiveDefinitionsOfTheDevicesOrganisation()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, DateTime.UtcNow);
        var handler = new GetDeviceJobsQueryHandler(new DeviceRepository(dbContext), TestResolver.Create(dbContext));

        var result = await handler.Handle(new GetDeviceJobsQuery(device.Id), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        var definitions = (List<JobDefinitionDto>)result.Value!;
        Assert.That(definitions.Select(d => d.Key), Is.EquivalentTo(JobCatalog.Entries.Select(e => e.Key)));
        var cleanup = definitions.Single(d => d.Key == "disk-cleanup");
        Assert.That(cleanup.Kind, Is.EqualTo(JobKind.Job));
        Assert.That(cleanup.Triggers, Is.EqualTo(JobTriggerType.OnCommand));
        var disk = definitions.Single(d => d.Key == "disk");
        Assert.That(disk.Triggers, Is.EqualTo(JobTriggerType.OnStartup | JobTriggerType.Scheduled));
        Assert.That(disk.Cron, Is.EqualTo("*/10 * * * *"));
    }

    [Test]
    public async Task Handle_UnknownDevice_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var handler = new GetDeviceJobsQueryHandler(new DeviceRepository(dbContext), TestResolver.Create(dbContext));

        var result = await handler.Handle(new GetDeviceJobsQuery(3), CancellationToken.None);

        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }
}
