using System.Net;
using Mycelium.Contracts.Dto.Device.Information;
using Mycelium.Worker.Modules.Machine.Api;
using Mycelium.Worker.Testing;

namespace Mycelium.Worker.Modules.Machine.UnitTests.Api;

public class MachineApiTests
{
    [Test]
    public async Task UpdateInformationAsync_PutsTheDataOnTheEndpointOfTheDevice()
    {
        var handler = FakeHttpMessageHandler.Json("{}");
        InformationDto data = new() { Processor = "cpu" };

        await new MachineApi(handler.CreateDeviceClient(), TestDevice.Identity(7)).UpdateInformationAsync(data, CancellationToken.None);

        var request = handler.Requests.Single();
        Assert.That(request.Method, Is.EqualTo(HttpMethod.Put));
        Assert.That(request.Path, Is.EqualTo("/api/v1/devices/7"));
        Assert.That(request.Body, Does.Contain("\"processor\":\"cpu\""));
    }

    [Test]
    public void UpdateInformationAsync_ErrorResponse_Throws()
    {
        var handler = FakeHttpMessageHandler.Json("{}", HttpStatusCode.Conflict);
        InformationDto data = new() { Processor = "cpu" };
        var api = new MachineApi(handler.CreateDeviceClient(), TestDevice.Identity());

        Assert.ThrowsAsync<HttpRequestException>(() => api.UpdateInformationAsync(data, CancellationToken.None));
    }
}
