using LogHub;

var lines = new[]
{
    "{\"timestamp\":\"2026-01-15 10:00:01\",\"level\":\"Info\",\"message\":\"Конфигурация загружена\"}",
    "{\"timestamp\":\"2026-01-15 10:00:02\",\"level\":\"Error\",\"message\":\"Не удалось открыть файл\"}",
    "не json",
    "{\"timestamp\":\"2026-01-15 10:00:03\",\"level\":\"Critical\",\"message\":\"Нет связи с базой данных\"}",
    "еще мусор"
};

var parser = new JsonLinesParser();
var fileSink = new FileSink("output.log");
var memorySink = new InMemorySink();
var telegramSink = new TelegramSink(); // <-- Добавили

var processor = new LogProcessor(parser, new ISink[] { fileSink, memorySink, telegramSink }); // <-- Добавили telegramSink
processor.Process(lines);

