using LogHub.Domain;

namespace LogHub.Filtering;

/// <summary>Отсекает записи ниже заданного уровня. Причина изменения — правило фильтрации по уровню.</summary>
public sealed class MinSeverityFilter : ILogFilter
{
    private readonly int _minLevel;

    public MinSeverityFilter(string minSeverity)
    {
        _minLevel = SeverityScale.ToLevel(minSeverity);
    }

    public bool Passes(LogRecord record)
    {
        return SeverityScale.ToLevel(record.Severity) >= _minLevel;
    }
}
