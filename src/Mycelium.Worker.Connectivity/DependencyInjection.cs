using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Logging;
using Polly;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Connectivity.Api;
using Mycelium.Worker.Connectivity.Authentication;
using Mycelium.Worker.Connectivity.Commands;
using Mycelium.Worker.Connectivity.Configuration;
using Mycelium.Worker.Connectivity.Heartbeat;

namespace Mycelium.Worker.Connectivity;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddWorkerConnectivity(ConnectivityOptions options)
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
                .AddHttpMessageHandler<AuthenticationDelegatingHandler>()
                .AddResilienceHandler("connection-retry", (pipeline, context) => pipeline.AddRetry(new HttpRetryStrategyOptions
                {
                    // Only calls that never reached the API (refused, no DNS), e.g. while the API is still starting: nothing was sent, so repeating is safe.
                    ShouldHandle = args => ValueTask.FromResult(args.Outcome.Exception is HttpRequestException
                    {
                        HttpRequestError: HttpRequestError.ConnectionError or HttpRequestError.NameResolutionError
                    }),
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = false,
                    MaxRetryAttempts = 5,
                    Delay = options.RetryDelay,
                    MaxDelay = options.MaxRetryDelay,
                    OnRetry = args =>
                    {
                        // One line per retry; the exception trace adds nothing for a refused connection.
                        context.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Mycelium.Worker.Connectivity.ApiRetry")
                            .LogWarning("The API is not reachable: {Reason}. Retry {Attempt} in {Delay}.", args.Outcome.Exception?.Message, args.AttemptNumber + 1, args.RetryDelay);
                        return default;
                    }
                })));

            services.AddHttpClient<DeviceRegistrationClient>();
            services.AddHttpClient<DeviceActivityClient>();

            // Registration must start first: everything below relies on the device credentials.
            services.AddHostedService<DeviceRegistrationService>();
            services.AddHostedService<HeartbeatService>();
            services.AddHostedService<CommandChannel>();
            return services;
        }
    }

    // The typed clients are held by singletons for the life of the worker, so connections are recycled to pick up DNS changes.
    private static SocketsHttpHandler CreatePrimaryHandler() => new() { PooledConnectionLifetime = TimeSpan.FromMinutes(2) };
}
