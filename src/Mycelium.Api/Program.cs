using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.Json;
using Mycelium.Api;
using Mycelium.Api.Authentication;
using Mycelium.Api.Endpoints;
using Mycelium.Api.Features.Jobs;
using Mycelium.Api.Messaging.SignalR;
using Mycelium.Api.Messaging.SignalR.Hubs;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.EfCore;
using Serilog;
using Serilog.Events;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddSingleton(TimeProvider.System);
    builder.Services.AddMediatorHandlers();
    builder.Services.AddJobsFeature();
    builder.Services.AddBackgroundServices();

    builder.Services.Configure<JsonOptions>(options =>
    {
        options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

    builder.Services
        .AddEndpoints()
        .AddEfCorePersistence(builder.Configuration)
        .AddJwtAuthentication(builder.Configuration)
        .AddSignalRMessaging()
        .AddHttpContextAccessor()
        .AddProblemDetails();

    builder.Services.AddCors();

    Log.Information("Starting host");
    var app = builder.Build();

    app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

    app.UseExceptionHandler();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapEndpoints();
    app.MapDeviceMessageHub();

    using (var scope = app.Services.CreateScope())
    {
        var migrator = scope.ServiceProvider.GetRequiredService<IDatabaseMigrator>();
        await migrator.MigrateAsync();
    }

    await app.RunAsync();
    return 0;
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
    return 1;
}
finally
{
    Log.CloseAndFlush();
}

namespace Mycelium.Api
{
    public abstract class Program;
}
