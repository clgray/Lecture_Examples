using System;
using LogHub.Infrastructure;

namespace LogHub.Sinks;

/// <summary>
/// Заглушка вместо клиента БД: вместо запросов печатает сообщения «[БД] ...».
/// Тексты сообщений совпадают с исходным модулем, чтобы вывод до и после рефакторинга был одинаковым.
/// </summary>
public sealed class StubDatabaseConnection : IDatabaseConnection
{
    private readonly string _connectionString;
    private readonly IConsoleOutput _output;
    private bool _open;

    public StubDatabaseConnection(string connectionString, IConsoleOutput output)
    {
        _connectionString = connectionString;
        _output = output;
    }

    public void Open()
    {
        _open = true;
        _output.WriteLine($"[БД] соединение открыто: {_connectionString}");
    }

    public void Execute(string sql, DateTime timestamp, string severity, string text)
    {
        if (!_open)
        {
            throw new InvalidOperationException("Соединение не открыто");
        }

        _output.WriteLine($"[БД] {sql} -> {timestamp:O}, {severity}, {text}");
    }

    public void Close()
    {
        _open = false;
        _output.WriteLine("[БД] соединение закрыто");
    }
}
