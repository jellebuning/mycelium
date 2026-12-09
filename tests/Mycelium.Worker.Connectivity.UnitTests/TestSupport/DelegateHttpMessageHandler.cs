namespace Mycelium.Worker.Connectivity.UnitTests.TestSupport;

/// <summary>An inner handler whose answer is an async function, so a test can hold requests back and let them overlap.</summary>
internal sealed class DelegateHttpMessageHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> respond) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => respond(request);
}
