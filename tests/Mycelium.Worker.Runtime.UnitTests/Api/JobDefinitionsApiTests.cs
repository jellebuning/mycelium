using Mycelium.Worker.Runtime.Api;
using Mycelium.Worker.Testing;

namespace Mycelium.Worker.Runtime.UnitTests.Api;

public class JobDefinitionsApiTests
{
    [Test]
    public async Task GetDefinitionsAsync_ReadsTheDefinitionsOfTheDevice()
    {
        var handler = FakeHttpMessageHandler.Json("""[{"key":"disk","kind":"Collector","triggers":"OnStartup, Scheduled","cron":"*/10 * * * *","timeoutSeconds":60,"enabled":true}]""");

        var definitions = await new JobDefinitionsApi(handler.CreateDeviceClient(), TestDevice.Identity(7)).GetDefinitionsAsync(CancellationToken.None);

        Assert.That(handler.Requests.Single().Path, Is.EqualTo("/api/v1/devices/7/jobs"));
        var disk = definitions.Single();
        Assert.That(disk.Kind, Is.EqualTo(Mycelium.Contracts.Dto.Device.Jobs.JobKind.Collector));
        Assert.That(disk.Triggers, Is.EqualTo(Mycelium.Contracts.Dto.Device.Jobs.JobTriggerType.OnStartup | Mycelium.Contracts.Dto.Device.Jobs.JobTriggerType.Scheduled));
        Assert.That(disk.Cron, Is.EqualTo("*/10 * * * *"));
        Assert.That(disk.TimeoutSeconds, Is.EqualTo(60));
    }

    [Test]
    public async Task GetDefinitionsAsync_ReturnsAnEmptyListForAnEmptyBody()
    {
        var handler = FakeHttpMessageHandler.Json("null");

        var definitions = await new JobDefinitionsApi(handler.CreateDeviceClient(), TestDevice.Identity()).GetDefinitionsAsync(CancellationToken.None);

        Assert.That(definitions, Is.Empty);
    }
}
