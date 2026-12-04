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

    if (args.Length == 0 || !Guid.TryParse(args[0], out var organisationHash))
    {
        throw new ArgumentException("The first argument must be the organisation hash (a GUID).");
    }

    var builder = Host.CreateApplicationBuilder(args);
    builder.Services.AddSerilog();
    builder.Services.AddWindowsService();
    builder.Services.AddSystemd();

    var apiAddress = builder.Configuration.GetConnectionString("Api") ?? throw new InvalidOperationException("Api configuration not found.");

    // Connectivity first: its registration service must start before the runtime asks for definitions.
    builder.Services.AddWorkerConnectivity(new ConnectivityOptions
    {
        ApiBaseAddress = new Uri(apiAddress),
        OrganisationHash = organisationHash
    });
    builder.Services.AddWorkerRuntime();
    builder.Services.AddWorkerModules();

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
