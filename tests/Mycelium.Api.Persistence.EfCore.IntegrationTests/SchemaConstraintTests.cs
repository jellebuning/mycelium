using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.Entities;
using NUnit.Framework;

namespace Mycelium.Api.Persistence.EfCore.IntegrationTests;

public class SchemaConstraintTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    private MigratedDatabase database = null!;
    private int deviceId;

    [SetUp]
    public async Task SetUp()
    {
        database = await MigratedDatabase.CreateAsync();
        await using var context = database.CreateContext();

        var organisation = Organisation.CreateFor(User.Register("alice@example.com", "hash", "SECRET"));
        var device = Device.Register("Laptop", "refresh", Now);
        device.Disks.Add(new DeviceDisk { Name = "C:" });
        device.Disks.Add(new DeviceDisk { Name = "D:" });
        device.Software.Add(new DeviceSoftware { Name = "7-Zip" });
        organisation.AddDevice(device);
        context.Organisations.Add(organisation);
        await context.SaveChangesAsync();

        context.DiskCleanupRuns.Add(new DiskCleanupRun
        {
            DeviceId = device.Id,
            StartedAt = Now,
            CompletedAt = Now,
            Targets = [new DiskCleanupRunTarget { Target = "/tmp", BytesFreed = 1 }]
        });
        await context.SaveChangesAsync();

        deviceId = device.Id;
    }

    [TearDown]
    public async Task TearDown() => await database.DisposeAsync();

    [Test]
    public async Task DeletingADeviceInTheDatabase_CascadesToItsInformationSecurityDisksSoftwareAndCleanupRuns()
    {
        await using (var context = database.CreateContext())
        {
            await context.Devices.Where(device => device.Id == deviceId).ExecuteDeleteAsync();
        }

        await using var verify = database.CreateContext();
        Assert.That(await verify.DeviceInformation.CountAsync(), Is.Zero);
        Assert.That(await verify.DeviceSecurities.CountAsync(), Is.Zero);
        Assert.That(await verify.DeviceDisks.CountAsync(), Is.Zero);
        Assert.That(await verify.DeviceSoftware.CountAsync(), Is.Zero);
        Assert.That(await verify.DiskCleanupRuns.CountAsync(), Is.Zero);
        Assert.That(await verify.DiskCleanupRunTargets.CountAsync(), Is.Zero);
    }

    [Test]
    public async Task ADiskWithoutADevice_IsRejectedByTheDatabase()
    {
        await using var context = database.CreateContext();

        await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlRawAsync(
            "INSERT INTO DeviceDisks (Name, IsOsDisk, Used, Size, DeviceId) VALUES ('X:', 0, 0, 0, NULL)"));
    }

    [Test]
    public async Task SoftwareWithoutADevice_IsRejectedByTheDatabase()
    {
        await using var context = database.CreateContext();

        await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlRawAsync(
            "INSERT INTO DeviceSoftware (Name, DeviceId) VALUES ('Orphan', NULL)"));
    }

    [Test]
    public async Task ADiskForANonExistentDevice_IsRejectedByTheDatabase()
    {
        await using var context = database.CreateContext();

        await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlRawAsync(
            "INSERT INTO DeviceDisks (Name, IsOsDisk, Used, Size, DeviceId) VALUES ('X:', 0, 0, 0, 999999)"));
    }

    [Test]
    public async Task RemovingADiskFromTheDevice_DeletesTheRowInsteadOfLeavingAnOrphan()
    {
        await using (var context = database.CreateContext())
        {
            var device = await context.Devices.Include(d => d.Disks).SingleAsync();
            device.Disks.Remove(device.Disks.Single(disk => disk.Name == "D:"));
            await context.SaveChangesAsync();
        }

        await using var verify = database.CreateContext();
        Assert.That(await verify.DeviceDisks.Select(disk => disk.Name).ToListAsync(), Is.EqualTo(new[] { "C:" }));
    }

    [Test]
    public async Task ACleanupRunForANonExistentDevice_IsRejectedByTheDatabase()
    {
        await using var context = database.CreateContext();
        context.DiskCleanupRuns.Add(new DiskCleanupRun { DeviceId = 999999, StartedAt = Now, CompletedAt = Now });

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }
}
