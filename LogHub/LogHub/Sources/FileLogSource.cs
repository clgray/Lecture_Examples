using System.Collections.Generic;
using System.IO;

namespace LogHub.Sources;

/// <summary>Читает строки из файла на диске (лениво, построчно).</summary>
public sealed class FileLogSource : ILogSource
{
    private readonly string _path;

    public FileLogSource(string path)
    {
        _path = path;
    }

    public IEnumerable<string> ReadLines()
    {
        return File.ReadLines(_path);
    }
}
