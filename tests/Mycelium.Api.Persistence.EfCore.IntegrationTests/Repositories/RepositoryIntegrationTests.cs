using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using NUnit.Framework;

namespace Mycelium.Api.Persistence.EfCore.IntegrationTests.Repositories;

public class RepositoryIntegrationTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    private MigratedDatabase database = null!;
    private int deviceId;
    private int organisationId;
    private int userId;

    [SetUp]
    public async Task SetUp()
    {
        database = await MigratedDatabase.CreateAsync();
        await using var context = database.CreateContext();

        var organisation = Organisation.CreateFor(User.Register("Alice@Example.com", "hash", "SECRET"));
        var device = Device.Register("Laptop", "refresh", Now);
        device.DeviceInformation.OsName = "Windows";
        device.DeviceSecurity.AntivirusEnabled = true;
        device.Disks.Add(new DeviceDisk { Name = "C:", Size = 100, Used = 40 });
        device.Disks.Add(new DeviceDisk { Name = "D:", Size = 200, Used = 10 });
        device.Software.Add(new DeviceSoftware { Name = "7-Zip" });
        organisation.AddDevice(device);
        organisation.AddDevice(Device.Register("Other", "refresh", Now));
        context.Organisations.Add(organisation);
        context.Organisations.Add(Organisation.CreateFor(User.Register("bob@example.com", "hash", "SECRET")));
        await context.SaveChangesAsync();

        deviceId = device.Id;
        organisationId = organisation.Id;
        userId = organisation.Users.Single().Id;
    }

    [TearDown]
    public async Task TearDown() => await database.DisposeAsync();

    [TestCase("alice@example.com")]
    [TestCase("ALICE@EXAMPLE.COM")]
    [TestCase("Alice@Example.com")]
    public async Task Users_AreFoundByEmailWithoutRegardToCase(string email)
    {
        await using var context = database.CreateContext();
        var repository = new UserRepository(context);

        Assert.That((await repository.GetByEmailAsync(email))!.Id, Is.EqualTo(userId));
        Assert.That(await repository.ExistsByEmailAsync(email), Is.True);
    }

    [Test]
    public async Task UnknownEmail_IsNotFound()
    {
        await using var context = database.CreateContext();
        var repository = new UserRepository(context);

        Assert.That(await repository.GetByEmailAsync("nobody@example.com"), Is.Null);
        Assert.That(await repository.ExistsByEmailAsync("nobody@example.com"), Is.False);
    }

    [Test]
    public async Task UserWithOrganisation_LoadsTheOrganisation()
    {
        await using var context = database.CreateContext();

        var user = await new UserRepository(context).GetByIdWithOrganisationAsync(userId);

        Assert.That(user!.Organisation.Id, Is.EqualTo(organisationId));
    }

    [Test]
    public async Task DeviceQueries_LoadTheRequestedRelationsFromSqlServer()
    {
        await using var context = database.CreateContext();
        var repository = new DeviceRepository(context);

        Assert.That((await repository.GetByIdWithInformationAsync(deviceId))!.DeviceInformation.OsName, Is.EqualTo("Windows"));
        Assert.That((await repository.GetByIdWithSecurityAsync(deviceId))!.DeviceSecurity.AntivirusEnabled, Is.True);
        Assert.That((await repository.GetByIdWithDisksAsync(deviceId))!.Disks.Select(disk => disk.Name), Is.EquivalentTo(new[] { "C:", "D:" }));
        Assert.That((await repository.GetByIdWithSoftwareAsync(deviceId))!.Software.Select(software => software.Name), Is.EqualTo(new[] { "7-Zip" }));
    }

    [Test]
    public async Task DevicesAreScopedToTheirOrganisation()
    {
        await using var context = database.CreateContext();
        var repository = new DeviceRepository(context);
        var otherOrganisationId = await context.Organisations.Where(organisation => organisation.Id != organisationId).Select(organisation => organisation.Id).FirstAsync();

        Assert.That(await repository.GetByIdAndOrganisationIdAsync(deviceId, organisationId), Is.Not.Null);
        Assert.That(await repository.GetByIdAndOrganisationIdAsync(deviceId, otherOrganisationId), Is.Null);
        Assert.That((await repository.GetByOrganisationIdAsync(organisationId)).Select(device => device.Name), Is.EquivalentTo(new[] { "Laptop", "Other" }));
        Assert.That(await repository.ExistsByIdAsync(deviceId), Is.True);
        Assert.That(await repository.ExistsByIdAsync(deviceId + 1000), Is.False);
    }

    [Test]
    public async Task ReportingDisks_PersistsAdditionsUpdatesAndRemovals()
    {
        await using (var context = database.CreateContext())
        {
            var device = (await new DeviceRepository(context).GetByIdWithDisksAsync(deviceId))!;
            device.ReportDisks(
            [
                new DeviceDisk { Name = "C:", Size = 100, Used = 90, HealthStatus = "OK" },
                new DeviceDisk { Name = "E:", Size = 300, Used = 30 }
            ]);
            await new UnitOfWork(context).SaveChangesAsync();
        }

        await using var verify = database.CreateContext();
        var disks = await verify.DeviceDisks.OrderBy(disk => disk.Name).ToListAsync();
        Assert.That(disks.Select(disk => disk.Name), Is.EqualTo(new[] { "C:", "E:" }));
        Assert.That(disks[0].Used, Is.EqualTo(90));
        Assert.That(disks[0].HealthStatus, Is.EqualTo("OK"));
    }

    [Test]
    public async Task AddingAnOrganisation_IsPersistedByTheUnitOfWork()
    {
        var newOrganisation = Organisation.CreateFor(User.Register("carol@example.com", "hash", "SECRET"));
        await using (var context = database.CreateContext())
        {
            await new OrganisationRepository(context).AddAsync(newOrganisation);
            await new UnitOfWork(context).SaveChangesAsync();
        }

        await using var verify = database.CreateContext();
        var stored = await new OrganisationRepository(verify).GetByHashAsync(newOrganisation.Hash);
        Assert.That(stored, Is.Not.Null);
        Assert.That(await new UserRepository(verify).ExistsByEmailAsync("carol@example.com"), Is.True);
    }

    [Test]
    public async Task AllOrganisations_AreLoadedWithTheirUsersAndDevices()
    {
        await using var context = database.CreateContext();

        var organisations = await new OrganisationRepository(context).GetAllWithUsersAndDevicesAsync();

        var loaded = organisations.Single(organisation => organisation.Id == organisationId);
        Assert.That(organisations, Has.Count.EqualTo(2));
        Assert.That(loaded.Users, Has.Count.EqualTo(1));
        Assert.That(loaded.Devices, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task ACleanupRun_RoundTripsWithItsTargetsAndErrors()
    {
        await using (var context = database.CreateContext())
        {
            var run = DiskCleanupRun.Record(
                deviceId,
                Now,
                Now.AddMinutes(2),
                [
                    new DiskCleanupRunTarget { Target = "/tmp", BytesFreed = 100, FilesDeleted = 3, FilesSkipped = 1 },
                    new DiskCleanupRunTarget { Target = "/var/tmp", BytesFreed = 50, FilesDeleted = 2, FilesSkipped = 0 }
                ],
                ["first", "second"]);
            await new DiskCleanupRunRepository(context).AddAsync(run);
            await new UnitOfWork(context).SaveChangesAsync();
        }

        await using var verify = database.CreateContext();
        var stored = await verify.DiskCleanupRuns.Include(run => run.Targets).SingleAsync();
        Assert.That(stored.DeviceId, Is.EqualTo(deviceId));
        Assert.That(stored.BytesFreed, Is.EqualTo(150));
        Assert.That(stored.FilesDeleted, Is.EqualTo(5));
        Assert.That(stored.FilesSkipped, Is.EqualTo(1));
        Assert.That(stored.Errors, Is.EqualTo($"first{Environment.NewLine}second"));
        Assert.That(stored.Targets.Select(target => target.Target), Is.EquivalentTo(new[] { "/tmp", "/var/tmp" }));
    }
}
