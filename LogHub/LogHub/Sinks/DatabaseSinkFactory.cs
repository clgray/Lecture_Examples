using LogHub.Configuration;
using LogHub.Infrastructure;

namespace LogHub.Sinks;

/// <summary>Открывает соединение (строка берётся из ключа «connection») и отдаёт готовый приёмник.</summary>
public sealed class DatabaseSinkFactory : ILogSinkFactory
{
    public string Name => "database";

    public ILogSink Create(LogHubSettings settings)
    {
        var connection = new StubDatabaseConnection(settings.Connection, new SystemConsole());
        connection.Open();
        return new DatabaseSink(connection);
    }
}
