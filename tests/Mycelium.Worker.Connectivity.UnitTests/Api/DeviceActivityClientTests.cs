using System.Net;
using Mycelium.Worker.Connectivity.Api;
using Mycelium.Worker.Testing;

namespace Mycelium.Worker.Connectivity.UnitTests.Api;

public class DeviceActivityClientTests
{
    [Test]
    public async Task PingAsync_PostsToThePingEndpointOfTheDevice()
    {
        var handler = FakeHttpMessageHandler.Json("{}");

        await new DeviceActivityClient(handler.CreateDeviceClient(), TestDevice.Identity(7)).PingAsync(CancellationToken.None);

        Assert.That(handler.Requests.Single().Method, Is.EqualTo(HttpMethod.Post));
        Assert.That(handler.Requests.Single().Path, Is.EqualTo("/api/v1/devices/7/ping"));
    }

    [Test]
    public void PingAsync_ErrorResponse_Throws()
    {
        var handler = FakeHttpMessageHandler.Json("{}", HttpStatusCode.Conflict);

        Assert.ThrowsAsync<HttpRequestException>(() => new DeviceActivityClient(handler.CreateDeviceClient(), TestDevice.Identity()).PingAsync(CancellationToken.None));
    }
}
