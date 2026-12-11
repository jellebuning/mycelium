using Mycelium.Worker.Testing;
using System.Net;
using System.Text;
using System.Text.Json;
using Mycelium.Worker.Abstractions.Retry;
using Mycelium.Worker.Connectivity.Authentication;
using Mycelium.Worker.Connectivity.UnitTests.TestSupport;

namespace Mycelium.Worker.Connectivity.UnitTests.Authentication;

public class DeviceSessionTests
{
    [Test]
    public void ExponentialBackoff_DoublesUntilTheMaximum()
    {
        var max = TimeSpan.FromSeconds(30);
        var delay = TimeSpan.FromSeconds(1);
        var seen = new List<double>();

        for (var i = 0; i < 7; i++)
        {
            seen.Add(delay.TotalSeconds);
            delay = ExponentialBackoff.Next(delay, max);
        }

        Assert.That(seen, Is.EqualTo(new[] { 1d, 2d, 4d, 8d, 16d, 30d, 30d }));
    }

    [Test]
    public async Task RegisterAsync_WithStoredCredentials_DoesNotRegisterAgain()
    {
        using var test = new TestSession(stored: TestSession.Device(9));

        await test.Session.RegisterAsync(CancellationToken.None);

        Assert.That(test.Session.DeviceId, Is.EqualTo(9));
        Assert.That(test.Session.AccessToken, Is.EqualTo("access"));
    }

    [Test]
    public async Task RegisterAsync_WithoutCredentials_RegistersAndStoresThem()
    {
        var handler = new FakeHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(JsonSerializer.Serialize(TestSession.Device(12)), Encoding.UTF8, "application/json")
        });
        using var test = new TestSession(registration: handler);

        await test.Session.RegisterAsync(CancellationToken.None);

        Assert.That(test.Session.DeviceId, Is.EqualTo(12));
        var request = handler.Requests.Single();
        Assert.That(request.Path, Is.EqualTo("/api/v1/devices/register"));
        Assert.That(request.Body, Does.Contain("test-device").And.Contain("11111111-1111-1111-1111-111111111111"));
        Assert.That(File.Exists(test.Options.CredentialsPath), Is.True);
    }

    [Test]
    public async Task RegisterAsync_RetriesUntilTheApiAcceptsTheDevice()
    {
        var attempts = 0;
        var handler = new FakeHttpMessageHandler(_ => ++attempts < 3
            ? new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
            : new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(TestSession.Device(5)), Encoding.UTF8, "application/json")
            });
        using var test = new TestSession(registration: handler);

        await test.Session.RegisterAsync(CancellationToken.None);

        Assert.That(attempts, Is.EqualTo(3));
        Assert.That(test.Session.DeviceId, Is.EqualTo(5));
    }

    [Test]
    public async Task RegisterAsync_CanBeCancelledWhileRetrying()
    {
        var handler = new FakeHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        using var test = new TestSession(registration: handler);
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));

        await Assert.CatchAsync<OperationCanceledException>(() => test.Session.RegisterAsync(cts.Token));
    }

    [Test]
    public void DeviceId_BeforeRegistration_Throws()
    {
        using var test = new TestSession();

        Assert.That(() => test.Session.DeviceId, Throws.InvalidOperationException);
    }
}
