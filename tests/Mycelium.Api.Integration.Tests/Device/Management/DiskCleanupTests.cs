using System.Net;
using Microsoft.EntityFrameworkCore;
using Mycelium.Api.IntegrationTests.Common;
using Mycelium.Contracts.DTO.Device.DiskCleanup;
using NUnit.Framework;
using DeviceEntity = Mycelium.Api.Persistence.Entities.Device;

namespace Mycelium.Api.IntegrationTests.Device.Management;

public class DiskCleanupTests
{
    [Test]
    public async Task Unauthorized_TriggerDiskCleanup_ShouldReturnUnauthorized()
    {
        await using var scope = new TestScope();

        var result = await scope.Client.PostAsync("/api/v1/devices/1/disk-cleanup");

        result.ShouldBeUnauthorized();
    }

    [Test]
    public async Task AuthorizedDevice_TriggerDiskCleanup_ShouldReturnForbidden()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();

        var result = await scope.Client.PostAsync("/api/v1/devices/1/disk-cleanup");

        result.ShouldBeForbidden();
    }

    [Test]
    public async Task User_TriggerDiskCleanupForUnknownDevice_ShouldReturnNotFound()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();

        var result = await scope.Client.PostAsync("/api/v1/devices/9999/disk-cleanup");

        result.ShouldBeNotFound();
    }

    [Test]
    public async Task User_TriggerDiskCleanupForDeviceInOtherOrganisation_ShouldReturnNotFound()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();
        var otherOrganisation = await scope.Fixture.AddOrganisationAsync(Guid.NewGuid());
        await scope.Fixture.AddDeviceAsync(new DeviceEntity
        {
            Name = "Foreign device",
            OrganisationId = otherOrganisation.Id,
            LastActive = DateTime.UtcNow
        });
        var foreignDevice = await scope.DbContext.Devices.SingleAsync(d => d.OrganisationId == otherOrganisation.Id);

        var result = await scope.Client.PostAsync($"/api/v1/devices/{foreignDevice.Id}/disk-cleanup");

        result.ShouldBeNotFound();
    }

    [Test]
    public async Task User_TriggerDiskCleanupForOfflineDevice_ShouldReturnConflictInsteadOfThrowing()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();
        await scope.AddDeviceAsync();
        var device = scope.Organisation.Devices.Single();

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id}/disk-cleanup");

        Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
    }

    [Test]
    public async Task User_TriggerDiskCleanupForOnlineDeviceWithoutConnection_ShouldReturnConflict()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();
        await scope.AddDeviceAsync();
        var device = scope.Organisation.Devices.Single();
        device.LastActive = DateTime.UtcNow;
        await scope.DbContext.SaveChangesAsync();

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id}/disk-cleanup");

        Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
    }

    [Test]
    public async Task User_TriggerDiskCleanupWithInvalidMinimumAge_ShouldReturnBadRequest()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();
        await scope.AddDeviceAsync();
        var device = scope.Organisation.Devices.Single();

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id}/disk-cleanup", new { MinimumAgeHours = 0 });

        result.ShouldBeBadRequest();
    }

    [Test]
    public async Task AuthorizedDevice_ReportDiskCleanupResult_ShouldStoreRun()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var device = scope.DbContext.Devices.Single();
        var started = DateTime.UtcNow;
        var payload = new DiskCleanupResultDto(started, started.AddSeconds(5), [new DiskCleanupTargetDto("/tmp", 2048, 4, 1)], ["warning"]);

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id}/disk-cleanup/result", payload);

        result.ShouldBeOk();
        var run = await scope.DbContext.DiskCleanupRuns.Include(r => r.Targets).SingleAsync();
        Assert.That(run.DeviceId, Is.EqualTo(device.Id));
        Assert.That(run.BytesFreed, Is.EqualTo(2048));
        Assert.That(run.Targets, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task AuthorizedDevice_ReportDiskCleanupResultForAnotherDevice_ShouldReturnForbidden()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var device = scope.DbContext.Devices.Single();
        var payload = new DiskCleanupResultDto(DateTime.UtcNow, DateTime.UtcNow, [], []);

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id + 1}/disk-cleanup/result", payload);

        result.ShouldBeForbidden();
    }

    [Test]
    public async Task Unauthorized_ReportDiskCleanupResult_ShouldReturnUnauthorized()
    {
        await using var scope = new TestScope();
        var payload = new DiskCleanupResultDto(DateTime.UtcNow, DateTime.UtcNow, [], []);

        var result = await scope.Client.PostAsync("/api/v1/devices/1/disk-cleanup/result", payload);

        result.ShouldBeUnauthorized();
    }
}
