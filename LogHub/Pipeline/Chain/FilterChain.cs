using System;
using System.Collections.Generic;

namespace LogHub.Pipeline.Chain
{
    public interface ILogFilterHandler
    {
        ILogFilterHandler SetNext(ILogFilterHandler next);
        bool Handle(LogEntry entry);
    }

    public abstract class LogFilterHandlerBase : ILogFilterHandler
    {
        private ILogFilterHandler? _next;

        public ILogFilterHandler SetNext(ILogFilterHandler next)
        {
            _next = next;
            return next;
        }

        public bool Handle(LogEntry entry)
        {
            if (!Pass(entry))
            {
                return false;
            }

            return _next == null || _next.Handle(entry);
        }

        protected abstract bool Pass(LogEntry entry);
    }

    public class SeverityFilterHandler : LogFilterHandlerBase
    {
        private readonly LogSeverity _minSeverity;

        public SeverityFilterHandler(LogSeverity minSeverity)
        {
            _minSeverity = minSeverity;
        }

        protected override bool Pass(LogEntry entry) => entry.Severity >= _minSeverity;
    }

    public class AgeFilterHandler : LogFilterHandlerBase
    {
        private readonly TimeSpan _maxAge;
        private readonly Func<DateTime> _utcNowProvider;

        public AgeFilterHandler(TimeSpan maxAge, Func<DateTime>? utcNowProvider = null)
        {
            _maxAge = maxAge;
            _utcNowProvider = utcNowProvider ?? (() => DateTime.UtcNow);
        }

        protected override bool Pass(LogEntry entry) => (_utcNowProvider() - entry.Timestamp) <= _maxAge;
    }

    public class DuplicateFilterHandler : LogFilterHandlerBase
    {
        private readonly HashSet<string> _seen = new HashSet<string>();

        protected override bool Pass(LogEntry entry)
        {
            var key = entry.Message ?? string.Empty;
            return _seen.Add(key);
        }
    }

    public class FilterChain
    {
        private readonly ILogFilterHandler? _head;

        public FilterChain(IEnumerable<string> filterOrder, IDictionary<string, Func<ILogFilterHandler>> registry)
        {
            ILogFilterHandler? current = null;

            foreach (var name in filterOrder)
            {
                if (!registry.TryGetValue(name, out var factory))
                {
                    throw new ArgumentException($"Unknown filter: {name}");
                }

                var handler = factory();
                if (_head == null)
                {
                    _head = handler;
                    current = handler;
                }
                else
                {
                    current = current!.SetNext(handler);
                }
            }
        }

        public bool Process(LogEntry entry) => _head == null || _head.Handle(entry);
    }
}