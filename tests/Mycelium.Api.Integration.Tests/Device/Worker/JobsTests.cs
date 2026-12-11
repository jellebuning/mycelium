using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Mycelium.Api.IntegrationTests.Common;
using Mycelium.Contracts.Dto.Device.Jobs;
using NUnit.Framework;
using JobRunStatus = Mycelium.Contracts.Dto.Device.Jobs.JobRunStatus;

namespace Mycelium.Api.IntegrationTests.Device.Worker;

public class JobsTests
{
    private static readonly JsonSerializerOptions WireOptions = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    [Test]
    public async Task Unauthorized_GetJobs_ShouldReturnUnauthorized()
    {
        await using var scope = new TestScope();

        var result = await scope.Client.GetAsync("/api/v1/devices/1/jobs");

        result.ShouldBeUnauthorized();
    }

    [Test]
    public async Task AuthorizedDevice_GetJobs_ShouldReturnTheOrganisationDefaults()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var device = scope.DbContext.Devices.Single();

        var result = await scope.Client.GetAsync($"/api/v1/devices/{device.Id}/jobs");

        result.ShouldBeOk();
        var definitions = (await result.Content.DeserializeAsync<List<JobDefinitionDto>>(serializerOptions: WireOptions))!;
        var disk = definitions.Single(d => d.Key == "disk");
        Assert.That(disk.Kind, Is.EqualTo(JobKind.Collector));
        Assert.That(disk.Triggers, Is.EqualTo(JobTriggerType.OnStartup | JobTriggerType.Scheduled));
        Assert.That(definitions.Single(d => d.Key == "disk-cleanup").Triggers, Is.EqualTo(JobTriggerType.OnCommand));
        Assert.That(await scope.DbContext.JobDefinitions.CountAsync(), Is.EqualTo(definitions.Count));
    }

    [Test]
    public async Task AuthorizedDevice_GetJobsOfAnotherDevice_ShouldReturnForbidden()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var device = scope.DbContext.Devices.Single();

        var result = await scope.Client.GetAsync($"/api/v1/devices/{device.Id + 1}/jobs");

        result.ShouldBeForbidden();
    }

    [Test]
    public async Task AuthorizedDevice_ReportModuleStatus_ShouldStoreIt()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var device = scope.DbContext.Devices.Single();
        var payload = new ModuleStatusDto("software", false, null, null, null);

        var result = await scope.Client.PutAsync($"/api/v1/devices/{device.Id}/modules/software/status", payload);

        result.ShouldBeOk();
        var status = await scope.DbContext.ModuleStatuses.SingleAsync();
        Assert.That(status.Key, Is.EqualTo("software"));
        Assert.That(status.Supported, Is.False);
    }

    [Test]
    public async Task AuthorizedDevice_ReportStatusForAnUnknownModule_ShouldReturnBadRequest()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var device = scope.DbContext.Devices.Single();

        var result = await scope.Client.PutAsync($"/api/v1/devices/{device.Id}/modules/nope/status", new ModuleStatusDto("nope", true, null, null, null));

        result.ShouldBeBadRequest();
    }

    [Test]
    public async Task AuthorizedDevice_ReportJobFailureWithoutARun_ShouldStoreAFailedRun()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var device = scope.DbContext.Devices.Single();
        var now = DateTime.UtcNow;
        var payload = new JobRunEnvelopeDto(null, JobRunStatus.Failed, now, now.AddSeconds(1), "boom");

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id}/jobs/disk-cleanup/failure", payload);

        result.ShouldBeOk();
        var run = await scope.DbContext.DiskCleanupRuns.SingleAsync();
        Assert.That(run.Status, Is.EqualTo(Mycelium.Api.Persistence.Entities.JobRunStatus.Failed));
        Assert.That(run.Error, Is.EqualTo("boom"));
    }

    [Test]
    public async Task AuthorizedDevice_ReportASuccessAsFailure_ShouldReturnBadRequest()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var device = scope.DbContext.Devices.Single();
        var now = DateTime.UtcNow;

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id}/jobs/disk-cleanup/failure", new JobRunEnvelopeDto(null, JobRunStatus.Succeeded, now, now, null));

        result.ShouldBeBadRequest();
    }
}
