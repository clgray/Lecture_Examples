using System.IO;

namespace LogHub.Configuration;

/// <summary>
/// Загружает настройки из файла. Единственный класс конфигурации, который знает про диск.
/// Причина изменения — откуда берутся настройки (файл, переменные окружения и т.д.).
/// Интерфейса нет намеренно: подменять его в тестах не нужно, разбор проверяется через ConfigParser.
/// </summary>
public sealed class SettingsLoader
{
    private readonly string _path;

    public SettingsLoader(string path)
    {
        _path = path;
    }

    public LogHubSettings Load()
    {
        if (!File.Exists(_path))
        {
            return LogHubSettings.Defaults();
        }

        return new LogHubSettings(ConfigParser.Parse(File.ReadAllLines(_path)));
    }
}
