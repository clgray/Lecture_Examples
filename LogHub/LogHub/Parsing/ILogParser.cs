using LogHub.Domain;

namespace LogHub.Parsing;

/// <summary>
/// Превращает строку в запись. Результат «не разобралось» выражен в сигнатуре (false),
/// а не молчаливым null, о котором вызывающий должен «помнить».
/// </summary>
public interface ILogParser
{
    bool TryParse(string line, out LogRecord record);
}
