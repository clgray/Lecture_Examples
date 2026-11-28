using System;
using System.Collections.Generic;
using LogHub.Infrastructure;

namespace LogHub.Tests.Fakes;

/// <summary>
/// Консоль-запись: вместо печати хранит события в порядке их возникновения
/// («цвет: Red», «текст: ...»). Настоящую консоль тесты не трогают.
/// </summary>
public sealed class FakeConsole : IConsoleOutput
{
    private ConsoleColor _color = ConsoleColor.DarkGreen;

    public List<string> Events { get; } = new();

    public ConsoleColor ForegroundColor
    {
        get => _color;
        set
        {
            _color = value;
            Events.Add($"цвет: {value}");
        }
    }

    public void WriteLine(string text)
    {
        Events.Add($"текст: {text}");
    }
}
