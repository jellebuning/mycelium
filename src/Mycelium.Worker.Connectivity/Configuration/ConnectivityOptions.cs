namespace Mycelium.Worker.Connectivity.Configuration;

public sealed class ConnectivityOptions
{
    public required Uri ApiBaseAddress { get; init; }

    public required Guid OrganisationHash { get; init; }

    public string DeviceName { get; init; } = Environment.MachineName;

    /// <summary>Where the device credentials are stored. Plaintext for now (deferred, see docs).</summary>
    public string CredentialsPath { get; init; } = Path.Combine(AppContext.BaseDirectory, "credentials.json");

    public TimeSpan HeartbeatInterval { get; init; } = TimeSpan.FromMinutes(1);

    public TimeSpan RegistrationRetryDelay { get; init; } = TimeSpan.FromSeconds(30);

    public TimeSpan HubRetryDelay { get; init; } = TimeSpan.FromSeconds(10);
}
