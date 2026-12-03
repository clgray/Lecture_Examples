using System;
using LogHub.Pipeline.Visitors;

namespace LogHub
{
    public enum LogSeverity
    {
        Info,
        Warning,
        Error,
        Critical,
        Fatal
    }

    public class LogEntry
    {
        public LogSeverity Severity { get; set; }
        public string? Message { get; set; }
        public string? Source { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public virtual void Accept(ILogVisitor visitor)
        {
            throw new NotSupportedException("Use a concrete log entry type.");
        }
    }

    public class SimpleLogEntry : LogEntry
    {
        public override void Accept(ILogVisitor visitor) => visitor.Visit(this);
    }

    public class ExceptionLogEntry : LogEntry
    {
        public string StackTrace { get; set; } = string.Empty;

        public override void Accept(ILogVisitor visitor) => visitor.Visit(this);
    }

    public class MetricLogEntry : LogEntry
    {
        public string MetricName { get; set; } = string.Empty;
        public double Value { get; set; }

        public override void Accept(ILogVisitor visitor) => visitor.Visit(this);
    }
}