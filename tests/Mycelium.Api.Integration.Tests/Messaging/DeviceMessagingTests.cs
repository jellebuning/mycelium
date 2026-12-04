using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using Mycelium.Api.IntegrationTests.Common;
using Mycelium.Api.Messaging.Abstractions;
using Mycelium.Contracts.DeviceMessages;
using NUnit.Framework;

namespace Mycelium.Api.IntegrationTests.Messaging;

public class DeviceMessagingTests
{
    [Test]
    public async Task ConnectedDevice_ReceivesTheMessageSentToIt()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var deviceId = scope.DbContext.Devices.Single().Id;
        var received = new TaskCompletionSource<RunJobMessage>();
        await using var connection = CreateConnection(scope);
        connection.On<RunJobMessage>(nameof(RunJobMessage), message => received.TrySetResult(message));
        await connection.StartAsync();

        var sent = await Send(scope, messenger => messenger.SendRunJobAsync(deviceId, new RunJobMessage(1, "restart")));

        Assert.That(sent, Is.True);
        Assert.That(await received.Task.WaitAsync(TimeSpan.FromSeconds(10)), Is.Not.Null);
    }

    [Test]
    public async Task MessageForAnotherDevice_IsNotDeliveredAndReportsNotConnected()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var deviceId = scope.DbContext.Devices.Single().Id;
        var received = new TaskCompletionSource<RunJobMessage>();
        await using var connection = CreateConnection(scope);
        connection.On<RunJobMessage>(nameof(RunJobMessage), message => received.TrySetResult(message));
        await connection.StartAsync();

        var sent = await Send(scope, messenger => messenger.SendRunJobAsync(deviceId + 1000, new RunJobMessage(1, "restart")));

        Assert.That(sent, Is.False);
        Assert.That(received.Task.IsCompleted, Is.False);
    }

    [Test]
    public async Task AfterTheDeviceDisconnects_SendingReportsNotConnected()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var deviceId = scope.DbContext.Devices.Single().Id;
        await using var connection = CreateConnection(scope);
        await connection.StartAsync();
        Assert.That(await Send(scope, messenger => messenger.SendRunJobAsync(deviceId, new RunJobMessage(1, "security-scan"))), Is.True);

        await connection.StopAsync();

        var disconnected = false;
        for (var attempt = 0; attempt < 50 && !disconnected; attempt++)
        {
            disconnected = !await Send(scope, messenger => messenger.SendRunJobAsync(deviceId, new RunJobMessage(1, "security-scan")));
            if (!disconnected)
            {
                await Task.Delay(100);
            }
        }

        Assert.That(disconnected, Is.True);
    }

    [Test]
    public async Task UnauthenticatedClient_CannotConnect()
    {
        await using var scope = new TestScope();
        await using var connection = new HubConnectionBuilder()
            .WithUrl(new Uri(scope.Client.BaseAddress!, "DeviceMessageHub"), options =>
            {
                options.Transports = HttpTransportType.LongPolling;
                options.HttpMessageHandlerFactory = _ => scope.Fixture.Server.CreateHandler();
            })
            .Build();

        await Assert.ThrowsAsync<HttpRequestException>(() => connection.StartAsync());
    }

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

    private static async Task<bool> Send(TestScope scope, Func<IDeviceMessenger, Task<bool>> send)
    {
        using var serviceScope = scope.Fixture.Services.CreateScope();
        return await send(serviceScope.ServiceProvider.GetRequiredService<IDeviceMessenger>());
    }
}
