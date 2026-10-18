namespace Core.Common.Traces.TraceLogic.Interfaces;

public interface ITraceWriter
{
    string Name { get; }
    
    string GetValue();
}