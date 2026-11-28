using LogHub.Domain;

namespace LogHub.Filtering;

/// <summary>Решает, пропускать ли запись дальше. В ЛР 7 из него вырастет звено Цепочки обязанностей.</summary>
public interface ILogFilter
{
    bool Passes(LogRecord record);
}
