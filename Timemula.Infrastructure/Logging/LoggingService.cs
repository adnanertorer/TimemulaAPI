using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Events;
using Serilog.Extensions.Hosting;

namespace Timemula.Infrastructure.Logging;

public static class LoggingService
{
    public static IServiceCollection AddLoggingAndMonitoring(this IServiceCollection services, WebApplicationBuilder builder)
    {
        Log.Logger = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .WriteTo.Console(restrictedToMinimumLevel: LogEventLevel.Information)
            .WriteTo.File(path: "Logs/log-.txt", rollingInterval: RollingInterval.Day, restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Verbose,
            outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();

        services.AddLogging(loggingBuilder => {
            loggingBuilder.AddSerilog();
        });

        builder.Host.UseSerilog(Log.Logger);

        services.AddSingleton<DiagnosticContext>();

        return services;
    }
}
