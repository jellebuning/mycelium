using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Mycelium.Worker.Connectivity.Api;
using Mycelium.Worker.Connectivity.Configuration;

namespace Mycelium.Worker.Connectivity.Heartbeat;

/// <summary>Built-in heartbeat at a fixed interval. Not a module and not configurable.</summary>
internal sealed class HeartbeatService(
    DeviceActivityClient api,
    ConnectivityOptions options,
    TimeProvider timeProvider,
    ILogger<HeartbeatService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await api.PingAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Heartbeat failed.");
            }

            try
            {
                await Task.Delay(options.HeartbeatInterval, timeProvider, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }
}
