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

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var connection = new HubConnectionBuilder()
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

        connection.On<RunJobMessage>(nameof(RunJobMessage), message => _ = HandleAsync(message, stoppingToken));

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

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
        }

        await connection.DisposeAsync();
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
