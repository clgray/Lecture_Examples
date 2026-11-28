using System.Collections.Generic;
using LogHub.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public class ConfigParserTests
{
    // Строки конфигурации задаются одним текстом: так тест читается как сам файл.
    private static Dictionary<string, string> Parse(string text)
    {
        return ConfigParser.Parse(text.Split('\n'));
    }

    [TestMethod]
    public void Parse_КлючИЗначение_ОбрезаетПробелы()
    {
        var values = Parse("  sink  =  file  ");

        Assert.AreEqual("file", values["sink"]);
    }

    [TestMethod]
    public void Parse_КомментарииИПустыеСтроки_Игнорируются()
    {
        var values = Parse("# комментарий\n\n   \nformat=json");

        Assert.AreEqual(1, values.Count);
        Assert.AreEqual("json", values["format"]);
    }

    [TestMethod]
    public void Parse_ЗначениеСоСимволомРавно_ДелитсяТолькоПоПервомуРавно()
    {
        var values = Parse("connection=server=1;db=x");

        Assert.AreEqual("server=1;db=x", values["connection"]);
    }

    [TestMethod]
    public void Parse_СтрокаБезРавно_Игнорируется()
    {
        Assert.AreEqual(0, Parse("просто текст").Count);
    }

    [TestMethod]
    public void Parse_ПовторныйКлюч_ПобеждаетПоследний()
    {
        var values = Parse("sink=file\nsink=console");

        Assert.AreEqual("console", values["sink"]);
    }

    [TestMethod]
    public void Settings_БезКлючаConnection_ВозвращаетLocal()
    {
        var settings = new LogHubSettings(Parse("sink=database"));

        Assert.AreEqual("local", settings.Connection);
    }

    [TestMethod]
    public void Defaults_СодержатКонсольInfoИPlain()
    {
        var settings = LogHubSettings.Defaults();

        Assert.AreEqual("console", settings.Sink);
        Assert.AreEqual("Info", settings.MinSeverity);
        Assert.AreEqual("plain", settings.Format);
    }
}
