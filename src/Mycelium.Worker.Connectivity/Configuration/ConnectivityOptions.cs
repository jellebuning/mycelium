namespace Mycelium.Worker.Connectivity.Configuration;

public sealed class ConnectivityOptions
{
    public static string DefaultCredentialsPath => Path.Combine(AppContext.BaseDirectory, "credentials.json");

    public required Uri ApiBaseAddress { get; init; }

    public required Guid OrganisationHash { get; init; }

    public string DeviceName { get; init; } = Environment.MachineName;

    /// <summary>Where the device credentials are stored. Plaintext for now (deferred, see docs).</summary>
    public required string CredentialsPath { get; init; }

    public TimeSpan HeartbeatInterval { get; init; } = TimeSpan.FromMinutes(1);

    /// <summary>The first wait after a failed call to the API (registration and connection retries). It doubles on every failure up to <see cref="MaxRetryDelay"/>.</summary>
    public TimeSpan RetryDelay { get; init; } = TimeSpan.FromSeconds(1);

    public TimeSpan MaxRetryDelay { get; init; } = TimeSpan.FromSeconds(30);

    public TimeSpan HubRetryDelay { get; init; } = TimeSpan.FromSeconds(10);
}
