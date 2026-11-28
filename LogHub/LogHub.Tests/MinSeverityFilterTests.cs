using LogHub.Domain;
using LogHub.Filtering;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public class MinSeverityFilterTests
{
    private static LogRecord Record(string severity)
    {
        return new LogRecord(new System.DateTime(2026, 1, 15), severity, "m");
    }

    [TestMethod]
    public void Passes_УровеньНижеПорога_Отсекает()
    {
        Assert.IsFalse(new MinSeverityFilter("Warning").Passes(Record("Info")));
    }

    [TestMethod]
    public void Passes_УровеньРавенПорогу_Пропускает()
    {
        Assert.IsTrue(new MinSeverityFilter("Warning").Passes(Record("Warning")));
    }

    [TestMethod]
    public void Passes_НеизвестныйУровеньЗаписи_ВедётСебяКакInfo()
    {
        Assert.IsTrue(new MinSeverityFilter("Info").Passes(Record("Verbose")));
        Assert.IsFalse(new MinSeverityFilter("Warning").Passes(Record("Verbose")));
    }
}
