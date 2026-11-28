using System;
using System.Globalization;
using LogHub.Domain;

namespace LogHub.Parsing;

/// <summary>
/// Формат «дата|уровень|сообщение». Причина изменения — формат входных логов
/// (для варианта 11 в ЛР 6 появится второй разборщик — для метрик Prometheus).
/// </summary>
public sealed class PipeDelimitedLogParser : ILogParser
{
    public bool TryParse(string line, out LogRecord record)
    {
        record = null;

        var parts = line.Split('|', 3);
        if (parts.Length != 3)
        {
            return false;
        }

        if (!DateTime.TryParse(parts[0], CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return false;
        }

        record = new LogRecord(date, parts[1].Trim(), parts[2].Trim());
        return true;
    }
}
