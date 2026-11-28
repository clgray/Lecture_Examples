using System;
using System.Collections.Generic;

namespace LogHub.Domain;

/// <summary>
/// Шкала уровней важности: название -> число для сравнения.
/// Единственное место, где перечислены уровни. Причина изменения — появление нового уровня.
/// </summary>
public static class SeverityScale
{
    // Уровень, который получает любое неизвестное название.
    private const int UnknownLevel = 1;

    private static readonly Dictionary<string, int> Levels = new(StringComparer.Ordinal)
    {
        ["Debug"] = 0,
        ["Info"] = 1,
        ["Warning"] = 2,
        ["Error"] = 3,
        ["Critical"] = 4,
    };

    public static int ToLevel(string severity)
    {
        return Levels.TryGetValue(severity, out var level) ? level : UnknownLevel;
    }
}
