using System.Net;
using Mycelium.Contracts.Dto.Device.Software;
using Mycelium.Worker.Modules.Software.Api;
using Mycelium.Worker.Testing;

namespace Mycelium.Worker.Modules.Software.UnitTests.Api;

public class SoftwareApiTests
{
    [Test]
    public async Task UpdateSoftwareAsync_PutsTheDataOnTheEndpointOfTheDevice()
    {
        var handler = FakeHttpMessageHandler.Json("{}");
        List<SoftwareDto> data = new() { new() { Name = "7-Zip" } };

        await new SoftwareApi(handler.CreateDeviceClient(), TestDevice.Identity(7)).UpdateSoftwareAsync(data, CancellationToken.None);

        var request = handler.Requests.Single();
        Assert.That(request.Method, Is.EqualTo(HttpMethod.Put));
        Assert.That(request.Path, Is.EqualTo("/api/v1/devices/7/software"));
        Assert.That(request.Body, Does.Contain("\"name\":\"7-Zip\""));
    }

    [Test]
    public void UpdateSoftwareAsync_ErrorResponse_Throws()
    {
        var handler = FakeHttpMessageHandler.Json("{}", HttpStatusCode.Conflict);
        List<SoftwareDto> data = new() { new() { Name = "7-Zip" } };
        var api = new SoftwareApi(handler.CreateDeviceClient(), TestDevice.Identity());

        Assert.ThrowsAsync<HttpRequestException>(() => api.UpdateSoftwareAsync(data, CancellationToken.None));
    }
}
