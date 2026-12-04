using Mycelium.Worker.Connectivity.Api;
using NSubstitute;

namespace Mycelium.Worker.Connectivity.UnitTests.TestSupport;

internal static class TestDeviceApi
{
    /// <summary>A device API client whose http client points at the fake handler, with the device base address the real registration produces.</summary>
    public static DeviceApiClient Create(TestSession session, FakeHttpMessageHandler handler)
    {
        var factory = Substitute.For<IHttpClientFactory>();
        factory.CreateClient(DeviceApiClient.HttpClientName)
            .Returns(_ => new HttpClient(handler) { BaseAddress = new Uri(session.Options.ApiBaseAddress, $"api/v1/devices/{session.Session.DeviceId}/") });
        return new DeviceApiClient(factory);
    }
}
