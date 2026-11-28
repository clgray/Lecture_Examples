using System.Collections.Generic;

namespace LogHub.Configuration;

/// <summary>
/// Разбирает строки конфигурации формата «ключ = значение».
/// Чистая функция: ничего не читает с диска, поэтому проверяется тестом без файла.
/// Причина изменения — формат конфигурационного файла.
/// </summary>
public static class ConfigParser
{
    public static Dictionary<string, string> Parse(IEnumerable<string> lines)
    {
        var values = new Dictionary<string, string>();

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#'))
            {
                continue;
            }

            var parts = line.Split('=', 2);
            if (parts.Length == 2)
            {
                values[parts[0].Trim()] = parts[1].Trim();
            }
        }

        return values;
    }
}
