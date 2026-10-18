using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace Core.Common.Telemetry;

public static class OpenTelemetryConfiguration
{
    public static IServiceCollection AddOpenTelemetryServices(this IServiceCollection services, string serviceName)
    {
        services.AddOpenTelemetry()
            .ConfigureResource(b =>
            {
                b.AddService(serviceName);
            })
            .WithTracing(b => b
                .AddAspNetCoreInstrumentation(o =>
                {
                    o.Filter = ctx => ctx.Request.Path != "/metrics";
                })
                .AddHttpClientInstrumentation()
                .AddOtlpExporter(c =>
                {
                    c.Endpoint = new Uri("http://oltp:4317");
                    c.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;
                })
                .AddJaegerExporter(options =>
                {
                    options.AgentHost = "localhost";
                    options.AgentPort = 6831;
                })
                .AddConsoleExporter())
            .WithMetrics(b => b
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddMeter("Microsoft.AspNetCore.Hosting")
                .AddMeter("Microsoft.AspNetCore.Server.Kestrel")
                .AddMeter("System.Net.Http")
                .AddMeter("System.Net.NameResolution")
                .AddPrometheusExporter());

        return services;
    }

    public static ILoggingBuilder AddOpenTelemetryLogging(this ILoggingBuilder logging, string serviceName)
    {
        logging.AddOpenTelemetry(logOtp =>
        {
            logOtp.IncludeFormattedMessage = true;
            logOtp.IncludeScopes = true;
            var resBuilder = ResourceBuilder.CreateDefault();
            resBuilder.AddService(serviceName);
            logOtp.SetResourceBuilder(resBuilder);
            logOtp.AddOtlpExporter();
        });

        return logging;
    }
}