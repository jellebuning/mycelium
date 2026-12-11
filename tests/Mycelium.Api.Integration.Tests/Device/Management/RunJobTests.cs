using System.Net;
using Mycelium.Api.IntegrationTests.Common;
using NUnit.Framework;

namespace Mycelium.Api.IntegrationTests.Device.Management;

public class RunJobTests
{
    [Test]
    public async Task Unauthorized_RunJob_ShouldReturnUnauthorized()
    {
        await using var scope = new TestScope();

        var result = await scope.Client.PostAsync("/api/v1/devices/1/jobs/disk-cleanup/run");

        result.ShouldBeUnauthorized();
    }

    [Test]
    public async Task AuthorizedDevice_RunJob_ShouldReturnForbidden()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();

        var result = await scope.Client.PostAsync("/api/v1/devices/1/jobs/disk-cleanup/run");

        result.ShouldBeForbidden();
    }

    [Test]
    public async Task User_RunUnknownJob_ShouldReturnNotFound()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();
        await scope.AddDeviceAsync();
        var device = scope.Organisation.Devices.Single();

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id}/jobs/nope/run");

        result.ShouldBeNotFound();
    }

    [Test]
    public async Task User_RunJobOnUnknownDevice_ShouldReturnNotFound()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();

        var result = await scope.Client.PostAsync("/api/v1/devices/9999/jobs/disk-cleanup/run");

        result.ShouldBeNotFound();
    }

    [Test]
    public async Task User_RunJobOnOfflineDevice_ShouldFailFastWithConflict()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();
        await scope.AddDeviceAsync();
        var device = scope.Organisation.Devices.Single();

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id}/jobs/disk-cleanup/run");

        Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
    }

    [Test]
    public async Task User_RunJobOnOnlineDeviceWithoutConnection_ShouldReturnConflictAndFailTheRun()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();
        await scope.AddDeviceAsync();
        var device = scope.Organisation.Devices.Single();
        device.LastActive = DateTime.UtcNow;
        await scope.DbContext.SaveChangesAsync();

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id}/jobs/disk-cleanup/run");

        Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        var run = scope.DbContext.DiskCleanupRuns.Single();
        Assert.That(run.Status, Is.EqualTo(Mycelium.Api.Persistence.Entities.JobRunStatus.Failed));
    }
}
