using System.Net;
using System.Text;

namespace Mycelium.Worker.Testing;

/// <summary>Answers every request with the queued responder and records the requests it received.</summary>
internal sealed class FakeHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
{
    public List<(HttpMethod Method, string Path, string Body, string? Authorization)> Requests { get; } = [];

    public static FakeHttpMessageHandler Json(string json, HttpStatusCode status = HttpStatusCode.OK) =>
        new(_ => new HttpResponseMessage(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") });

    /// <summary>An http client like the one Connectivity configures: the base address is the devices endpoint.</summary>
    public HttpClient CreateDeviceClient() => new(this) { BaseAddress = new Uri("https://api.test/api/v1/devices/") };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
        Requests.Add((request.Method, request.RequestUri!.PathAndQuery, body, request.Headers.Authorization?.ToString()));
        return responder(request);
    }
}
