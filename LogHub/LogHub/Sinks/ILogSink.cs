using System;
using LogHub.Domain;

namespace LogHub.Sinks;

/// <summary>
/// Приёмник: принимает запись и уже отформатированный текст. Всего один метод записи —
/// консоли не нужны транзакции, а базе — ротация (в исходном «универсальном» интерфейсе были все восемь методов).
/// IDisposable — потому что файл и соединение нужно закрывать; у консоли Dispose пустой.
/// </summary>
public interface ILogSink : IDisposable
{
    void Write(LogRecord record, string text);
}
