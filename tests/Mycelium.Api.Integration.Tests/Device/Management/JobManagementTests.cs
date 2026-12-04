using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Mycelium.Api.IntegrationTests.Common;
using Mycelium.Contracts.Dto.Device.Jobs;
using NUnit.Framework;

namespace Mycelium.Api.IntegrationTests.Device.Management;

public class JobManagementTests
{
    private static readonly JsonSerializerOptions WireOptions = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    private static UpdateJobDefinitionRequest Update(string? cron = "*/15 * * * *", int timeout = 90, bool enabled = true, JobTriggerType triggers = JobTriggerType.Scheduled) =>
        new(triggers, cron, timeout, enabled);

    [Test]
    public async Task Unauthorized_ListDefinitions_ShouldReturnUnauthorized()
    {
        await using var scope = new TestScope();

        var result = await scope.Client.GetAsync("/api/v1/organisations/1/jobs");

        result.ShouldBeUnauthorized();
    }

    [Test]
    public async Task AuthorizedDevice_ListDefinitions_ShouldReturnForbidden()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();

        var result = await scope.Client.GetAsync("/api/v1/organisations/1/jobs");

        result.ShouldBeForbidden();
    }

    [Test]
    public async Task User_ListDefinitions_ShouldReturnTheSeededDefaults()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();

        var result = await scope.Client.GetAsync($"/api/v1/organisations/{scope.Organisation.Id}/jobs");

        result.ShouldBeOk();
        var definitions = (await result.Content.DeserializeAsync<List<JobDefinitionDto>>(serializerOptions: WireOptions))!;
        Assert.That(definitions.Select(d => d.Key), Does.Contain("disk").And.Contain("disk-cleanup"));
    }

    [Test]
    public async Task User_ListDefinitionsOfUnknownOrganisation_ShouldReturnNotFound()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();

        var result = await scope.Client.GetAsync("/api/v1/organisations/99999/jobs");

        result.ShouldBeNotFound();
    }

    [Test]
    public async Task User_UpdateDefinition_ShouldStoreIt()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();

        var result = await scope.Client.PutAsync($"/api/v1/organisations/{scope.Organisation.Id}/jobs/disk", Update());

        result.ShouldBeOk();
        var stored = await scope.DbContext.JobDefinitions.AsNoTracking().SingleAsync(d => d.Key == "disk");
        Assert.That(stored.Cron, Is.EqualTo("*/15 * * * *"));
        Assert.That(stored.TimeoutSeconds, Is.EqualTo(90));
    }

    [Test]
    public async Task User_UpdateDefinitionWithInvalidCron_ShouldReturnBadRequest()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();

        var result = await scope.Client.PutAsync($"/api/v1/organisations/{scope.Organisation.Id}/jobs/disk", Update(cron: "not a cron"));

        result.ShouldBeBadRequest();
    }

    [Test]
    public async Task User_UpdateScheduledDefinitionWithoutCron_ShouldReturnBadRequest()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();

        var result = await scope.Client.PutAsync($"/api/v1/organisations/{scope.Organisation.Id}/jobs/disk", Update(cron: null));

        result.ShouldBeBadRequest();
    }

    [Test]
    public async Task User_UpdateUnknownJob_ShouldReturnBadRequest()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();

        var result = await scope.Client.PutAsync($"/api/v1/organisations/{scope.Organisation.Id}/jobs/nope", Update());

        result.ShouldBeBadRequest();
    }

    [Test]
    public async Task User_SetOverride_ShouldWinOverTheDefaultForThatDeviceOnly()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();
        await scope.AddDeviceAsync();
        var device = scope.Organisation.Devices.Single();

        var result = await scope.Client.PutAsync($"/api/v1/devices/{device.Id}/jobs/disk/override", new SetJobOverrideRequest(false, null, 5));

        result.ShouldBeOk();
        var effective = (await result.Content.DeserializeAsync<JobDefinitionDto>(serializerOptions: WireOptions))!;
        Assert.That(effective.Enabled, Is.False);
        Assert.That(effective.TimeoutSeconds, Is.EqualTo(5));
        Assert.That(effective.Cron, Is.EqualTo("*/10 * * * *"));
    }

    [Test]
    public async Task User_ClearOverride_ShouldRestoreTheDefault()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();
        await scope.AddDeviceAsync();
        var device = scope.Organisation.Devices.Single();
        await scope.Client.PutAsync($"/api/v1/devices/{device.Id}/jobs/disk/override", new SetJobOverrideRequest(false, null, null));

        var result = await scope.Client.DeleteAsync($"/api/v1/devices/{device.Id}/jobs/disk/override");

        result.ShouldBeOk();
        var effective = (await result.Content.DeserializeAsync<JobDefinitionDto>(serializerOptions: WireOptions))!;
        Assert.That(effective.Enabled, Is.True);
        Assert.That(await scope.DbContext.DeviceJobOverrides.AnyAsync(), Is.False);
    }

    [Test]
    public async Task User_SetOverrideWithInvalidCron_ShouldReturnBadRequest()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();
        await scope.AddDeviceAsync();
        var device = scope.Organisation.Devices.Single();

        var result = await scope.Client.PutAsync($"/api/v1/devices/{device.Id}/jobs/disk/override", new SetJobOverrideRequest(null, "nope", null));

        result.ShouldBeBadRequest();
    }

    [Test]
    public async Task User_SetOverrideOnUnknownDevice_ShouldReturnNotFound()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();

        var result = await scope.Client.PutAsync("/api/v1/devices/99999/jobs/disk/override", new SetJobOverrideRequest(false, null, null));

        result.ShouldBeNotFound();
    }

    [Test]
    public async Task User_GetModules_ShouldReturnTheReportedStatuses()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();
        await scope.AddDeviceAsync();
        var device = scope.Organisation.Devices.Single();
        scope.DbContext.ModuleStatuses.Add(new Persistence.Entities.ModuleStatus { DeviceId = device.Id, Key = "software", Supported = false });
        await scope.DbContext.SaveChangesAsync();

        var result = await scope.Client.GetAsync($"/api/v1/devices/{device.Id}/modules");

        result.ShouldBeOk();
        var statuses = (await result.Content.DeserializeAsync<List<ModuleStatusDto>>(serializerOptions: WireOptions))!;
        Assert.That(statuses.Single().Key, Is.EqualTo("software"));
        Assert.That(statuses.Single().Supported, Is.False);
    }

    [Test]
    public async Task User_GetModulesOfUnknownDevice_ShouldReturnNotFound()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();

        var result = await scope.Client.GetAsync("/api/v1/devices/99999/modules");

        result.ShouldBeNotFound();
    }
}
