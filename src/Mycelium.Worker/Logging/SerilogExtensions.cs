using Serilog;
using Serilog.Events;

namespace Mycelium.Worker.Logging;

public static class SerilogExtensions
{
    /// <summary>Console in Debug and on non-Windows platforms, the Windows event log otherwise.</summary>
    public static void ConfigureLogging()
    {
        var configuration = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
            // Polly logs every attempt; the retry in the connectivity module logs one line per refused connection instead.
            .MinimumLevel.Override("Polly", LogEventLevel.Fatal)
            // The HttpClient handlers log a refused connection with its full exception, on top of that line.
            .Filter.ByExcluding(IsUnreachableApi)
            .Enrich.FromLogContext();

#if DEBUG
        configuration.WriteTo.Console();
#else
        if (OperatingSystem.IsWindows())
        {
            configuration.WriteTo.EventLog("Mycelium workerservice");
        }
        else
        {
            configuration.WriteTo.Console();
        }
#endif

        Log.Logger = configuration.CreateLogger();
    }

    private static bool IsUnreachableApi(LogEvent logEvent) =>
        logEvent.Exception is HttpRequestException { HttpRequestError: HttpRequestError.ConnectionError or HttpRequestError.NameResolutionError }
        && logEvent.Properties.TryGetValue("SourceContext", out var source)
        && source.ToString().Contains("System.Net.Http.HttpClient");
}
