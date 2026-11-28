using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Parsing;
using LogHub.Sinks;
using LogHub.Sources;

namespace LogHub.Pipeline;

/// <summary>
/// Склеивает слои: чтение -> разбор -> фильтрация -> форматирование -> запись.
/// Сам ничего не разбирает, не форматирует и никуда не пишет. Причина изменения — порядок и
/// правила учёта шагов (что считать пропущенным).
/// Владение приёмником: закрывает его тот, кто его создал (см. Program).
/// </summary>
public sealed class LogPipeline
{
    private readonly ILogSource _source;
    private readonly ILogParser _parser;
    private readonly ILogFilter _filter;
    private readonly ILogFormatter _formatter;
    private readonly ILogSink _sink;

    public LogPipeline(
        ILogSource source,
        ILogParser parser,
        ILogFilter filter,
        ILogFormatter formatter,
        ILogSink sink)
    {
        _source = source;
        _parser = parser;
        _filter = filter;
        _formatter = formatter;
        _sink = sink;
    }

    public PipelineStats Run()
    {
        var written = 0;
        var skipped = 0;

        foreach (var line in _source.ReadLines())
        {
            if (!_parser.TryParse(line, out var record))
            {
                skipped++;
                continue;
            }

            if (!_filter.Passes(record))
            {
                skipped++;
                continue;
            }

            _sink.Write(record, _formatter.Format(record));
            written++;
        }

        return new PipelineStats(written, skipped);
    }
}
