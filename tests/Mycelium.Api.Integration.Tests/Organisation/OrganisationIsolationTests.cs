using Mycelium.Api.IntegrationTests.Common;
using NUnit.Framework;
using DeviceEntity = Mycelium.Api.Persistence.Entities.Device;

namespace Mycelium.Api.IntegrationTests.Organisation;

public class OrganisationIsolationTests
{
    [TestCase("GET", "/api/v1/devices/{id}")]
    [TestCase("GET", "/api/v1/devices/{id}/disks")]
    [TestCase("GET", "/api/v1/devices/{id}/security")]
    [TestCase("GET", "/api/v1/devices/{id}/software")]
    [TestCase("POST", "/api/v1/devices/securityScan/{id}")]
    [TestCase("POST", "/api/v1/devices/restartDevice/{id}")]
    [TestCase("POST", "/api/v1/devices/remoteAccess/{id}")]
    [TestCase("POST", "/api/v1/devices/{id}/disk-cleanup")]
    public async Task User_AccessingADeviceOfAnotherOrganisation_ReturnsNotFound(string method, string route)
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();
        var foreignOrganisation = await scope.Fixture.AddOrganisationAsync(Guid.NewGuid());
        var foreignDevice = new DeviceEntity
        {
            Name = "Foreign",
            OrganisationId = foreignOrganisation.Id,
            LastActive = DateTime.UtcNow
        };
        await scope.Fixture.AddDeviceAsync(foreignDevice);
        var url = route.Replace("{id}", foreignDevice.Id.ToString());

        var result = method == "GET" ? await scope.Client.GetAsync(url) : await scope.Client.PostAsync(url);

        result.ShouldBeNotFound();
    }

    [Test]
    public async Task User_AccessingADeviceOfItsOwnOrganisation_IsFound()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();
        await scope.Fixture.AddDeviceAsync(new DeviceEntity
        {
            Name = "Own",
            OrganisationId = scope.User!.OrganisationId
        });
        var id = scope.DbContext.Devices.Single(device => device.Name == "Own").Id;

        var result = await scope.Client.GetAsync($"/api/v1/devices/{id}");

        result.ShouldBeOk();
    }
}
