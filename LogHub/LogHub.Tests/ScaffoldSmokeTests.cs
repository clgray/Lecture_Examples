using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

/// <summary>Единственный тест каркаса: проверяет, что тестовый проект подключён и запускается.</summary>
[TestClass]
public class ScaffoldSmokeTests
{
    [TestMethod]
    public void Каркас_ТестовыйПроектПодключёнИЗапускается()
    {
        Assert.AreEqual(4, 2 + 2);
    }
}
