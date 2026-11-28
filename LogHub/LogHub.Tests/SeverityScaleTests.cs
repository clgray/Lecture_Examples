using LogHub.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public class SeverityScaleTests
{
    [TestMethod]
    public void ToLevel_ИзвестныеУровни_ВозрастаютОтDebugКCritical()
    {
        Assert.AreEqual(0, SeverityScale.ToLevel("Debug"));
        Assert.AreEqual(1, SeverityScale.ToLevel("Info"));
        Assert.AreEqual(2, SeverityScale.ToLevel("Warning"));
        Assert.AreEqual(3, SeverityScale.ToLevel("Error"));
        Assert.AreEqual(4, SeverityScale.ToLevel("Critical"));
    }

    [TestMethod]
    public void ToLevel_НеизвестныйУровень_РавенInfo()
    {
        Assert.AreEqual(SeverityScale.ToLevel("Info"), SeverityScale.ToLevel("Verbose"));
    }

    [TestMethod]
    public void ToLevel_РегистрВажен_НижнийРегистрСчитаетсяНеизвестным()
    {
        Assert.AreEqual(1, SeverityScale.ToLevel("error"));
    }
}
