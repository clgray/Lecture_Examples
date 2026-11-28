using System.Globalization;
using LogHub.Domain;

namespace LogHub.Formatting;

/// <summary>
/// Формат JSON в одну строку. Экранируется только двойная кавычка — как в исходном модуле;
/// обратная косая черта и переводы строк не экранируются, поэтому для таких сообщений результат
/// не будет корректным JSON. Сохранено намеренно: рефакторинг не меняет поведение.
/// </summary>
public sealed class JsonFormatter : ILogFormatter
{
    public string Name => "json";

    public string Format(LogRecord record)
    {
        var date = record.Date.ToString("O", CultureInfo.InvariantCulture);
        var level = record.Severity.ToLowerInvariant();
        var message = record.Message.Replace("\"", "\\\"");

        return "{\"date\":\"" + date + "\"," +
               "\"level\":\"" + level + "\"," +
               "\"message\":\"" + message + "\"}";
    }
}
