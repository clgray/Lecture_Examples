using System;

namespace LogHub.Domain;

/// <summary>
/// Разобранная запись лога. Неизменяемая: после разбора никто не должен её править.
/// Причина изменения — только состав полей записи.
/// </summary>
public sealed class LogRecord
{
    public LogRecord(DateTime date, string severity, string message)
    {
        Date = date;
        Severity = severity;
        Message = message;
    }

    public DateTime Date { get; }

    public string Severity { get; }

    public string Message { get; }
}
