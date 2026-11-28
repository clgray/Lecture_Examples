using LogHub.Domain;

namespace LogHub.Formatting;

/// <summary>Только текст сообщения. Используется и как формат по умолчанию для неизвестного значения «format».</summary>
public sealed class RawMessageFormatter : ILogFormatter
{
    public string Name => "raw";

    public string Format(LogRecord record)
    {
        return record.Message;
    }
}
