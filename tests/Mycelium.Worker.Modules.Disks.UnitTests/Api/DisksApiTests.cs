using System.Net;
using Mycelium.Contracts.Dto.Device.Disks;
using Mycelium.Worker.Modules.Disks.Api;
using Mycelium.Worker.Testing;

namespace Mycelium.Worker.Modules.Disks.UnitTests.Api;

public class DisksApiTests
{
    [Test]
    public async Task UpdateDisksAsync_PutsTheDataOnTheEndpointOfTheDevice()
    {
        var handler = FakeHttpMessageHandler.Json("{}");
        List<DiskDto> data = new() { new() { Name = "C:" } };

        await new DisksApi(handler.CreateDeviceClient(), TestDevice.Identity(7)).UpdateDisksAsync(data, CancellationToken.None);

        var request = handler.Requests.Single();
        Assert.That(request.Method, Is.EqualTo(HttpMethod.Put));
        Assert.That(request.Path, Is.EqualTo("/api/v1/devices/7/disks"));
        Assert.That(request.Body, Does.Contain("\"name\":\"C:\""));
    }

    [Test]
    public void UpdateDisksAsync_ErrorResponse_Throws()
    {
        var handler = FakeHttpMessageHandler.Json("{}", HttpStatusCode.Conflict);
        List<DiskDto> data = new() { new() { Name = "C:" } };
        var api = new DisksApi(handler.CreateDeviceClient(), TestDevice.Identity());

        Assert.ThrowsAsync<HttpRequestException>(() => api.UpdateDisksAsync(data, CancellationToken.None));
    }
}
