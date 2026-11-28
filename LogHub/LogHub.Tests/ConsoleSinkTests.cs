using System;
using LogHub.Domain;
using LogHub.Sinks;
using LogHub.Tests.Fakes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public class ConsoleSinkTests
{
    private static LogRecord Record(string severity)
    {
        return new LogRecord(new DateTime(2026, 1, 15), severity, "m");
    }

    [TestMethod]
    public void Write_Error_ПечататьКраснымИВернутьПрежнийЦвет()
    {
        var console = new FakeConsole();
        var sink = new ConsoleSink(console);

        sink.Write(Record("Error"), "текст");

        Assert.AreEqual(
            "цвет: Red|текст: текст|цвет: DarkGreen",
            string.Join("|", console.Events));
    }

    [TestMethod]
    public void Write_Critical_ПечататьКрасным()
    {
        var console = new FakeConsole();

        new ConsoleSink(console).Write(Record("Critical"), "x");

        Assert.AreEqual("цвет: Red", console.Events[0]);
    }

    [TestMethod]
    public void Write_Info_ПечататьСерым()
    {
        var console = new FakeConsole();

        new ConsoleSink(console).Write(Record("Info"), "x");

        Assert.AreEqual("цвет: Gray", console.Events[0]);
    }
}
