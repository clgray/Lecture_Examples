using LogHub.Domain;

namespace LogHub.Formatting;

/// <summary>Превращает запись в текст. Имя — значение ключа «format» в конфигурации.</summary>
public interface ILogFormatter
{
    string Name { get; }

    string Format(LogRecord record);
}
