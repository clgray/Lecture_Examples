using System;
using System.Collections.Generic;
using Xunit;
using LogHub;
using LogHub.Pipeline.Chain;
using LogHub.Pipeline.Visitors;
using LogHub.Pipeline.Observers;
using LogHub.Pipeline.Mediator;

namespace LogHub.Tests
{
    public class PipelineTests
    {
        private static IDictionary<string, Func<ILogFilterHandler>> CreateRegistry(DateTime fixedNow)
        {
            return new Dictionary<string, Func<ILogFilterHandler>>
            {
                ["severity"] = () => new SeverityFilterHandler(LogSeverity.Warning),
                ["age"] = () => new AgeFilterHandler(TimeSpan.FromMinutes(10), () => fixedNow),
                ["duplicate"] = () => new DuplicateFilterHandler()
            };
        }

        [Fact]
        public void Chain_SeverityFilter_BlocksLowSeverity()
        {
            var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
            var chain = new FilterChain(new[] { "severity" }, CreateRegistry(now));

            Assert.False(chain.Process(new SimpleLogEntry { Severity = LogSeverity.Info, Message = "info", Timestamp = now }));
            Assert.True(chain.Process(new SimpleLogEntry { Severity = LogSeverity.Error, Message = "err", Timestamp = now }));
        }

        [Fact]
        public void Chain_AgeFilter_BlocksOldEntries()
        {
            var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
            var chain = new FilterChain(new[] { "age" }, CreateRegistry(now));

            Assert.False(chain.Process(new SimpleLogEntry { Severity = LogSeverity.Error, Message = "old", Timestamp = now.AddMinutes(-15) }));
            Assert.True(chain.Process(new SimpleLogEntry { Severity = LogSeverity.Error, Message = "fresh", Timestamp = now.AddMinutes(-5) }));
        }

        [Fact]
        public void Chain_DuplicateFilter_BlocksRepeatedMessages()
        {
            var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
            var chain = new FilterChain(new[] { "duplicate" }, CreateRegistry(now));

            Assert.True(chain.Process(new SimpleLogEntry { Severity = LogSeverity.Error, Message = "same", Timestamp = now }));
            Assert.False(chain.Process(new SimpleLogEntry { Severity = LogSeverity.Error, Message = "same", Timestamp = now }));
        }

        [Fact]
        public void Chain_EmptyConfiguration_PassesAllEntries()
        {
            var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
            var chain = new FilterChain(Array.Empty<string>(), CreateRegistry(now));

            Assert.True(chain.Process(new SimpleLogEntry { Severity = LogSeverity.Info, Message = "any", Timestamp = now.AddYears(-5) }));
        }

        [Fact]
        public void Chain_OrderFromConfiguration_AffectsResult()
        {
            var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
            var lowEntry = new SimpleLogEntry { Severity = LogSeverity.Info, Message = "Timeout", Timestamp = now };
            var highEntry = new SimpleLogEntry { Severity = LogSeverity.Error, Message = "Timeout", Timestamp = now };

            var duplicateFirst = new FilterChain(new[] { "duplicate", "severity" }, CreateRegistry(now));
            Assert.False(duplicateFirst.Process(lowEntry));
            Assert.False(duplicateFirst.Process(highEntry));

            var severityFirst = new FilterChain(new[] { "severity", "duplicate" }, CreateRegistry(now));
            Assert.False(severityFirst.Process(lowEntry));
            Assert.True(severityFirst.Process(highEntry));
        }

        [Fact]
        public void Visitor_DispatchesToCorrectOverloads_ForAllEntryTypes()
        {
            var formatter = new TextFormattingVisitor();
            var stats = new StatisticsVisitor();

            LogEntry[] entries =
            {
                new SimpleLogEntry { Severity = LogSeverity.Info, Message = "Started" },
                new ExceptionLogEntry { Severity = LogSeverity.Error, Message = "Crash", StackTrace = "at Program.Main" },
                new MetricLogEntry { Severity = LogSeverity.Info, Message = "CPU", MetricName = "cpu_usage", Value = 78.5 }
            };

            var formatted = new List<string>();
            foreach (var entry in entries)
            {
                entry.Accept(formatter);
                formatted.Add(formatter.FormattedResult);
                entry.Accept(stats);
            }

            Assert.Equal("[Info] Started", formatted[0]);
            Assert.Contains("StackTrace: at Program.Main", formatted[1]);
            Assert.Contains("cpu_usage=78.5", formatted[2]);
            Assert.Equal(1, stats.SimpleCount);
            Assert.Equal(1, stats.ExceptionCount);
            Assert.Equal(1, stats.MetricCount);
        }

        private class JsonTagVisitor : ILogVisitor
        {
            public List<string> Tags { get; } = new List<string>();
            public void Visit(SimpleLogEntry entry) => Tags.Add("simple");
            public void Visit(ExceptionLogEntry entry) => Tags.Add("exception");
            public void Visit(MetricLogEntry entry) => Tags.Add("metric");
        }

