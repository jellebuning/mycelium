using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Connectivity.Api;
using Mycelium.Worker.Connectivity.Authentication;
using Mycelium.Worker.Connectivity.Commands;
using Mycelium.Worker.Connectivity.Configuration;
using Mycelium.Worker.Connectivity.Heartbeat;

namespace Mycelium.Worker.Connectivity;

public static class DependencyInjection
{
    public static IServiceCollection AddWorkerConnectivity(this IServiceCollection services, ConnectivityOptions options)
    {
        services.AddSingleton(options);
        services.AddSingleton<CredentialStore>();
        services.AddSingleton<DeviceSession>();
        services.AddTransient<AuthenticationDelegatingHandler>();

        services.AddSingleton<IDeviceIdentity>(provider => provider.GetRequiredService<DeviceSession>());

        // Every HttpClient from the factory talks to the device API. The handler only sends the token to that host.
        services.ConfigureHttpClientDefaults(builder => builder
            .ConfigureHttpClient(client =>
            {
                client.BaseAddress = new Uri(options.ApiBaseAddress, "api/v1/devices/");
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            })
            .ConfigurePrimaryHttpMessageHandler(CreatePrimaryHandler)
            .AddHttpMessageHandler<AuthenticationDelegatingHandler>());

        services.AddHttpClient<DeviceRegistrationClient>();
        services.AddHttpClient<DeviceActivityClient>();

        // Registration must start first: everything below relies on the device credentials.
        services.AddHostedService<DeviceRegistrationService>();
        services.AddHostedService<HeartbeatService>();
        services.AddHostedService<CommandChannel>();
        return services;
    }

    // The typed clients are held by singletons for the life of the worker, so connections are recycled to pick up DNS changes.
    private static SocketsHttpHandler CreatePrimaryHandler() => new() { PooledConnectionLifetime = TimeSpan.FromMinutes(2) };
}
