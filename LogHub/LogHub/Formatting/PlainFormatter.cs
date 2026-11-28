using System.Globalization;
using LogHub.Domain;

namespace LogHub.Formatting;

/// <summary>Формат «2026-01-15 10:00:00 [Info] сообщение».</summary>
public sealed class PlainFormatter : ILogFormatter
{
    public string Name => "plain";

    public string Format(LogRecord record)
    {
        var date = record.Date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        return $"{date} [{record.Severity}] {record.Message}";
    }
}
