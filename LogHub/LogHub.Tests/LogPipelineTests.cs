using System;
using LogHub.Domain;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Parsing;
using LogHub.Pipeline;
using LogHub.Sources;
using LogHub.Tests.Fakes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

/// <summary>Проверяют склейку слоёв целиком: источник в памяти, приёмник-запись, ни диска, ни консоли, ни БД.</summary>
[TestClass]
public class LogPipelineTests
{
    private static readonly string[] Lines =
    {
        "2026-01-15T10:00:00|Debug|отладка",
        "2026-01-15T10:00:01|Info|инфо",
        "строка без разделителей",
        "2026-01-15T10:00:02|Error|ошибка",
        "не-дата|Info|плохая дата",
    };

    private static readonly string[] KeyValueLines = { "Error=сбой", "мусор" };

    private static LogPipeline Build(string[] lines, ILogFilter filter, RecordingSink sink, ILogParser parser = null)
    {
        return new LogPipeline(
            new InMemoryLogSource(lines),
            parser ?? new PipeDelimitedLogParser(),
            filter,
            new RawMessageFormatter(),
            sink);
    }

    [TestMethod]
    public void Run_СмешанныйВвод_СчитаетЗаписанныеИПропущенные()
    {
        var sink = new RecordingSink();

        var stats = Build(Lines, new MinSeverityFilter("Info"), sink).Run();

        // Записаны Info и Error; пропущены Debug (ниже порога) и две неразобранные строки.
        Assert.AreEqual(2, stats.Written);
        Assert.AreEqual(3, stats.Skipped);
    }

    [TestMethod]
    public void Run_ЗаписиВПриёмникПриходятВПорядкеВводаИОтформатированными()
    {
        var sink = new RecordingSink();

        Build(Lines, new MinSeverityFilter("Info"), sink).Run();

        Assert.AreEqual("инфо|ошибка", string.Join("|", sink.Texts));
    }

    [TestMethod]
    public void Run_ПустойИсточник_НулевыеСчётчикиИПриёмникПуст()
    {
        var sink = new RecordingSink();

        var stats = Build(Array.Empty<string>(), new MinSeverityFilter("Debug"), sink).Run();

        Assert.AreEqual(0, stats.Written);
        Assert.AreEqual(0, stats.Skipped);
        Assert.AreEqual(0, sink.Texts.Count);
    }

    [TestMethod]
    public void Run_ПодменённыйФильтр_МеняетМаршрутБезПравкиКонвейера()
    {
        var sink = new RecordingSink();

        var stats = Build(Lines, new RejectAllFilter(), sink).Run();

        Assert.AreEqual(0, stats.Written);
        Assert.AreEqual(5, stats.Skipped);
    }

    [TestMethod]
    public void Run_ПодменённыйРазборщик_КонвейерНеЗнаетПроФормат()
    {
        var sink = new RecordingSink();
        var parser = new KeyValueParser();

        var stats = Build(KeyValueLines, new MinSeverityFilter("Info"), sink, parser).Run();

        Assert.AreEqual(1, stats.Written);
        Assert.AreEqual(1, stats.Skipped);
        Assert.AreEqual("сбой", sink.Texts[0]);
    }

    [TestMethod]
    public void Run_Приёмник_КонвейерНеЗакрывает()
    {
        var sink = new RecordingSink();

        Build(Lines, new MinSeverityFilter("Info"), sink).Run();

        Assert.IsFalse(sink.Disposed);
    }

    private sealed class RejectAllFilter : ILogFilter
    {
        public bool Passes(LogRecord record)
        {
            return false;
        }
    }

    // Второй формат входа «Уровень=сообщение»: показывает, что разборщик подменяем.
    private sealed class KeyValueParser : ILogParser
    {
        public bool TryParse(string line, out LogRecord record)
        {
            record = null;
            var parts = line.Split('=', 2);
            if (parts.Length != 2)
            {
                return false;
            }

            record = new LogRecord(DateTime.MinValue, parts[0], parts[1]);
            return true;
        }
    }
}