        [Fact]
        public void Visitor_NewVisitorAdded_WithoutModifyingEntryClasses()
        {
            var customVisitor = new JsonTagVisitor();
            LogEntry entry = new MetricLogEntry { MetricName = "ram", Value = 512 };

            entry.Accept(customVisitor);

            Assert.Single(customVisitor.Tags);
            Assert.Equal("metric", customVisitor.Tags[0]);
        }

        [Fact]
        public void Observer_UnsubscribedObserver_DoesNotReceiveNotifications()
        {
            var subject = new PushLogSubject();
            var counter = new CountObserver();
            var entry = new SimpleLogEntry { Severity = LogSeverity.Info, Message = "ping" };

            subject.Subscribe(counter);
            subject.Notify(entry);
            subject.Unsubscribe(counter);
            subject.Notify(entry);

            Assert.Equal(1, counter.Count);
        }

        private class FaultyObserver : IPushLogObserver
        {
            public void OnLogProcessed(LogEntry entry) => throw new InvalidOperationException("Observer failed");
        }

        [Fact]
        public void Observer_ExceptionInOneObserver_DoesNotBreakOthers()
        {
            var subject = new PushLogSubject();
            var faulty = new FaultyObserver();
            var counter = new CountObserver();
            var alerts = new CriticalAlertObserver();

            subject.Subscribe(faulty);
            subject.Subscribe(counter);
            subject.Subscribe(alerts);

            subject.Notify(new SimpleLogEntry { Severity = LogSeverity.Critical, Message = "Disk failure" });

            Assert.Single(subject.Errors);
            Assert.Equal(1, counter.Count);
            Assert.Single(alerts.Alerts);
        }

        [Fact]
        public void Observer_ConsoleObserver_WritesFormattedOutput()
        {
            var lines = new List<string>();
            var consoleObserver = new ConsoleLogObserver(line => lines.Add(line));
            var subject = new PushLogSubject();
            subject.Subscribe(consoleObserver);

            subject.Notify(new SimpleLogEntry { Severity = LogSeverity.Warning, Message = "Low memory" });

            Assert.Single(lines);
            Assert.Equal("[Warning] Low memory", lines[0]);
        }

        [Fact]
        public void Observer_PushAndPullModels_ProduceIdenticalResults()
        {
            var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
            var chain = new FilterChain(Array.Empty<string>(), CreateRegistry(now));
            var pipeline = new LogPipeline(chain);

            var pushCounter = new CountObserver();
            var pullCounter = new CountObserver();
            var pushAlerts = new CriticalAlertObserver();
            var pullAlerts = new CriticalAlertObserver();

            pipeline.PushSubject.Subscribe(pushCounter);
            pipeline.PushSubject.Subscribe(pushAlerts);
            pipeline.PullSubject.Subscribe(pullCounter);
            pipeline.PullSubject.Subscribe(pullAlerts);

            pipeline.Process(new SimpleLogEntry { Severity = LogSeverity.Info, Message = "ok" });
            pipeline.Process(new ExceptionLogEntry { Severity = LogSeverity.Critical, Message = "panic", StackTrace = "at App" });

            Assert.Equal(pushCounter.Count, pullCounter.Count);
            Assert.Equal(2, pushCounter.Count);
            Assert.Equal(pushAlerts.Alerts, pullAlerts.Alerts);
            Assert.Single(pushAlerts.Alerts);
        }

        [Fact]
        public void Mediator_PausesImporter_WhenPipelineOverloads()
        {
            var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
            var chain = new FilterChain(Array.Empty<string>(), CreateRegistry(now));
            var pipeline = new LogPipeline(chain, overloadThreshold: 2);
            var importer = new PausableLogImporter();
            var mediator = new PipelineMediator(importer, pipeline);

            Assert.True(importer.TryImport(new SimpleLogEntry { Message = "1" }, pipeline));
            Assert.False(importer.IsPaused);

            Assert.True(importer.TryImport(new SimpleLogEntry { Message = "2" }, pipeline));
            Assert.True(importer.IsPaused);

            Assert.False(importer.TryImport(new SimpleLogEntry { Message = "3" }, pipeline));
            Assert.Equal(2, pipeline.ProcessedCount);
        }

        [Fact]
        public void Pipeline_AllPatternsWorkTogether_EndToEnd()
        {
            var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
            var chain = new FilterChain(new[] { "severity", "duplicate" }, CreateRegistry(now));
            var stats = new StatisticsVisitor();
            var pipeline = new LogPipeline(chain, new ILogVisitor[] { stats });
            var alerts = new CriticalAlertObserver();
            pipeline.PushSubject.Subscribe(alerts);

            pipeline.Process(new SimpleLogEntry { Severity = LogSeverity.Info, Message = "ignored", Timestamp = now });
            pipeline.Process(new ExceptionLogEntry { Severity = LogSeverity.Critical, Message = "db down", StackTrace = "at Db", Timestamp = now });
            pipeline.Process(new ExceptionLogEntry { Severity = LogSeverity.Critical, Message = "db down", StackTrace = "at Db", Timestamp = now });

            Assert.Equal(1, stats.ExceptionCount);
            Assert.Equal(0, stats.SimpleCount);
            Assert.Single(alerts.Alerts);
        }
    }
}