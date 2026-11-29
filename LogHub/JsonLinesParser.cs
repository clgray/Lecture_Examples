namespace LogHub;

public class JsonLinesParser
{
    public LogEntry? Parse(string line)
    {
        if (string.IsNullOrWhiteSpace(line)) return null;
        
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(line);
            var root = doc.RootElement;
            
            var timestamp = root.GetProperty("timestamp").GetString() ?? "";
            var level = root.GetProperty("level").GetString() ?? "";
            var message = root.GetProperty("message").GetString() ?? "";
            
            return new LogEntry(timestamp, level, message);
        }
        catch
        {
            return null; // «плохая» строка
        }
    }
}