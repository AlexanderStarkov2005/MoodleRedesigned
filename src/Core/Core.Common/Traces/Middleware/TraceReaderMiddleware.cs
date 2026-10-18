using Core.Common.Traces.TraceLogic.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Core.Common.Traces.Middleware;

/// <summary>
/// Middleware для чтения троссировочных значений запроса
/// </summary>
internal class TraceReaderMiddleware
{
    private readonly RequestDelegate next;
    private readonly IEnumerable<ITraceReader> traceReaderList;

    public TraceReaderMiddleware(RequestDelegate next, IEnumerable<ITraceReader> traceReaderList)
    {
        this.next = next;
        this.traceReaderList = traceReaderList;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        foreach (var traceReader in traceReaderList)
        {
            var traceId = context.Request.Headers[traceReader.Name].FirstOrDefault() ?? $"{Guid.NewGuid()}";
            traceReader.WriteValue(traceId);
        }
        
        await next(context);
    }
}