# LogHub

Система сбора и обработки логов — сквозной проект практикума «Паттерны программирования» (кафедра КБ-2).
Вариант 11: метрики Prometheus; приёмники — in-memory и консоль; особое требование — агрегация по окну.

![loghub](https://github.com/andr2126-mod/patterns_var11/actions/workflows/loghub.yml/badge.svg?branch=develop)

## Запуск

```
dotnet build LogHub/LogHub.sln
dotnet test LogHub/LogHub.sln
dotnet run --project LogHub/LogHub -- LogHub/samples/input.log
```

Профиль задаётся файлом `loghub.config` в текущей папке (пример — `samples/loghub.database-json.config`);
без файла используются значения по умолчанию: приёмник `console`, уровень `Info`, формат `plain`.
