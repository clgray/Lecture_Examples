using System.Collections.Generic;

namespace LogHub.Sources;

/// <summary>
/// Источник строк из памяти. Нужен тестам (без диска) и, по варианту 11, будущему импорту метрик.
/// </summary>
public sealed class InMemoryLogSource : ILogSource
{
    private readonly IReadOnlyList<string> _lines;

    public InMemoryLogSource(IReadOnlyList<string> lines)
    {
        _lines = lines;
    }

    public IEnumerable<string> ReadLines()
    {
        return _lines;
    }
}
