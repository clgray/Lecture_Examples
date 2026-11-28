using LogHub.Configuration;
using LogHub.Sinks;

namespace LogHub.Tests.Fakes;

/// <summary>Фабрика-подделка: возвращает заранее заданный приёмник и считает обращения.</summary>
public sealed class FakeSinkFactory : ILogSinkFactory
{
    private readonly ILogSink _sink;

    public FakeSinkFactory(string name, ILogSink sink)
    {
        Name = name;
        _sink = sink;
    }

    public string Name { get; }

    public int CreateCalls { get; private set; }

    public ILogSink Create(LogHubSettings settings)
    {
        CreateCalls++;
        return _sink;
    }
}
