using LogHub.Configuration;

namespace LogHub.Sinks;

/// <summary>
/// Создаёт приёмник по настройкам. Name — значение ключа «sink» в конфигурации.
/// Один новый приёмник = один новый класс-фабрика, существующие файлы не правятся.
/// Реализации должны иметь публичный конструктор без параметров (их находит TypeDiscovery).
/// </summary>
public interface ILogSinkFactory
{
    string Name { get; }

    ILogSink Create(LogHubSettings settings);
}
