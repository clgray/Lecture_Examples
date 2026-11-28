#!/usr/bin/env bash
# Сравнивает вывод исходного god-класса (LogProcessingModule) и рефакторинга LogHub
# на одном входном файле в нескольких конфигурациях.
#
# Запуск из корня репозитория:   bash LogHub/tools/compare-with-original.sh
#
# Исходный класс НЕ копируется в репозиторий: он копируется во временную папку
# только для запуска и удаляется вместе с ней (код из _AntiPatterns в решение не попадает).
# Сравниваются: stdout, код выхода, первая строка исключения, содержимое файла logs-ГГГГММДД.txt.

set -u
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
GOD="$ROOT/DesignPatterns/Implementation/_AntiPatterns/GodObject/LogProcessingModule.cs"
INPUT="$ROOT/LogHub/samples/input.log"
WORK="$(mktemp -d)"
trap 'rm -rf "$WORK"' EXIT

[ -f "$GOD" ] || { echo "Не найден $GOD"; exit 2; }

# 1. Временный проект с исходным классом.
mkdir -p "$WORK/orig"
cp "$GOD" "$WORK/orig/LogProcessingModule.cs"
cat > "$WORK/orig/orig.csproj" <<'XML'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>disable</Nullable>
    <ImplicitUsings>disable</ImplicitUsings>
    <InvariantGlobalization>true</InvariantGlobalization>
  </PropertyGroup>
</Project>
XML
cat > "$WORK/orig/Main.cs" <<'CS'
namespace OrigHarness
{
    internal static class Entry
    {
        private static void Main(string[] args)
        {
            new Implementation.AntiPatterns.GodObject.LogProcessingModule().Run(args[0]);
        }
    }
}
CS
dotnet build "$WORK/orig/orig.csproj" -c Release -o "$WORK/orig/out" -v q >/dev/null || { echo "Не собрался исходный класс"; exit 2; }
dotnet build "$ROOT/LogHub/LogHub/LogHub.csproj" -c Release -o "$WORK/new/out" -v q >/dev/null || { echo "Не собрался LogHub"; exit 2; }

# 2. Сценарии: имя и содержимое loghub.config (пустое = файла конфигурации нет).
run_case () {
  local name="$1" cfg="$2" who dir
  for who in orig new; do
    dir="$WORK/cases/$name/$who"; mkdir -p "$dir"; cd "$dir" || exit 2
    [ -n "$cfg" ] && printf "%b" "$cfg" > loghub.config
    if [ "$who" = orig ]; then dll="$WORK/orig/out/orig.dll"; else dll="$WORK/new/out/LogHub.dll"; fi
    dotnet "$dll" "$INPUT" > stdout.txt 2> stderr.txt; echo $? > exit.txt
    head -1 stderr.txt | sed 's/^Unhandled exception. //' > err1.txt
  done
  local verdict=СОВПАДАЕТ
  cd "$WORK/cases/$name" || exit 2
  for f in stdout.txt exit.txt err1.txt; do diff -q "orig/$f" "new/$f" >/dev/null || verdict="РАСХОЖДЕНИЕ($f)"; done
  for f in orig/logs-*.txt; do
    [ -e "$f" ] || continue
    diff -q "$f" "new/$(basename "$f")" >/dev/null || verdict="РАСХОЖДЕНИЕ(файл)"
  done
  printf "%-34s %s\n" "$name" "$verdict"
  [ "$verdict" = СОВПАДАЕТ ]
}

fail=0
run_case "1_без_конфига"                ""                                                       || fail=1
run_case "2_database_json_Warning"      "sink=database\nconnection=db1\nformat=json\nminSeverity=Warning\n" || fail=1
run_case "3_file_csv_Debug"             "sink=file\nformat=csv\nminSeverity=Debug\n"             || fail=1
run_case "4_console_raw_Critical"       "sink=console\nformat=raw\nminSeverity=Critical\n"       || fail=1
run_case "5_неизв_формат_и_уровень"     "sink=console\nformat=weird\nminSeverity=Bogus\n"        || fail=1
run_case "6_неизвестный_приёмник"       "sink=telegram\nminSeverity=Info\nformat=plain\n"        || fail=1
run_case "7_комментарии_пробелы_равно"  "# комментарий\n\n  sink  =  database  \nformat = plain\nminSeverity=Info\nconnection = server=1;db=x\n" || fail=1
run_case "8_file_plain"                 "sink=file\nformat=plain\nminSeverity=Info\n"            || fail=1
run_case "9_нет_ключа_format"           "sink=console\nminSeverity=Info\n"                       || fail=1
run_case "10_нет_ключа_sink"            "format=plain\nminSeverity=Info\n"                       || fail=1

[ "$fail" = 0 ] && echo "ИТОГ: поведение совпадает во всех сценариях" || echo "ИТОГ: есть расхождения"
exit "$fail"
