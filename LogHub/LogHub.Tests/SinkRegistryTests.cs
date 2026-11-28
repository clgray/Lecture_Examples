using System;
using System.Collections.Generic;
using LogHub.Configuration;
using LogHub.Sinks;
using LogHub.Tests.Fakes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

/// <summary>Маршрутизация: имя приёмника из настроек -> фабрика -> приёмник.</summary>
[TestClass]
public class SinkRegistryTests
{
    private static LogHubSettings SettingsFor(string sink)
    {
        return new LogHubSettings(new Dictionary<string, string> { ["sink"] = sink });
    }

    [TestMethod]
    public void Create_ИмяСовпадаетСФабрикой_ВозвращаетПриёмникЭтойФабрики()
    {
        var expected = new RecordingSink();
        var registry = new SinkRegistry(new[]
        {
            new FakeSinkFactory("file", new RecordingSink()),
            new FakeSinkFactory("console", expected),
        });

        var actual = registry.Create(SettingsFor("console"));

        Assert.AreSame(expected, actual);
    }

    [TestMethod]
    public void Create_ВыбранаОднаФабрика_ДругиеНеВызываются()
    {
        var chosen = new FakeSinkFactory("a", new RecordingSink());
        var other = new FakeSinkFactory("b", new RecordingSink());
        var registry = new SinkRegistry(new[] { chosen, other });

        registry.Create(SettingsFor("a"));

        Assert.AreEqual(1, chosen.CreateCalls);
        Assert.AreEqual(0, other.CreateCalls);
    }

    [TestMethod]
    public void Create_НеизвестноеИмя_БросаетNotSupportedExceptionСИмянемВТексте()
    {
        var registry = new SinkRegistry(new[] { new FakeSinkFactory("console", new RecordingSink()) });

        var ex = Check.Throws<NotSupportedException>(() => registry.Create(SettingsFor("telegram")));

        Assert.AreEqual("Приёмник 'telegram' не поддерживается", ex.Message);
    }

    [TestMethod]
    public void Create_ИмяВДругомРегистре_СчитаетсяНеизвестным()
    {
        var registry = new SinkRegistry(new[] { new FakeSinkFactory("console", new RecordingSink()) });

        Check.Throws<NotSupportedException>(() => registry.Create(SettingsFor("Console")));
    }

    [TestMethod]
    public void Конструктор_ДваПриёмникаСОдинаковымИменем_БросаетArgumentException()
    {
        Check.Throws<ArgumentException>(() => _ = new SinkRegistry(new[]
        {
            new FakeSinkFactory("file", new RecordingSink()),
            new FakeSinkFactory("file", new RecordingSink()),
        }));
    }

    [TestMethod]
    public void Discover_НаходитВстроенныеФабрикиИзСборкиБезЯвнойРегистрации()
    {
        var registry = SinkRegistry.Discover(typeof(SinkRegistry).Assembly);
        var names = new List<string>(registry.Names);

        // Проверяем наличие, а не точный состав: иначе добавление нового приёмника ломало бы этот тест (то есть OCP).
        CollectionAssert.Contains(names, "console");
        CollectionAssert.Contains(names, "file");
        CollectionAssert.Contains(names, "database");
    }
}
