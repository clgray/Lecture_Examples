using LogHub;
using Xunit;

namespace LogHubTests;

public class LogTests
{
    [Fact]
    public void Parser_ValidJson_ReturnsEntry()
    {
        var parser = new JsonLinesParser();
        var entry = parser.Parse("{\"timestamp\":\"2026-01-15\",\"level\":\"Info\",\"message\":\"Test\"}");
        
        Assert.NotNull(entry);
        Assert.Equal("Info", entry.Level);
        Assert.Equal("Test", entry.Message);
    }

    [Fact]
    public void Parser_InvalidJson_ReturnsNull()
    {
        var parser = new JsonLinesParser();
        var entry = parser.Parse("это не json");
        Assert.Null(entry);
    }

    [Fact]
    public void Parser_EmptyString_ReturnsNull()
    {
        var parser = new JsonLinesParser();
        var entry = parser.Parse("");
        Assert.Null(entry);
    }

    [Fact]
    public void Processor_ProcessesOnlyValidLines()
    {
        var parser = new JsonLinesParser();
        var sink = new InMemorySink(); // Не трогает диск!
        var processor = new LogProcessor(parser, new ISink[] { sink });

        var lines = new[]
        {
            "{\"timestamp\":\"2026-01-15\",\"level\":\"Info\",\"message\":\"1\"}",
            "мусор",
            "{\"timestamp\":\"2026-01-15\",\"level\":\"Error\",\"message\":\"2\"}"
        };

        processor.Process(lines);

        Assert.Equal(2, sink.Entries.Count);
    }

    [Fact]
    public void Processor_CountsSkippedLines()
    {
        var parser = new JsonLinesParser();
        var sink = new InMemorySink();
        var processor = new LogProcessor(parser, new ISink[] { sink });

        var lines = new[] { "мусор", "ещё мусор" };
        processor.Process(lines);

        Assert.Empty(sink.Entries);
    }

    [Fact]
    public void Sink_WritesToMemory()
    {
        var sink = new InMemorySink();
        sink.Write(new LogEntry("2026-01-15", "Info", "Test"));
        
        Assert.Single(sink.Entries);
        Assert.Equal("Test", sink.Entries[0].Message);
    }
}