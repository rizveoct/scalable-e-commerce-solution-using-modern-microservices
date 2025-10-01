using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace BuildingBlocks.Observability;

public static class SerilogExtensions
{
    public static void ConfigureSerilog(this IHostBuilder hostBuilder, string applicationName)
    {
        hostBuilder.UseSerilog((context, loggerConfiguration) =>
        {
            loggerConfiguration
                .ReadFrom.Configuration(context.Configuration)
                .Enrich.WithProperty("Application", applicationName)
                .Enrich.FromLogContext()
                .WriteTo.Console();
        });
    }
}
