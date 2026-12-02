using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using NUnit.Framework;

namespace Mycelium.Api.Persistence.EfCore.UnitTests.Repositories;

public class DeviceRepositoryTests
{
    private TestDatabase database = null!;
    private int deviceId;
    private int organisationId;
    private int otherOrganisationId;

    [SetUp]
    public async Task SetUp()
    {
        database = new TestDatabase();
        await using var seed = database.CreateContext();
        var organisation = new Organisation { Hash = Guid.NewGuid() };
        var other = new Organisation { Hash = Guid.NewGuid() };
        var device = new Device
        {
            Name = "Device 1",
            DeviceInformation = new DeviceInformation { OsName = "Windows" },
            DeviceSecurity = new DeviceSecurity { AntivirusEnabled = true },
            Disks = [new DeviceDisk { Name = "C:", Size = 100, Used = 40 }, new DeviceDisk { Name = "D:", Size = 200, Used = 10 }],
            Software = [new DeviceSoftware { Name = "7-Zip" }]
        };
        organisation.Devices.Add(device);
        organisation.Devices.Add(new Device { Name = "Device 2" });
        other.Devices.Add(new Device { Name = "Foreign" });
        seed.Organisations.AddRange(organisation, other);
        await seed.SaveChangesAsync();
        deviceId = device.Id;
        organisationId = organisation.Id;
        otherOrganisationId = other.Id;
    }

    [Test]
    public async Task ExistsByIdAsync_ReflectsWhetherTheDeviceExists()
    {
        await using var context = database.CreateContext();
        var repository = new DeviceRepository(context);

        Assert.That(await repository.ExistsByIdAsync(deviceId), Is.True);
        Assert.That(await repository.ExistsByIdAsync(9999), Is.False);
    }

    [Test]
    public async Task GetByIdAsync_ReturnsTheDeviceOrNull()
    {
        await using var context = database.CreateContext();
        var repository = new DeviceRepository(context);

        Assert.That((await repository.GetByIdAsync(deviceId))!.Name, Is.EqualTo("Device 1"));
        Assert.That(await repository.GetByIdAsync(9999), Is.Null);
    }

    [Test]
    public async Task GetByIdWithInformationAsync_LoadsTheInformation()
    {
        await using var context = database.CreateContext();

        var device = await new DeviceRepository(context).GetByIdWithInformationAsync(deviceId);

        Assert.That(device!.DeviceInformation.OsName, Is.EqualTo("Windows"));
    }

    [Test]
    public async Task GetByIdWithDisksAsync_LoadsTheDisks()
    {
        await using var context = database.CreateContext();

        var device = await new DeviceRepository(context).GetByIdWithDisksAsync(deviceId);

        Assert.That(device!.Disks.Select(disk => disk.Name), Is.EquivalentTo(new[] { "C:", "D:" }));
    }

    [Test]
    public async Task GetByIdWithSecurityAsync_LoadsTheSecurityInformation()
    {
        await using var context = database.CreateContext();

        var device = await new DeviceRepository(context).GetByIdWithSecurityAsync(deviceId);

        Assert.That(device!.DeviceSecurity.AntivirusEnabled, Is.True);
    }

    [Test]
    public async Task GetByIdWithSoftwareAsync_LoadsTheSoftware()
    {
        await using var context = database.CreateContext();

        var device = await new DeviceRepository(context).GetByIdWithSoftwareAsync(deviceId);

        Assert.That(device!.Software.Select(software => software.Name), Is.EqualTo(new[] { "7-Zip" }));
    }

    [Test]
    public async Task GetByIdAndOrganisationIdAsync_OnlyReturnsDevicesOfThatOrganisation()
    {
        await using var context = database.CreateContext();
        var repository = new DeviceRepository(context);

        Assert.That(await repository.GetByIdAndOrganisationIdAsync(deviceId, organisationId), Is.Not.Null);
        Assert.That(await repository.GetByIdAndOrganisationIdAsync(deviceId, otherOrganisationId), Is.Null);
    }

    [Test]
    public async Task GetByOrganisationIdAsync_ReturnsOnlyThatOrganisationsDevices()
    {
        await using var context = database.CreateContext();

        var devices = await new DeviceRepository(context).GetByOrganisationIdAsync(organisationId);

        Assert.That(devices.Select(device => device.Name), Is.EquivalentTo(new[] { "Device 1", "Device 2" }));
    }

    [Test]
    public async Task RemovingADiskFromTheDevice_DeletesTheDiskRow()
    {
        await using var context = database.CreateContext();
        var repository = new DeviceRepository(context);
        var device = await repository.GetByIdWithDisksAsync(deviceId);

        device!.Disks.Remove(device.Disks.Single(disk => disk.Name == "D:"));
        await new UnitOfWork(context).SaveChangesAsync();

        await using var verify = database.CreateContext();
        Assert.That(await verify.DeviceDisks.Select(disk => disk.Name).ToListAsync(), Is.EqualTo(new[] { "C:" }));
    }

    [Test]
    public async Task DeletingADevice_DeletesItsDisks()
    {
        await using var context = database.CreateContext();
        var repository = new DeviceRepository(context);
        var device = await repository.GetByIdWithDisksAsync(deviceId);

        context.Devices.Remove(device!);
        await new UnitOfWork(context).SaveChangesAsync();

        await using var verify = database.CreateContext();
        Assert.That(await verify.DeviceDisks.CountAsync(), Is.Zero);
    }

    [Test]
    public async Task RemovingSoftwareFromTheDevice_DeletesTheSoftwareRow()
    {
        await using var context = database.CreateContext();
        var repository = new DeviceRepository(context);
        var device = await repository.GetByIdWithSoftwareAsync(deviceId);

        device!.Software.Clear();
        await new UnitOfWork(context).SaveChangesAsync();

        await using var verify = database.CreateContext();
        Assert.That(await verify.DeviceSoftware.CountAsync(), Is.Zero);
    }

    [Test]
    public async Task DeletingADevice_DeletesItsSoftware()
    {
        await using var context = database.CreateContext();
        var repository = new DeviceRepository(context);
        var device = await repository.GetByIdWithSoftwareAsync(deviceId);

        context.Devices.Remove(device!);
        await new UnitOfWork(context).SaveChangesAsync();

        await using var verify = database.CreateContext();
        Assert.That(await verify.DeviceSoftware.CountAsync(), Is.Zero);
    }
}
