namespace LogHub;

public class InMemorySink : ISink
{
    public List<LogEntry> Entries { get; } = new();

    public void Write(LogEntry entry)
    {
        Entries.Add(entry);
    }
}