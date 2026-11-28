using System;
using System.Collections.Generic;
using System.Reflection;
using LogHub.Configuration;
using LogHub.Infrastructure;

namespace LogHub.Sinks;

/// <summary>
/// Маршрутизация: по имени приёмника из настроек находит фабрику и создаёт приёмник.
/// Заменяет два switch из исходного модуля (открытие и запись).
/// </summary>
public sealed class SinkRegistry
{
    private readonly Dictionary<string, ILogSinkFactory> _factories = new(StringComparer.Ordinal);

    public SinkRegistry(IEnumerable<ILogSinkFactory> factories)
    {
        foreach (var factory in factories)
        {
            _factories.Add(factory.Name, factory);
        }
    }

    public IReadOnlyCollection<string> Names => _factories.Keys;

    public static SinkRegistry Discover(Assembly assembly)
    {
        return new SinkRegistry(TypeDiscovery.CreateAll<ILogSinkFactory>(assembly));
    }

    public ILogSink Create(LogHubSettings settings)
    {
        var name = settings.Sink;

        if (!_factories.TryGetValue(name, out var factory))
        {
            throw new NotSupportedException($"Приёмник '{name}' не поддерживается");
        }

        return factory.Create(settings);
    }
}
