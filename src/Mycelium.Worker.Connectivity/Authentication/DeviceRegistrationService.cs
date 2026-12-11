using Microsoft.Extensions.Hosting;

namespace Mycelium.Worker.Connectivity.Authentication;

/// <summary>
/// Registers the device before any other hosted service starts, so the API client, the auth handler and the
/// command channel can rely on the credentials being present. Must be the first hosted service registered.
/// </summary>
internal sealed class DeviceRegistrationService(DeviceSession session) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken) => session.RegisterAsync(cancellationToken);

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
