using System;
using System.Collections.Generic;
using LogHub.Domain;
using LogHub.Formatting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public class FormatterTests
{
    private static readonly LogRecord Sample =
        new(new DateTime(2026, 1, 15, 10, 0, 2), "Error", "Не удалось \"открыть\" файл");

    [TestMethod]
    public void PlainFormatter_Формат_ДатаУровеньСообщение()
    {
        Assert.AreEqual(
            "2026-01-15 10:00:02 [Error] Не удалось \"открыть\" файл",
            new PlainFormatter().Format(Sample));
    }

    [TestMethod]
    public void JsonFormatter_ЭкранируетДвойныеКавычкиИПонижаетУровень()
    {
        Assert.AreEqual(
            "{\"date\":\"2026-01-15T10:00:02.0000000\",\"level\":\"error\",\"message\":\"Не удалось \\\"открыть\\\" файл\"}",
            new JsonFormatter().Format(Sample));
    }

    [TestMethod]
    public void CsvFormatter_РазделительТочкаСЗапятой()
    {
        Assert.AreEqual(
            "2026-01-15T10:00:02.0000000;Error;Не удалось \"открыть\" файл",
            new CsvFormatter().Format(Sample));
    }

    [TestMethod]
    public void RawMessageFormatter_ВозвращаетТолькоСообщение()
    {
        Assert.AreEqual("Не удалось \"открыть\" файл", new RawMessageFormatter().Format(Sample));
    }

    [TestMethod]
    public void Registry_ИзвестноеИмя_ВозвращаетСоответствующийФорматтер()
    {
        var registry = new FormatterRegistry(
            new List<ILogFormatter> { new PlainFormatter(), new CsvFormatter() },
            new RawMessageFormatter());

        Assert.AreEqual("csv", registry.Get("csv").Name);
    }

    [TestMethod]
    public void Registry_НеизвестноеИмя_ВозвращаетЗапаснойФорматтерТолькоСообщение()
    {
        var registry = new FormatterRegistry(
            new List<ILogFormatter> { new PlainFormatter() },
            new RawMessageFormatter());

        Assert.AreEqual("Не удалось \"открыть\" файл", registry.Get("xml").Format(Sample));
    }

    [TestMethod]
    public void Registry_Discover_НаходитВсеЧетыреФорматтераИзСборки()
    {
        var registry = FormatterRegistry.Discover(typeof(PlainFormatter).Assembly);

        Assert.AreEqual("plain", registry.Get("plain").Name);
        Assert.AreEqual("json", registry.Get("json").Name);
        Assert.AreEqual("csv", registry.Get("csv").Name);
        Assert.AreEqual("raw", registry.Get("raw").Name);
    }
}
