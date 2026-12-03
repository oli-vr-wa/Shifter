using Serilog;

namespace Shifter.API.Extensions;

public static class LoggerExtensions
{
    public static IHostBuilder UseShifterLogging(this IHostBuilder hostBuilder)
    {
        hostBuilder.UseSerilog((context, services, configuration) => configuration
           .ReadFrom.Configuration(context.Configuration)
           .WriteTo.Console()
           .WriteTo.File(
                path: "Logs/error-log-.txt",
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30,
                restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Error
            )
        );

        return hostBuilder;
    }
}
