using Core.Common;
using Core.Common.Telemetry;
using Core.Common.Traces.Middleware;
using MoodleRedesigned.Api.Extensions;
using MoodleRedesigned.Infrastructure;
using MoodleRedesigned.Application;

namespace MoodleRedesigned.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();


        builder.Services
            .AddCore(builder.Host)
            .AddApplicationServices()
            .AddIdentityServices(builder.Configuration)
            .AddInfrastructureServices(builder.Configuration)
            .AddOpenApi()
            .AddOpenTelemetryServices(builder.Configuration["ServiceName"]!);
        
        builder.Logging
            .AddOpenTelemetryLogging(builder.Configuration["ServiceName"]!);
        
        builder.Services.AddProblemDetails(); 
        
        var app = builder.Build();
        
        if (app.Environment.IsDevelopment())
        {
            app.UseOpenApi();
        }
        
        app.UseTraceReaderMiddleware();
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseTraceReaderMiddleware();
        
        app.MapControllers();
        app.MapPrometheusScrapingEndpoint();
        
        await app.RunAsync();
        
        
    }
}



