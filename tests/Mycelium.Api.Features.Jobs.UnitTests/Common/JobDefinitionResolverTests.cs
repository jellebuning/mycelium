using Mycelium.Api.Features.Jobs.Catalog;
using Mycelium.Api.Features.Jobs.UnitTests.TestSupport;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Features.Jobs.UnitTests.Common;

public class JobDefinitionResolverTests
{
    [Test]
    public async Task GetOrganisationDefinitions_SeedsTheCatalogDefaultsOnce()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var resolver = TestResolver.Create(dbContext);

        var first = await resolver.GetOrganisationDefinitionsAsync(1, CancellationToken.None);
        var second = await resolver.GetOrganisationDefinitionsAsync(1, CancellationToken.None);

        Assert.That(first, Has.Count.EqualTo(JobCatalog.Entries.Count));
        Assert.That(second, Has.Count.EqualTo(JobCatalog.Entries.Count));
        Assert.That(dbContext.JobDefinitions.Count(), Is.EqualTo(JobCatalog.Entries.Count));
    }

    [Test]
    public async Task GetOrganisationDefinitions_AddsOnlyMissingEntriesAndKeepsChanges()
    {
        await using var dbContext = TestDbContextFactory.Create();
        dbContext.JobDefinitions.Add(new JobDefinition { OrganisationId = 1, Key = "disk", Kind = JobKind.Collector, Triggers = JobTriggers.Scheduled, Cron = "0 * * * *", TimeoutSeconds = 5, Enabled = false });
        await dbContext.SaveChangesAsync();

        var definitions = await TestResolver.Create(dbContext).GetOrganisationDefinitionsAsync(1, CancellationToken.None);

        Assert.That(definitions, Has.Count.EqualTo(JobCatalog.Entries.Count));
        var disk = definitions.Single(d => d.Key == "disk");
        Assert.That(disk.Cron, Is.EqualTo("0 * * * *"));
        Assert.That(disk.Enabled, Is.False);
    }

    [Test]
    public async Task GetOrganisationDefinitions_AreSeparatePerOrganisation()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var resolver = TestResolver.Create(dbContext);

        await resolver.GetOrganisationDefinitionsAsync(1, CancellationToken.None);
        await resolver.GetOrganisationDefinitionsAsync(2, CancellationToken.None);

        Assert.That(dbContext.JobDefinitions.Count(), Is.EqualTo(JobCatalog.Entries.Count * 2));
    }

    [Test]
    public async Task GetEffectiveDefinitions_AppliesTheDeviceOverrideAndInheritsTheRest()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, DateTime.UtcNow);
        dbContext.DeviceJobOverrides.Add(new DeviceJobOverride { DeviceId = device.Id, Key = "software", Enabled = false, Cron = null, TimeoutSeconds = 99 });
        await dbContext.SaveChangesAsync();

        var effective = await TestResolver.Create(dbContext).GetEffectiveDefinitionsAsync(TestDevices.OrganisationId, device.Id, CancellationToken.None);

        var software = effective.Single(d => d.Key == "software");
        Assert.That(software.Enabled, Is.False);
        Assert.That(software.TimeoutSeconds, Is.EqualTo(99));
        Assert.That(software.Cron, Is.EqualTo(JobCatalog.Find("software")!.Cron));
        Assert.That(effective.Where(d => d.Key != "software").All(d => d.Enabled), Is.True);
    }

    [Test]
    public async Task GetEffectiveDefinitions_OverrideOfAnotherDeviceIsIgnored()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, DateTime.UtcNow);
        var other = await TestDevices.AddAsync(dbContext, DateTime.UtcNow);
        dbContext.DeviceJobOverrides.Add(new DeviceJobOverride { DeviceId = other.Id, Key = "disk", Enabled = false });
        await dbContext.SaveChangesAsync();

        var effective = await TestResolver.Create(dbContext).GetEffectiveDefinitionsAsync(TestDevices.OrganisationId, device.Id, CancellationToken.None);

        Assert.That(effective.Single(d => d.Key == "disk").Enabled, Is.True);
    }
}
