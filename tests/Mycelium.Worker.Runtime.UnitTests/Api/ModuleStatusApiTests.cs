using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Runtime.Api;
using Mycelium.Worker.Testing;

namespace Mycelium.Worker.Runtime.UnitTests.Api;

public class ModuleStatusApiTests
{
    [Test]
    public async Task ReportAsync_PutsToTheModuleStatusEndpoint()
    {
        var handler = FakeHttpMessageHandler.Json("{}");

        await new ModuleStatusApi(handler.CreateDeviceClient(), TestDevice.Identity(4))
            .ReportAsync(new ModuleStatusDto("software", false, null, null, null), CancellationToken.None);

        var request = handler.Requests.Single();
        Assert.That(request.Method, Is.EqualTo(HttpMethod.Put));
        Assert.That(request.Path, Is.EqualTo("/api/v1/devices/4/modules/software/status"));
        Assert.That(request.Body, Does.Contain("\"supported\":false"));
    }
}
