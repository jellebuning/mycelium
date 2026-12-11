using Mycelium.Worker.Abstractions.Api;
using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Connectivity.Authentication;
using Mycelium.Worker.Connectivity.UnitTests.TestSupport;
using Mycelium.Worker.Testing;

namespace Mycelium.Worker.Connectivity.UnitTests.Api;

public class DeviceHttpClientTests
{
    [Test]
    public async Task AnyFactoryClient_CallsTheDevicesEndpointWithTheBearerToken()
    {
        using var test = new TestSession(stored: TestSession.Device(7));
        var handler = FakeHttpMessageHandler.Json("[]");
        var services = new ServiceCollection();
        services.AddWorkerConnectivity(test.Options);
        services.AddHttpClient("module").ConfigurePrimaryHttpMessageHandler(() => handler);
        await using var provider = services.BuildServiceProvider();
        await provider.GetRequiredService<DeviceSession>().RegisterAsync(CancellationToken.None);

        await provider.GetRequiredService<IHttpClientFactory>().CreateClient("module").GetAsync("7/jobs");

        Assert.That(handler.Requests.Single().Path, Is.EqualTo("/api/v1/devices/7/jobs"));
        Assert.That(handler.Requests.Single().Authorization, Is.EqualTo("Bearer access"));
    }

    [Test]
    public async Task AnyFactoryClient_DoesNotSendTheTokenToOtherHosts()
    {
        using var test = new TestSession(stored: TestSession.Device(7));
        var handler = FakeHttpMessageHandler.Json("[]");
        var services = new ServiceCollection();
        services.AddWorkerConnectivity(test.Options);
        services.AddHttpClient("module").ConfigurePrimaryHttpMessageHandler(() => handler);
        await using var provider = services.BuildServiceProvider();
        await provider.GetRequiredService<DeviceSession>().RegisterAsync(CancellationToken.None);

        await provider.GetRequiredService<IHttpClientFactory>().CreateClient("module").GetAsync("https://elsewhere.test/file");

        Assert.That(handler.Requests.Single().Authorization, Is.Null);
    }

    [Test]
    public async Task AnyFactoryClient_RetriesAConnectionThatIsRefused()
    {
        using var test = new TestSession(stored: TestSession.Device(7));
        var attempts = 0;
        var handler = new FakeHttpMessageHandler(_ => ++attempts <= 2
            ? throw new HttpRequestException(HttpRequestError.ConnectionError, "Connection refused")
            : new HttpResponseMessage(HttpStatusCode.OK));
        var provider = await BuildAsync(test, handler);

        var response = await provider.GetRequiredService<IHttpClientFactory>().CreateClient("module").GetAsync("7/jobs");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(handler.Requests, Has.Count.EqualTo(3));
    }

    [Test]
    public async Task AnyFactoryClient_DoesNotRetryAnErrorResponse()
    {
        using var test = new TestSession(stored: TestSession.Device(7));
        var handler = FakeHttpMessageHandler.Json("{}", HttpStatusCode.InternalServerError);
        var provider = await BuildAsync(test, handler);

        var response = await provider.GetRequiredService<IHttpClientFactory>().CreateClient("module").GetAsync("7/jobs");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
        Assert.That(handler.Requests, Has.Count.EqualTo(1));
    }

    private static async Task<ServiceProvider> BuildAsync(TestSession test, FakeHttpMessageHandler handler)
    {
        var services = new ServiceCollection();
        services.AddWorkerConnectivity(test.Options);
        services.AddHttpClient("module").ConfigurePrimaryHttpMessageHandler(() => handler);
        var provider = services.BuildServiceProvider();
        await provider.GetRequiredService<DeviceSession>().RegisterAsync(CancellationToken.None);
        return provider;
    }

    [Test]
    public async Task TheDeviceSession_IsTheDeviceIdentityModulesUse()
    {
        using var test = new TestSession(stored: TestSession.Device(7));
        var services = new ServiceCollection();
        services.AddWorkerConnectivity(test.Options);
        await using var provider = services.BuildServiceProvider();
        await provider.GetRequiredService<DeviceSession>().RegisterAsync(CancellationToken.None);

        Assert.That(provider.GetRequiredService<IDeviceIdentity>().DeviceId, Is.EqualTo(7));
    }
}
