using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests.Fakes;

/// <summary>Небольшие помощники для проверок, чтобы не зависеть от версии API MSTest.</summary>
public static class Check
{
    /// <summary>Выполняет действие и возвращает брошенное исключение точного типа; если не брошено — тест падает.</summary>
    public static TException Throws<TException>(Action action)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException ex) when (ex.GetType() == typeof(TException))
        {
            return ex;
        }

        Assert.Fail($"Ожидалось исключение {typeof(TException).Name}, но оно не было брошено");
        return null;
    }
}
