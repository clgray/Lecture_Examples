using System;
using System.Collections.Generic;

namespace LogHub.Pipeline.Observers
{
    public interface IPushLogObserver
    {
        void OnLogProcessed(LogEntry entry);
    }

    public interface ILogStateProvider
    {
        LogEntry? LastProcessedEntry { get; }
    }

    public interface IPullLogObserver
    {
        void Update(ILogStateProvider subject);
    }

    public class PushLogSubject
    {
        private readonly List<IPushLogObserver> _observers = new List<IPushLogObserver>();
        public List<Exception> Errors { get; } = new List<Exception>();

        public void Subscribe(IPushLogObserver observer)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
            }
        }

        public void Unsubscribe(IPushLogObserver observer)
        {
            _observers.Remove(observer);
        }

        public void Notify(LogEntry entry)
        {
            foreach (var observer in _observers.ToArray())
            {
                try
                {
                    observer.OnLogProcessed(entry);
                }
                catch (Exception ex)
                {
                    Errors.Add(ex);
                }
            }
        }
    }

    public class PullLogSubject : ILogStateProvider
    {
        private readonly List<IPullLogObserver> _observers = new List<IPullLogObserver>();
        public LogEntry? LastProcessedEntry { get; private set; }
        public List<Exception> Errors { get; } = new List<Exception>();

        public void Subscribe(IPullLogObserver observer)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
            }
        }

        public void Unsubscribe(IPullLogObserver observer)
        {
            _observers.Remove(observer);
        }

        public void Notify(LogEntry entry)
        {
            LastProcessedEntry = entry;
            foreach (var observer in _observers.ToArray())
            {
                try
                {
                    observer.Update(this);
                }
                catch (Exception ex)
                {
                    Errors.Add(ex);
                }
            }
        }
    }

    public class CountObserver : IPushLogObserver, IPullLogObserver
    {
        public int Count { get; private set; }

        public void OnLogProcessed(LogEntry entry) => Count++;

        public void Update(ILogStateProvider subject)
        {
            if (subject.LastProcessedEntry != null)
            {
                Count++;
            }
        }
    }

    public class CriticalAlertObserver : IPushLogObserver, IPullLogObserver
    {
        public List<string> Alerts { get; } = new List<string>();

        public void OnLogProcessed(LogEntry entry)
        {
            if (entry.Severity == LogSeverity.Critical)
            {
                Alerts.Add($"ALERT: {entry.Message}");
            }
        }

        public void Update(ILogStateProvider subject)
        {
            var entry = subject.LastProcessedEntry;
            if (entry != null && entry.Severity == LogSeverity.Critical)
            {
                Alerts.Add($"ALERT: {entry.Message}");
            }
        }
    }

    public class ConsoleLogObserver : IPushLogObserver, IPullLogObserver
    {
        private readonly Action<string> _writer;

        public ConsoleLogObserver(Action<string>? writer = null)
        {
            _writer = writer ?? Console.WriteLine;
        }

        public void OnLogProcessed(LogEntry entry)
        {
            _writer($"[{entry.Severity}] {entry.Message}");
        }

        public void Update(ILogStateProvider subject)
        {
            var entry = subject.LastProcessedEntry;
            if (entry != null)
            {
                _writer($"[{entry.Severity}] {entry.Message}");
            }
        }
    }
}