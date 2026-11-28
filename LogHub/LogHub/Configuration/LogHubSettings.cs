using System.Collections.Generic;

namespace LogHub.Configuration;

/// <summary>
/// Настройки LogHub. Хранит значения и знает, какие из них обязательны.
/// Обязательный ключ читается лениво: если его нет, при обращении будет KeyNotFoundException.
/// </summary>
public sealed class LogHubSettings
{
    private const string DefaultConnection = "local";

    private readonly IReadOnlyDictionary<string, string> _values;

    public LogHubSettings(IReadOnlyDictionary<string, string> values)
    {
        _values = values;
    }

    /// <summary>Значения на случай, когда файла конфигурации нет.</summary>
    public static LogHubSettings Defaults()
    {
        return new LogHubSettings(new Dictionary<string, string>
        {
            ["sink"] = "console",
            ["minSeverity"] = "Info",
            ["format"] = "plain",
        });
    }

    public string Sink => _values["sink"];

    public string MinSeverity => _values["minSeverity"];

    public string Format => _values["format"];

    public string Connection => _values.TryGetValue("connection", out var value) ? value : DefaultConnection;
}
