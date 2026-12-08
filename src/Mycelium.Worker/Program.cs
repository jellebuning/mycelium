using Mycelium.Worker.Connectivity;
using Mycelium.Worker.Connectivity.Configuration;
using Mycelium.Worker.Hosting;
using Mycelium.Worker.Logging;
using Mycelium.Worker.Runtime;
using Serilog;

try
{
    SerilogExtensions.ConfigureLogging();
    Log.Warning("Starting service");

    var builder = Host.CreateApplicationBuilder(args);

    // The first argument, or the OrganisationHash setting where arguments cannot be passed (a debugger-launched container).
    if (!Guid.TryParse(args.FirstOrDefault() ?? builder.Configuration["OrganisationHash"], out var organisationHash))
    {
        throw new ArgumentException("The first argument or the OrganisationHash setting must be the organisation hash (a GUID).");
    }

    builder.Services.AddSingleton(TimeProvider.System);
    builder.Services.AddSerilog();
    builder.Services.AddWindowsService();
    builder.Services.AddSystemd();

    var apiAddress = builder.Configuration.GetConnectionString("Api") ?? throw new InvalidOperationException("Api configuration not found.");

    // Connectivity first: its registration service must start before the runtime asks for definitions.
    builder.Services.AddWorkerConnectivity(new ConnectivityOptions
    {
        ApiBaseAddress = new Uri(apiAddress),
        OrganisationHash = organisationHash,
        CredentialsPath = builder.Configuration["Worker:CredentialsPath"] ?? ConnectivityOptions.DefaultCredentialsPath
    });
    builder.Services.AddWorkerModules();
    builder.Services.AddWorkerRuntime();

    await builder.Build().RunAsync();
    return 0;
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
    return 1;
}
finally
{
    await Log.CloseAndFlushAsync();
}
