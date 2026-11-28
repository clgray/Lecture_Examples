using System.IO;
using LogHub.Domain;

namespace LogHub.Sinks;

/// <summary>
/// Пишет строку в TextWriter и сразу сбрасывает буфер (как исходный модуль).
/// Принимает TextWriter, а не путь: тест передаёт StringWriter и не трогает диск.
/// </summary>
public sealed class FileSink : ILogSink
{
    private readonly TextWriter _writer;

    public FileSink(TextWriter writer)
    {
        _writer = writer;
    }

    public void Write(LogRecord record, string text)
    {
        _writer.WriteLine(text);
        _writer.Flush();
    }

    public void Dispose()
    {
        _writer.Dispose();
    }
}
