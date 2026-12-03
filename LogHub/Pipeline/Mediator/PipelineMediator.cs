using System.Collections.Generic;
using LogHub.Pipeline.Chain;
using LogHub.Pipeline.Observers;
using LogHub.Pipeline.Visitors;

namespace LogHub.Pipeline.Mediator
{
    public interface IPipelineMediator
    {
        void Notify(object sender, string eventName);
    }

    public class PausableLogImporter
    {
        private IPipelineMediator? _mediator;
        public bool IsPaused { get; private set; }

        public void SetMediator(IPipelineMediator mediator) => _mediator = mediator;

        public void Pause() => IsPaused = true;

        public void Resume() => IsPaused = false;

        public bool TryImport(LogEntry entry, LogPipeline pipeline)
        {
            if (IsPaused)
            {
                return false;
            }

            pipeline.Process(entry);
            _mediator?.Notify(this, "Imported");
            return true;
        }
    }

    public class LogPipeline
    {
        private readonly FilterChain _filterChain;
        private readonly List<ILogVisitor> _visitors;
        private readonly int _overloadThreshold;
        private IPipelineMediator? _mediator;

        public PushLogSubject PushSubject { get; } = new PushLogSubject();
        public PullLogSubject PullSubject { get; } = new PullLogSubject();
        public int ProcessedCount { get; private set; }

        public LogPipeline(
            FilterChain filterChain,
            IEnumerable<ILogVisitor>? visitors = null,
            int overloadThreshold = int.MaxValue)
        {
            _filterChain = filterChain;
            _visitors = visitors != null ? new List<ILogVisitor>(visitors) : new List<ILogVisitor>();
            _overloadThreshold = overloadThreshold;
        }

        public void SetMediator(IPipelineMediator mediator) => _mediator = mediator;

        public bool Process(LogEntry entry)
        {
            if (!_filterChain.Process(entry))
            {
                return false;
            }

            foreach (var visitor in _visitors)
            {
                entry.Accept(visitor);
            }

            PushSubject.Notify(entry);
            PullSubject.Notify(entry);

            ProcessedCount++;
            if (ProcessedCount >= _overloadThreshold)
            {
                _mediator?.Notify(this, "Overload");
            }

            return true;
        }
    }

    public class PipelineMediator : IPipelineMediator
    {
        private readonly PausableLogImporter _importer;
        private readonly LogPipeline _pipeline;

        public PipelineMediator(PausableLogImporter importer, LogPipeline pipeline)
        {
            _importer = importer;
            _pipeline = pipeline;
            _importer.SetMediator(this);
            _pipeline.SetMediator(this);
        }

        public void Notify(object sender, string eventName)
        {
            if (sender == _pipeline && eventName == "Overload")
            {
                _importer.Pause();
            }
        }
    }
}