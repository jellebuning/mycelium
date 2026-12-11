using System.Net;
using Mycelium.Contracts.Dto.Device.Security;
using Mycelium.Worker.Modules.Security.Api;
using Mycelium.Worker.Testing;

namespace Mycelium.Worker.Modules.Security.UnitTests.Api;

public class SecurityApiTests
{
    [Test]
    public async Task UpdateSecurityAsync_PutsTheDataOnTheEndpointOfTheDevice()
    {
        var handler = FakeHttpMessageHandler.Json("{}");
        SecurityDto data = new() { AntivirusEnabled = true, LastSecurityScanDto = new LastSecurityScanDto() };

        await new SecurityApi(handler.CreateDeviceClient(), TestDevice.Identity(7)).UpdateSecurityAsync(data, CancellationToken.None);

        var request = handler.Requests.Single();
        Assert.That(request.Method, Is.EqualTo(HttpMethod.Put));
        Assert.That(request.Path, Is.EqualTo("/api/v1/devices/7/security"));
        Assert.That(request.Body, Does.Contain("\"antivirusEnabled\":true"));
    }

    [Test]
    public void UpdateSecurityAsync_ErrorResponse_Throws()
    {
        var handler = FakeHttpMessageHandler.Json("{}", HttpStatusCode.Conflict);
        SecurityDto data = new() { AntivirusEnabled = true, LastSecurityScanDto = new LastSecurityScanDto() };
        var api = new SecurityApi(handler.CreateDeviceClient(), TestDevice.Identity());

        Assert.ThrowsAsync<HttpRequestException>(() => api.UpdateSecurityAsync(data, CancellationToken.None));
    }
}
