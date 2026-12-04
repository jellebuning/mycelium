using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.Entities;
using NUnit.Framework;

namespace Mycelium.Api.Persistence.EfCore.IntegrationTests.Jobs;

public class JobSchemaTests
{
    private static readonly DateTime Now = new(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);

    private MigratedDatabase database = null!;
    private int deviceId;
    private int organisationId;

    [SetUp]
    public async Task SetUp()
    {
        database = await MigratedDatabase.CreateAsync();
        await using var context = database.CreateContext();

        var organisation = Organisation.CreateFor(User.Register("alice@example.com", "hash", "SECRET"));
        var device = Device.Register("Laptop", "refresh", Now);
        organisation.AddDevice(device);
        context.Organisations.Add(organisation);
        await context.SaveChangesAsync();

        deviceId = device.Id;
        organisationId = organisation.Id;
    }

    private static JobDefinition Definition(int organisationId, string key) => new()
    {
        OrganisationId = organisationId,
        Key = key,
        Kind = JobKind.Collector,
        Triggers = JobTriggers.OnStartup | JobTriggers.Scheduled,
        Cron = "*/5 * * * *",
        TimeoutSeconds = 60,
        Enabled = true
    };

    [Test]
    public async Task JobDefinition_IsStoredWithItsFlagsAndCron()
    {
        await using (var context = database.CreateContext())
        {
            context.JobDefinitions.Add(Definition(organisationId, "disk"));
            await context.SaveChangesAsync();
        }

        await using var verify = database.CreateContext();
        var stored = await verify.JobDefinitions.SingleAsync();
        Assert.That(stored.Triggers, Is.EqualTo(JobTriggers.OnStartup | JobTriggers.Scheduled));
        Assert.That(stored.Cron, Is.EqualTo("*/5 * * * *"));
    }

    [Test]
    public async Task TwoDefinitionsWithTheSameKeyInOneOrganisation_AreRejectedByTheDatabase()
    {
        await using var context = database.CreateContext();
        context.JobDefinitions.Add(Definition(organisationId, "disk"));
        context.JobDefinitions.Add(Definition(organisationId, "disk"));

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Test]
    public async Task TheSameKeyInAnotherOrganisation_IsAllowed()
    {
        await using var context = database.CreateContext();
        context.JobDefinitions.Add(Definition(organisationId, "disk"));
        context.JobDefinitions.Add(Definition(organisationId + 1, "disk"));

        await context.SaveChangesAsync();

        Assert.That(await context.JobDefinitions.CountAsync(), Is.EqualTo(2));
    }

    [Test]
    public async Task TwoOverridesForTheSameDeviceAndKey_AreRejectedByTheDatabase()
    {
        await using var context = database.CreateContext();
        context.DeviceJobOverrides.Add(new DeviceJobOverride { DeviceId = deviceId, Key = "disk", Enabled = false });
        context.DeviceJobOverrides.Add(new DeviceJobOverride { DeviceId = deviceId, Key = "disk", Cron = "0 * * * *" });

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Test]
    public async Task AnOverrideStoresNullsAsInheritedValues()
    {
        await using (var context = database.CreateContext())
        {
            context.DeviceJobOverrides.Add(new DeviceJobOverride { DeviceId = deviceId, Key = "disk", Enabled = false });
            await context.SaveChangesAsync();
        }

        await using var verify = database.CreateContext();
        var stored = await verify.DeviceJobOverrides.SingleAsync();
        Assert.That(stored.Enabled, Is.False);
        Assert.That(stored.Cron, Is.Null);
        Assert.That(stored.TimeoutSeconds, Is.Null);
    }

    [Test]
    public async Task TwoStatusesForTheSameDeviceAndModule_AreRejectedByTheDatabase()
    {
        await using var context = database.CreateContext();
        context.ModuleStatuses.Add(new ModuleStatus { DeviceId = deviceId, Key = "disk", Supported = true });
        context.ModuleStatuses.Add(new ModuleStatus { DeviceId = deviceId, Key = "disk", Supported = true });

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Test]
    public async Task OverridesAndStatusesForANonExistentDevice_AreRejectedByTheDatabase()
    {
        await using var overrides = database.CreateContext();
        overrides.DeviceJobOverrides.Add(new DeviceJobOverride { DeviceId = 999999, Key = "disk" });
        await Assert.ThrowsAsync<DbUpdateException>(() => overrides.SaveChangesAsync());

        await using var statuses = database.CreateContext();
        statuses.ModuleStatuses.Add(new ModuleStatus { DeviceId = 999999, Key = "disk" });
        await Assert.ThrowsAsync<DbUpdateException>(() => statuses.SaveChangesAsync());
    }

    [Test]
    public async Task DeletingADevice_RemovesItsOverridesAndStatuses()
    {
        await using (var context = database.CreateContext())
        {
            context.DeviceJobOverrides.Add(new DeviceJobOverride { DeviceId = deviceId, Key = "disk", Enabled = false });
            context.ModuleStatuses.Add(new ModuleStatus { DeviceId = deviceId, Key = "disk", Supported = true });
            await context.SaveChangesAsync();
        }

        await using (var context = database.CreateContext())
        {
            context.Devices.Remove(await context.Devices.SingleAsync());
            await context.SaveChangesAsync();
        }

        await using var verify = database.CreateContext();
        Assert.That(await verify.DeviceJobOverrides.AnyAsync(), Is.False);
        Assert.That(await verify.ModuleStatuses.AnyAsync(), Is.False);
    }

    [Test]
    public async Task ARunWithoutACompletionTimeAndWithAStatus_IsStored()
    {
        await using (var context = database.CreateContext())
        {
            context.DiskCleanupRuns.Add(new DiskCleanupRun { DeviceId = deviceId, StartedAt = Now, Status = JobRunStatus.Running });
            await context.SaveChangesAsync();
        }

        await using var verify = database.CreateContext();
        var run = await verify.DiskCleanupRuns.SingleAsync();
        Assert.That(run.Status, Is.EqualTo(JobRunStatus.Running));
        Assert.That(run.CompletedAt, Is.Null);
        Assert.That(run.Error, Is.Null);
    }
}
