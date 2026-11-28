using LogHub.Configuration;
using LogHub.Infrastructure;

namespace LogHub.Sinks;

public sealed class ConsoleSinkFactory : ILogSinkFactory
{
    public string Name => "console";

    public ILogSink Create(LogHubSettings settings)
    {
        return new ConsoleSink(new SystemConsole());
    }
}
