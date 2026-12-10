using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.Worker.Abstractions.Commands;
using Mycelium.Worker.Connectivity.Authentication;
using Mycelium.Worker.Connectivity.Configuration;

namespace Mycelium.Worker.Connectivity.Commands;

/// <summary>Keeps the SignalR connection to the API and hands every RunJobMessage to the runtime.</summary>
internal sealed class CommandChannel(
    ICommandDispatcher dispatcher,
    DeviceSession session,
    ConnectivityOptions options,
    ILogger<CommandChannel> logger) : BackgroundService
{
    public const string HubPath = "DeviceMessageHub";

    protected override Task ExecuteAsync(CancellationToken stoppingToken) => RunAsync(BuildConnection(), stoppingToken);

    /// <summary>Wires the connection to the dispatcher and keeps it until the worker stops. A separate method so a test can bring its own connection.</summary>
    internal async Task RunAsync(HubConnection connection, CancellationToken stoppingToken)
    {
        connection.On<RunJobMessage>(nameof(RunJobMessage), message => _ = HandleAsync(message, stoppingToken));

        // A command sent while the connection was down is lost, but its run is not: ask for the runs nobody claimed.
        connection.Reconnected += connectionId =>
        {
            _ = RunPendingAsync(stoppingToken);
            return Task.CompletedTask;
        };

        while (connection.State == HubConnectionState.Disconnected && !stoppingToken.IsCancellationRequested)
        {
            try
            {
                await connection.StartAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Could not connect to the command channel; retrying.");
                try
                {
                    await Task.Delay(options.HubRetryDelay, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        if (connection.State == HubConnectionState.Connected)
        {
            _ = RunPendingAsync(stoppingToken);
        }

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
        }

        await connection.DisposeAsync();
    }

    private HubConnection BuildConnection()
    {
        return new HubConnectionBuilder()
            .WithAutomaticReconnect()
            .WithUrl(new Uri(options.ApiBaseAddress, HubPath), opts =>
            {
                opts.AccessTokenProvider = () => Task.FromResult<string?>(session.AccessToken);

                // Known risk, ported unchanged: any server certificate is accepted. Deferred (see docs).
                opts.HttpMessageHandlerFactory = handler =>
                {
                    if (handler is HttpClientHandler clientHandler)
                    {
                        clientHandler.ServerCertificateCustomValidationCallback = (_, _, _, _) => true;
                    }

                    return handler;
                };
            })
            .Build();
    }

    private async Task RunPendingAsync(CancellationToken cancellationToken)
    {
        try
        {
            await dispatcher.RunPendingAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Could not start the pending runs.");
        }
    }

    private async Task HandleAsync(RunJobMessage message, CancellationToken cancellationToken)
    {
        try
        {
            await dispatcher.RunCommandAsync(message.RunId, message.JobKey, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Command {JobKey} (run {RunId}) failed.", message.JobKey, message.RunId);
        }
    }
}
