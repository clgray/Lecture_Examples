using System;

namespace LogHub.Infrastructure;

/// <summary>
/// Консоль как зависимость: цвет текста и вывод строки. Нужен, чтобы тест проверял раскраску,
/// не печатая в настоящую консоль (принцип DIP).
/// </summary>
public interface IConsoleOutput
{
    ConsoleColor ForegroundColor { get; set; }

    void WriteLine(string text);
}
