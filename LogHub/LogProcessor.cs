namespace LogHub;

public class LogProcessor
{
    private readonly JsonLinesParser _parser;
    private readonly IEnumerable<ISink> _sinks;

    public LogProcessor(JsonLinesParser parser, IEnumerable<ISink> sinks)
    {
        _parser = parser;
        _sinks = sinks;
    }

    public void Process(string[] lines)
    {
        int written = 0;
        int skipped = 0;

        foreach (var line in lines)
        {
            var entry = _parser.Parse(line);
            if (entry == null)
            {
                skipped++;
                continue;
            }

            foreach (var sink in _sinks)
            {
                sink.Write(entry);
            }
            written++;
        }

        Console.WriteLine($"Записано: {written}, пропущено: {skipped}");
    }
}