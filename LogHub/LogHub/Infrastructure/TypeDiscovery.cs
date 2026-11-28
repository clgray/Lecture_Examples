using System;
using System.Collections.Generic;
using System.Reflection;

namespace LogHub.Infrastructure;

/// <summary>
/// Находит в сборке все неабстрактные реализации интерфейса с публичным конструктором без параметров
/// и создаёт по экземпляру каждой. Благодаря этому новый приёмник или формат добавляется
/// новым файлом, без правки списка где-либо ещё (принцип OCP).
/// Цена: связь «реализация -> реестр» не видна в коде, а требование к конструктору проверяется только в рантайме.
/// В ЛР 2 регистрация переедет в DI-контейнер.
/// </summary>
public static class TypeDiscovery
{
    public static List<T> CreateAll<T>(Assembly assembly)
        where T : class
    {
        var result = new List<T>();

        foreach (var type in assembly.GetTypes())
        {
            if (type.IsAbstract || type.IsInterface || !typeof(T).IsAssignableFrom(type))
            {
                continue;
            }

            if (type.GetConstructor(Type.EmptyTypes) == null)
            {
                continue;
            }

            result.Add((T)Activator.CreateInstance(type));
        }

        return result;
    }
}
