using Core.Common.Traces.TraceLogic.Interfaces;
using Serilog.Context;

namespace Core.Common.Traces.TraceIdLogic;

internal class TraceIdAccessor : ITraceReader, ITraceWriter, ITraceIdAccessor
{
    public string Name => "TraceId";

    private string value;
    
    public string GetValue()
    {
        return value;
    }

    public void WriteValue(string value)
    {
        this.value = value;
        LogContext.PushProperty("TraceId", value);
    }
}