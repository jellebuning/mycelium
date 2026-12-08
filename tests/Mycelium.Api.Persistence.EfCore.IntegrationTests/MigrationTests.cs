using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace Mycelium.Api.Persistence.EfCore.IntegrationTests;

public class MigrationTests
{
    [Test]
    public async Task Migrations_ApplyToAnEmptyDatabase_AndLeaveNothingPending()
    {
        await using var database = await MigratedDatabase.CreateAsync();
        await using var context = database.CreateContext();

        Assert.That(await context.Database.GetPendingMigrationsAsync(), Is.Empty);
        Assert.That(await context.Database.GetAppliedMigrationsAsync(), Is.Not.Empty);
    }

    [Test]
    public async Task TheModel_MatchesTheMigrations()
    {
        await using var database = await MigratedDatabase.CreateAsync();
        await using var context = database.CreateContext();

        Assert.That(context.Database.HasPendingModelChanges(), Is.False, "Add a migration for the model changes.");
    }

    [Test]
    public async Task TheMigratorAbstraction_AppliesMigrationsToAnEmptyDatabase()
    {
        await using var database = await MigratedDatabase.CreateAsync();
        await using var context = database.CreateContext();

        await new DatabaseMigrator(context).MigrateAsync();

        Assert.That(await context.Database.GetPendingMigrationsAsync(), Is.Empty);
    }

    [Test]
    public async Task Migrations_CanBeAppliedTwiceWithoutError()
    {
        await using var database = await MigratedDatabase.CreateAsync();
        await using var context = database.CreateContext();

        await Assert.DoesNotThrowAsync(() => context.Database.MigrateAsync());
    }

    [Test]
    public async Task DeviceOwnsInformationAndSecurity_KeepsTheLinksOfExistingRowsAndDropsOrphans()
    {
        await using var database = await MigratedDatabase.CreateAsync("20261203181052_AddSimpleJobRuns");
        await using var context = database.CreateContext();

        // The rows are created in a different order than the devices, so a wrong link shows.
        await context.Database.ExecuteSqlRawAsync("""
            INSERT INTO Organisations (Hash) VALUES (NEWID());
            DECLARE @org int = SCOPE_IDENTITY();

            INSERT INTO DeviceInformation (OsName) VALUES ('Orphan'), ('WinB'), ('WinA');
            INSERT INTO DeviceSecurities (AntispywareEnabled, AntivirusEnabled, DomainFirewallEnabled, IsVirtualMachine, NisEnabled,
                PrivateFirewallEnabled, PublicFirewallEnabled, RealTimeProtectionEnabled, TamperProtectionEnabled)
            VALUES (0, 0, 0, 0, 1, 0, 0, 0, 0), (0, 0, 0, 0, 0, 0, 0, 0, 0), (0, 1, 0, 0, 0, 0, 0, 0, 0);

            DECLARE @infoB int = (SELECT Id FROM DeviceInformation WHERE OsName = 'WinB');
            DECLARE @infoA int = (SELECT Id FROM DeviceInformation WHERE OsName = 'WinA');
            DECLARE @secB int = (SELECT MIN(Id) + 1 FROM DeviceSecurities);
            DECLARE @secA int = (SELECT MIN(Id) + 2 FROM DeviceSecurities);
            INSERT INTO Devices (CreatedOn, LastActive, Name, OrganisationId, DeviceInformationId, DeviceSecurityId)
            VALUES (SYSUTCDATETIME(), SYSUTCDATETIME(), 'A', @org, @infoA, @secA),
                   (SYSUTCDATETIME(), SYSUTCDATETIME(), 'B', @org, @infoB, @secB);
            """);

        await context.Database.MigrateAsync();

        var devices = await context.Devices.Include(device => device.DeviceInformation).Include(device => device.DeviceSecurity)
            .ToDictionaryAsync(device => device.Name);
        Assert.That(devices["A"].DeviceInformation.OsName, Is.EqualTo("WinA"));
        Assert.That(devices["A"].DeviceSecurity.AntivirusEnabled, Is.True);
        Assert.That(devices["B"].DeviceInformation.OsName, Is.EqualTo("WinB"));
        Assert.That(devices["B"].DeviceSecurity.AntivirusEnabled, Is.False);
        Assert.That(await context.DeviceInformation.CountAsync(), Is.EqualTo(2), "The row no device used is removed.");
        Assert.That(await context.DeviceSecurities.CountAsync(), Is.EqualTo(2), "The row no device used is removed.");
    }
}
