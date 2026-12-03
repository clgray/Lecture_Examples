using System.Collections.Generic;

namespace LogHub.Pipeline.Visitors
{
    public interface ILogVisitor
    {
        void Visit(SimpleLogEntry entry);
        void Visit(ExceptionLogEntry entry);
        void Visit(MetricLogEntry entry);
    }

    public class TextFormattingVisitor : ILogVisitor
    {
        public string FormattedResult { get; private set; } = string.Empty;

        public void Visit(SimpleLogEntry entry)
        {
            FormattedResult = $"[{entry.Severity}] {entry.Message}";
        }

        public void Visit(ExceptionLogEntry entry)
        {
            FormattedResult = $"[{entry.Severity}] {entry.Message} | StackTrace: {entry.StackTrace}";
        }

        public void Visit(MetricLogEntry entry)
        {
            FormattedResult = $"[METRIC] {entry.MetricName}={entry.Value} ({entry.Message})";
        }
    }

    public class StatisticsVisitor : ILogVisitor
    {
        public int SimpleCount { get; private set; }
        public int ExceptionCount { get; private set; }
        public int MetricCount { get; private set; }

        public Dictionary<string, int> GetSummary() => new Dictionary<string, int>
        {
            ["Simple"] = SimpleCount,
            ["Exception"] = ExceptionCount,
            ["Metric"] = MetricCount
        };

        public void Visit(SimpleLogEntry entry) => SimpleCount++;
        public void Visit(ExceptionLogEntry entry) => ExceptionCount++;
        public void Visit(MetricLogEntry entry) => MetricCount++;
    }
}