using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Mycelium.Api.Messaging.Abstractions;
using Mycelium.Api.IntegrationTests.Common;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.Worker.Abstractions.Commands;
using Mycelium.Worker.Connectivity.Commands;
using Mycelium.Worker.Connectivity.Configuration;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.IntegrationTests.Messaging;

public class CommandChannelTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    private static CommandChannel CreateChannel(ICommandDispatcher dispatcher) =>
        new(dispatcher, session: null!, new ConnectivityOptions { ApiBaseAddress = new Uri("http://localhost/"), OrganisationHash = Guid.Empty, HubRetryDelay = TimeSpan.FromMilliseconds(50) }, NullLogger<CommandChannel>.Instance);

    private static HubConnection CreateConnection(TestScope scope)
    {
        var token = scope.Client.DefaultRequestHeaders.Authorization!.Parameter!;

        return new HubConnectionBuilder()
            .WithUrl(new Uri(scope.Client.BaseAddress!, "DeviceMessageHub"), options =>
            {
                options.Transports = HttpTransportType.LongPolling;
                options.HttpMessageHandlerFactory = _ => scope.Fixture.Server.CreateHandler();
                options.AccessTokenProvider = () => Task.FromResult<string?>(token);
            })
            .Build();
    }

    [Test]
    public async Task OnConnect_TheChannelAsksTheDispatcherForThePendingRuns()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var pending = new TaskCompletionSource();
        var dispatcher = Substitute.For<ICommandDispatcher>();
        dispatcher.RunPendingAsync(Arg.Any<CancellationToken>()).Returns(_ =>
        {
            pending.TrySetResult();
            return Task.CompletedTask;
        });
        using var stop = new CancellationTokenSource();

        var running = CreateChannel(dispatcher).RunAsync(CreateConnection(scope), stop.Token);

        await pending.Task.WaitAsync(Timeout);
        await stop.CancelAsync();
        await running;
    }

    [Test]
    public async Task ACommandFromTheApi_IsHandedToTheDispatcher()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var deviceId = scope.DbContext.Devices.Single().Id;
        var started = new TaskCompletionSource<(int RunId, string JobKey)>();
        var connected = new TaskCompletionSource();
        var dispatcher = Substitute.For<ICommandDispatcher>();
        dispatcher.RunPendingAsync(Arg.Any<CancellationToken>()).Returns(_ =>
        {
            connected.TrySetResult();
            return Task.CompletedTask;
        });
        dispatcher.RunCommandAsync(Arg.Any<int>(), Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(call =>
        {
            started.TrySetResult((call.ArgAt<int>(0), call.ArgAt<string>(1)));
            return Task.CompletedTask;
        });
        using var stop = new CancellationTokenSource();
        var running = CreateChannel(dispatcher).RunAsync(CreateConnection(scope), stop.Token);
        await connected.Task.WaitAsync(Timeout);

        using (var serviceScope = scope.Fixture.Services.CreateScope())
        {
            await serviceScope.ServiceProvider.GetRequiredService<IDeviceMessenger>()
                .SendRunJobAsync(deviceId, new RunJobMessage(5, "restart"));
        }

        Assert.That(await started.Task.WaitAsync(Timeout), Is.EqualTo((5, "restart")));
        await stop.CancelAsync();
        await running;
    }
}
