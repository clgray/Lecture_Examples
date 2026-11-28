namespace LogHub.Pipeline;

/// <summary>Итог прогона: сколько записей записано и сколько пропущено.</summary>
public sealed record PipelineStats(int Written, int Skipped);
