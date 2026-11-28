using System;
using LogHub.Parsing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public class PipeDelimitedLogParserTests
{
    private readonly PipeDelimitedLogParser _parser = new();

    [TestMethod]
    public void TryParse_КорректнаяСтрока_ВозвращаетЗаписьСПолями()
    {
        var ok = _parser.TryParse("2026-01-15T10:00:02|Error|Не удалось открыть файл", out var record);

        Assert.IsTrue(ok);
        Assert.AreEqual(new DateTime(2026, 1, 15, 10, 0, 2), record.Date);
        Assert.AreEqual("Error", record.Severity);
        Assert.AreEqual("Не удалось открыть файл", record.Message);
    }

    [TestMethod]
    public void TryParse_СтрокаБезРазделителей_ВозвращаетFalseИNull()
    {
        var ok = _parser.TryParse("строка без разделителей", out var record);

        Assert.IsFalse(ok);
        Assert.IsNull(record);
    }

    [TestMethod]
    public void TryParse_ТолькоДвеЧасти_ВозвращаетFalse()
    {
        Assert.IsFalse(_parser.TryParse("2026-01-15T10:00:00|Info", out _));
    }

    [TestMethod]
    public void TryParse_НекорректнаяДата_ВозвращаетFalse()
    {
        Assert.IsFalse(_parser.TryParse("не-дата|Info|сообщение", out _));
    }

    [TestMethod]
    public void TryParse_ВертикальнаяЧертаВСообщении_СообщениеСохраняетсяЦеликом()
    {
        var ok = _parser.TryParse("2026-01-15T10:00:00|Warning|a|b|c", out var record);

        Assert.IsTrue(ok);
        Assert.AreEqual("a|b|c", record.Message);
    }

    [TestMethod]
    public void TryParse_ПробелыВокругПолей_УровеньИСообщениеОбрезаются()
    {
        var ok = _parser.TryParse("2026-01-15T10:00:00|  Error  |  текст  ", out var record);

        Assert.IsTrue(ok);
        Assert.AreEqual("Error", record.Severity);
        Assert.AreEqual("текст", record.Message);
    }

    [TestMethod]
    public void TryParse_ПустаяСтрока_ВозвращаетFalse()
    {
        Assert.IsFalse(_parser.TryParse(string.Empty, out _));
    }
}
