namespace LogHub;

public class TelegramSink : ISink
{
    public void Write(LogEntry entry)
    {
        // Заглушка: в реальности здесь был бы вызов API Telegram
        Console.WriteLine($"[Telegram] {entry.Timestamp} [{entry.Level}] {entry.Message}");
    }
}