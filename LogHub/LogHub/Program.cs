using System;
using LogHub.Configuration;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Parsing;
using LogHub.Pipeline;
using LogHub.Sinks;
using LogHub.Sources;

namespace LogHub;

/// <summary>
/// Точка входа и единственное место, где собирается объектный граф (ручной композиционный корень).
/// Запуск: dotnet run --project LogHub -- путь_к_файлу_логов
/// </summary>
internal static class Program
{
    private const string ConfigPath = "loghub.config";

    private static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Использование: LogHub <путь к файлу логов>");
            return 1;
        }

        var assembly = typeof(Program).Assembly;
        var settings = new SettingsLoader(ConfigPath).Load();
        var sinks = SinkRegistry.Discover(assembly);
        var formatters = FormatterRegistry.Discover(assembly);

        PipelineStats stats;

        // Приёмник закрывается (файл, соединение) до печати итога, как в исходном модуле.
        using (var sink = sinks.Create(settings))
        {
            var pipeline = new LogPipeline(
                new FileLogSource(args[0]),
                new PipeDelimitedLogParser(),
                new MinSeverityFilter(settings.MinSeverity),
                formatters.Get(settings.Format),
                sink);

            stats = pipeline.Run();
        }

        Console.WriteLine($"Записано: {stats.Written}, пропущено: {stats.Skipped}");
        return 0;
    }
}
