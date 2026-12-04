using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Connectivity.Api;
using Mycelium.Worker.Connectivity.Authentication;
using Mycelium.Worker.Connectivity.Commands;
using Mycelium.Worker.Connectivity.Configuration;
using Mycelium.Worker.Connectivity.Heartbeat;
using Mycelium.Worker.Runtime.Api;

namespace Mycelium.Worker.Connectivity;

public static class DependencyInjection
{
    public static IServiceCollection AddWorkerConnectivity(this IServiceCollection services, ConnectivityOptions options)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton(options);
        services.AddSingleton<CredentialStore>();
        services.AddSingleton<DeviceSession>();
        services.AddTransient<AuthenticationDelegatingHandler>();

        services.AddHttpClient(DeviceSession.AnonymousClientName, client => Configure(client, options));
        services.AddHttpClient<DeviceApiClient>(client => Configure(client, options))
            .AddHttpMessageHandler<AuthenticationDelegatingHandler>();

        services.AddSingleton<IDeviceApiClient>(sp => sp.GetRequiredService<DeviceApiClient>());
        services.AddSingleton<IWorkerApi, WorkerApi>();

        // Registration must start first: everything below relies on the device credentials.
        services.AddHostedService<DeviceRegistrationService>();
        services.AddHostedService<HeartbeatService>();
        services.AddHostedService<CommandChannel>();
        return services;
    }

    private static void Configure(HttpClient client, ConnectivityOptions options)
    {
        client.BaseAddress = options.ApiBaseAddress;
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }
}
