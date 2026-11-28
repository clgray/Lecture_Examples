using System;

namespace LogHub.Sinks;

/// <summary>
/// Соединение с хранилищем. Интерфейс оправдан: настоящую БД и заглушку нужно менять местами,
/// а тест подставляет запоминающую реализацию вместо соединения.
/// </summary>
public interface IDatabaseConnection
{
    void Open();

    void Execute(string sql, DateTime timestamp, string severity, string text);

    void Close();
}
