using System;

namespace LogHub.Infrastructure;

/// <summary>Настоящая консоль процесса.</summary>
public sealed class SystemConsole : IConsoleOutput
{
    public ConsoleColor ForegroundColor
    {
        get => Console.ForegroundColor;
        set => Console.ForegroundColor = value;
    }

    public void WriteLine(string text)
    {
        Console.WriteLine(text);
    }
}
