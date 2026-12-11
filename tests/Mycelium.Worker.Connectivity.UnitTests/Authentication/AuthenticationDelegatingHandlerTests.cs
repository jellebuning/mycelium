using Mycelium.Worker.Testing;
using System.Net;
using System.Text;
using Mycelium.Worker.Connectivity.Authentication;
using Mycelium.Worker.Connectivity.UnitTests.TestSupport;

namespace Mycelium.Worker.Connectivity.UnitTests.Authentication;

public class AuthenticationDelegatingHandlerTests
{
    private static HttpClient CreateClient(TestSession test, FakeHttpMessageHandler inner) =>
        new(new AuthenticationDelegatingHandler(test.Credentials, test.Options) { InnerHandler = inner }) { BaseAddress = test.Options.ApiBaseAddress };

    [Test]
    public async Task Send_AddsTheBearerToken()
    {
        using var test = await TestSession.RegisteredAsync();
        string? authorization = null;
        var inner = new FakeHttpMessageHandler(request =>
        {
            authorization = request.Headers.Authorization?.ToString();
            return new HttpResponseMessage(HttpStatusCode.OK);
        });

        await CreateClient(test, inner).GetAsync("api/v1/ping");

        Assert.That(authorization, Is.EqualTo("Bearer access"));
    }

    [Test]
    public async Task Send_OnExpiredJwt_RefreshesTheTokensAndRetriesOnce()
    {
        using var test = await TestSession.RegisteredAsync();
        var authorizations = new List<string?>();
        var inner = new FakeHttpMessageHandler(request =>
        {
            authorizations.Add(request.Headers.Authorization?.ToString());
            if (request.RequestUri!.AbsolutePath.EndsWith("auth/refresh", StringComparison.Ordinal))
            {
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("""{"accessToken":"new-access","refreshToken":"new-refresh"}""", Encoding.UTF8, "application/json")
                };
            }

            return authorizations.Count == 1
                ? new HttpResponseMessage(HttpStatusCode.Unauthorized) { Content = new StringContent("Expired JWT") }
                : new HttpResponseMessage(HttpStatusCode.OK);
        });

        var response = await CreateClient(test, inner).GetAsync("api/v1/ping");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(authorizations, Is.EqualTo(new[] { "Bearer access", "Bearer access", "Bearer new-access" }));
        Assert.That(test.Credentials.Current!.RefreshToken, Is.EqualTo("new-refresh"));
        Assert.That(File.ReadAllText(test.Options.CredentialsPath), Does.Contain("new-access"));
    }

    [Test]
    public async Task Send_WhenTwoCallsExpireTogether_RefreshesOnlyOnce()
    {
        using var test = await TestSession.RegisteredAsync();
        var refreshes = 0;
        var arrived = new TaskCompletionSource();
        var waiting = 0;
        var inner = new DelegateHttpMessageHandler(async request =>
        {
            if (request.RequestUri!.AbsolutePath.EndsWith("auth/refresh", StringComparison.Ordinal))
            {
                Interlocked.Increment(ref refreshes);
                await Task.Delay(50);
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("""{"accessToken":"new-access","refreshToken":"new-refresh"}""", Encoding.UTF8, "application/json")
                };
            }

            if (request.Headers.Authorization!.ToString() != "Bearer access")
            {
                return new HttpResponseMessage(HttpStatusCode.OK);
            }

            // Both first attempts are on their way before either answer comes back, so both are rejected.
            if (Interlocked.Increment(ref waiting) == 2)
            {
                arrived.SetResult();
            }

            await arrived.Task;
            return new HttpResponseMessage(HttpStatusCode.Unauthorized) { Content = new StringContent("Expired JWT") };
        });
        var client = new HttpClient(new AuthenticationDelegatingHandler(test.Credentials, test.Options) { InnerHandler = inner }) { BaseAddress = test.Options.ApiBaseAddress };

        var responses = await Task.WhenAll(client.GetAsync("api/v1/one"), client.GetAsync("api/v1/two"));

        Assert.That(responses.Select(r => r.StatusCode), Is.All.EqualTo(HttpStatusCode.OK));
        Assert.That(refreshes, Is.EqualTo(1));
    }

    [Test]
    public async Task Send_OnOtherUnauthorized_ReturnsTheResponseWithoutRefreshing()
    {
        using var test = await TestSession.RegisteredAsync();
        var inner = new FakeHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.Unauthorized) { Content = new StringContent("Nope") });

        var response = await CreateClient(test, inner).GetAsync("api/v1/ping");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That(inner.Requests, Has.Count.EqualTo(1));
    }
}
