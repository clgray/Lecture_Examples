using System;
using System.Collections.Generic;
using LogHub.Sinks;

namespace LogHub.Tests.Fakes;

/// <summary>Соединение-запись: хранит вызовы Execute и факт закрытия. Базы данных нет.</summary>
public sealed class RecordingConnection : IDatabaseConnection
{
    public List<string> Calls { get; } = new();

    public bool Closed { get; private set; }

    public void Open()
    {
        Calls.Add("open");
    }

    public void Execute(string sql, DateTime timestamp, string severity, string text)
    {
        Calls.Add($"execute: {sql} | {timestamp:O} | {severity} | {text}");
    }

    public void Close()
    {
        Closed = true;
    }
}
