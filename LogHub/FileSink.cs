namespace LogHub;

public class FileSink : ISink
{
    private readonly string _path;
    
    public FileSink(string path)
    {
        _path = path;
    }

    public void Write(LogEntry entry)
    {
        System.IO.File.AppendAllText(_path, $"{entry.Timestamp} [{entry.Level}] {entry.Message}\n");
    }
}