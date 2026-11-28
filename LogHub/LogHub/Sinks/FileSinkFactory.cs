using System;
using System.Globalization;
using System.IO;
using LogHub.Configuration;

namespace LogHub.Sinks;

/// <summary>Открывает файл «logs-ГГГГММДД.txt» в режиме дописывания. Причина изменения — правило выбора имени файла.</summary>
public sealed class FileSinkFactory : ILogSinkFactory
{
    public string Name => "file";

    public static string BuildFileName(DateTime now)
    {
        return $"logs-{now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.txt";
    }

    public ILogSink Create(LogHubSettings settings)
    {
        return new FileSink(new StreamWriter(BuildFileName(DateTime.Now), append: true));
    }
}
