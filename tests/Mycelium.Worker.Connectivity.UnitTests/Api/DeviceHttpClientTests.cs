using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Connectivity.Api;
using Mycelium.Worker.Connectivity.Authentication;
using Mycelium.Worker.Connectivity.UnitTests.TestSupport;

namespace Mycelium.Worker.Connectivity.UnitTests.Api;

public class DeviceHttpClientTests
{
    [Test]
    public async Task TheDeviceClient_IsConfiguredWithTheDeviceBaseAddressAfterRegistration()
    {
        using var test = new TestSession(stored: TestSession.Device(7));
        var services = new ServiceCollection();
        services.AddWorkerConnectivity(test.Options);
        await using var provider = services.BuildServiceProvider();
        await provider.GetRequiredService<DeviceSession>().RegisterAsync(CancellationToken.None);

        var client = provider.GetRequiredService<IHttpClientFactory>().CreateClient(DeviceApiClient.HttpClientName);

        Assert.That(client.BaseAddress, Is.EqualTo(new Uri("https://api.test/api/v1/devices/7/")));
    }
}
