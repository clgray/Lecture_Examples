using System;
using LogHub.Domain;
using LogHub.Infrastructure;

namespace LogHub.Sinks;

/// <summary>Печатает текст в консоль; Error и Critical — красным, остальное — серым. Причина изменения — правила раскраски.</summary>
public sealed class ConsoleSink : ILogSink
{
    private readonly IConsoleOutput _console;

    public ConsoleSink(IConsoleOutput console)
    {
        _console = console;
    }

    public void Write(LogRecord record, string text)
    {
        var previous = _console.ForegroundColor;
        _console.ForegroundColor = IsError(record.Severity) ? ConsoleColor.Red : ConsoleColor.Gray;

        try
        {
            _console.WriteLine(text);
        }
        finally
        {
            _console.ForegroundColor = previous;
        }
    }

    public void Dispose()
    {
        // Консоль закрывать не нужно.
    }

    private static bool IsError(string severity)
    {
        return severity == "Error" || severity == "Critical";
    }
}
