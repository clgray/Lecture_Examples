using System;
using System.IO;
using LogHub.Domain;
using LogHub.Sinks;
using LogHub.Tests.Fakes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public class FileAndDatabaseSinkTests
{
    private static readonly LogRecord Sample = new(new DateTime(2026, 1, 15, 10, 0, 2), "Error", "m");

    [TestMethod]
    public void FileSink_Write_ПишетСтрокуВTextWriter()
    {
        var writer = new StringWriter();
        var sink = new FileSink(writer);

        sink.Write(Sample, "первая");
        sink.Write(Sample, "вторая");

        Assert.AreEqual("первая" + Environment.NewLine + "вторая" + Environment.NewLine, writer.ToString());
    }

    [TestMethod]
    public void FileSink_Dispose_ЗакрываетWriter()
    {
        var writer = new ClosableWriter();

        new FileSink(writer).Dispose();

        Assert.IsTrue(writer.IsDisposed);
    }

    [TestMethod]
    public void FileSinkFactory_BuildFileName_ГодМесяцДеньБезРазделителей()
    {
        Assert.AreEqual("logs-20260115.txt", FileSinkFactory.BuildFileName(new DateTime(2026, 1, 15, 23, 59, 0)));
    }

    [TestMethod]
    public void DatabaseSink_Write_ПередаётВБДОтформатированныйТекстВместоСообщения()
    {
        var connection = new RecordingConnection();

        new DatabaseSink(connection).Write(Sample, "ОТФОРМАТИРОВАНО");

        Assert.AreEqual(
            "execute: INSERT INTO logs(date, severity, message) VALUES(@d, @s, @m) | 2026-01-15T10:00:02.0000000 | Error | ОТФОРМАТИРОВАНО",
            connection.Calls[0]);
    }

    [TestMethod]
    public void DatabaseSink_Dispose_ЗакрываетСоединение()
    {
        var connection = new RecordingConnection();

        new DatabaseSink(connection).Dispose();

        Assert.IsTrue(connection.Closed);
    }

    [TestMethod]
    public void StubDatabaseConnection_ExecuteДоOpen_БросаетInvalidOperationException()
    {
        var connection = new StubDatabaseConnection("local", new FakeConsole());

        var ex = Check.Throws<InvalidOperationException>(() => connection.Execute("sql", DateTime.MinValue, "Info", "t"));

        Assert.AreEqual("Соединение не открыто", ex.Message);
    }

    private sealed class ClosableWriter : StringWriter
    {
        public bool IsDisposed { get; private set; }

        protected override void Dispose(bool disposing)
        {
            IsDisposed = true;
            base.Dispose(disposing);
        }
    }
}
