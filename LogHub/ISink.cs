namespace LogHub;

public interface ISink
{
    void Write(LogEntry entry);
}