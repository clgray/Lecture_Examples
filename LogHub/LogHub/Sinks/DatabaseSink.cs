using LogHub.Domain;

namespace LogHub.Sinks;

/// <summary>
/// Пишет запись в БД через IDatabaseConnection. Третьим параметром передаётся отформатированный текст,
/// а не сообщение — так делал исходный модуль; сохранено намеренно.
/// </summary>
public sealed class DatabaseSink : ILogSink
{
    private const string InsertSql = "INSERT INTO logs(date, severity, message) VALUES(@d, @s, @m)";

    private readonly IDatabaseConnection _connection;

    public DatabaseSink(IDatabaseConnection connection)
    {
        _connection = connection;
    }

    public void Write(LogRecord record, string text)
    {
        _connection.Execute(InsertSql, record.Date, record.Severity, text);
    }

    public void Dispose()
    {
        _connection.Close();
    }
}
