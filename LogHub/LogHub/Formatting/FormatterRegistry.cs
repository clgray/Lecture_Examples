using System;
using System.Collections.Generic;
using System.Reflection;
using LogHub.Infrastructure;

namespace LogHub.Formatting;

/// <summary>
/// Выбирает форматтер по имени вместо switch. Неизвестное имя -> запасной форматтер (только сообщение),
/// как ветка default в исходном модуле.
/// </summary>
public sealed class FormatterRegistry
{
    private readonly Dictionary<string, ILogFormatter> _formatters = new(StringComparer.Ordinal);
    private readonly ILogFormatter _fallback;

    public FormatterRegistry(IEnumerable<ILogFormatter> formatters, ILogFormatter fallback)
    {
        foreach (var formatter in formatters)
        {
            _formatters.Add(formatter.Name, formatter);
        }

        _fallback = fallback;
    }

    public static FormatterRegistry Discover(Assembly assembly)
    {
        return new FormatterRegistry(TypeDiscovery.CreateAll<ILogFormatter>(assembly), new RawMessageFormatter());
    }

    public ILogFormatter Get(string name)
    {
        return _formatters.TryGetValue(name, out var formatter) ? formatter : _fallback;
    }
}
