using System.Collections.Generic;
using LogHub.Domain;
using LogHub.Sinks;

namespace LogHub.Tests.Fakes;

/// <summary>Приёмник-запись: запоминает, что в него записали, и был ли он закрыт.</summary>
public sealed class RecordingSink : ILogSink
{
    public List<string> Texts { get; } = new();

    public List<LogRecord> Records { get; } = new();

    public bool Disposed { get; private set; }

    public void Write(LogRecord record, string text)
    {
        Records.Add(record);
        Texts.Add(text);
    }

    public void Dispose()
    {
        Disposed = true;
    }
}
