using Mycelium.Worker.Testing;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Mycelium.Contracts.Dto.Device.Registration;
using Mycelium.Worker.Connectivity.Authentication;
using Mycelium.Worker.Connectivity.Configuration;

namespace Mycelium.Worker.Connectivity.UnitTests.TestSupport;

/// <summary>A device session whose credentials live in a temp file, with an optional fake registration endpoint.</summary>
internal sealed class TestSession : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "mycelium-tests-" + Guid.NewGuid());

    public TestSession(FakeHttpMessageHandler? registration = null, DeviceTokenResponse? stored = null)
    {
        Directory.CreateDirectory(_directory);
        Options = new ConnectivityOptions
        {
            ApiBaseAddress = new Uri("https://api.test/"),
            OrganisationHash = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            DeviceName = "test-device",
            CredentialsPath = Path.Combine(_directory, "credentials.json"),
            RetryDelay = TimeSpan.Zero
        };

        if (stored is not null)
        {
            File.WriteAllText(Options.CredentialsPath, JsonSerializer.Serialize(stored));
        }

        var registrationClient = new DeviceRegistrationClient(
            new HttpClient(registration ?? new FakeHttpMessageHandler(KnownDevice)) { BaseAddress = new Uri(Options.ApiBaseAddress, "api/v1/devices/") });

        Credentials = new CredentialStore(Options);
        Session = new DeviceSession(Credentials, Options, registrationClient, NullLogger<DeviceSession>.Instance);
    }

    /// <summary>The default API: it knows the stored device (answers its ping) and expects no registration.</summary>
    private static HttpResponseMessage KnownDevice(HttpRequestMessage request) =>
        request.RequestUri!.AbsolutePath.EndsWith("/ping", StringComparison.Ordinal)
            ? new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            : throw new InvalidOperationException("No registration expected.");

    public ConnectivityOptions Options { get; }

    public CredentialStore Credentials { get; }

    public DeviceSession Session { get; }

    public static DeviceTokenResponse Device(int id = 7) =>
        new() { Id = id, OrganisationId = 1, AccessToken = "access", RefreshToken = "refresh" };

    public static async Task<TestSession> RegisteredAsync(int deviceId = 7)
    {
        var session = new TestSession(stored: Device(deviceId));
        await session.Session.RegisterAsync(CancellationToken.None);
        return session;
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }
}
