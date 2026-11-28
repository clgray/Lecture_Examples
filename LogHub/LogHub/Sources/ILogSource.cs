using System.Collections.Generic;

namespace LogHub.Sources;

/// <summary>
/// Откуда берутся сырые строки логов. Тесты подставляют источник в памяти и не трогают диск.
/// В ЛР 6 из этого интерфейса вырастет Стратегия импорта.
/// </summary>
public interface ILogSource
{
    IEnumerable<string> ReadLines();
}
