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
}
