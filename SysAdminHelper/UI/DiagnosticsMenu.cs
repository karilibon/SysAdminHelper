using Spectre.Console;
using SysAdminHelper.Services;

namespace SysAdminHelper.UI
{
    public static class DiagnosticsMenu
    {
        public static void DrawDiagnosticsMenu()
        {
            Console.Clear();

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]Диагностика и журнал[/]")
                    .AddChoices("Быстрая диагностика системы", "Журнал событий Windows", "Выход"));

            switch (choice)
            {
                case "Быстрая диагностика системы":
                    DrawQuickDiagnostics();
                    break;

                case "Журнал событий Windows":
                    DrawEventLog();
                    break;

                case "Выход":
                    Console.Clear();
                    return;
            }
        }

        private static void DrawQuickDiagnostics()
        {
            Console.Clear();

            AnsiConsole.MarkupLine("[green]Быстрая диагностика системы[/]");

            List<string> lines = DiagnosticsService.GetQuickDiagnostics();

            foreach (string line in lines)
            {
                AnsiConsole.MarkupLine(Markup.Escape(line));
            }

            SaveAndShowReport("quick_diagnostics", lines);

            UIHelper.WaitForExit();

            DrawDiagnosticsMenu();
        }

        private static void DrawEventLog()
        {
            Console.Clear();

            AnsiConsole.MarkupLine("[green]Журнал событий Windows[/]");

            string logName = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Выберите журнал:")
                    .AddChoices("System", "Application"));

            string level = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Выберите уровень:")
                    .AddChoices("Все", "Error", "Warning"));

            string source = AnsiConsole.Ask<string>("Источник (пусто = все):", "").Trim();

            int count = AnsiConsole.Ask<int>("Сколько последних записей вывести:", 10);

            if (count <= 0)
            {
                count = 10;
            }

            List<string> lines = new List<string>();

            try
            {
                List<EventLogEntryInfo> entries = EventLogService.GetEntries(
                    logName,
                    level == "Все" ? null : level,
                    source,
                    count);

                lines.Add($"Журнал: {logName}");
                lines.Add($"Уровень: {level}");
                lines.Add($"Источник: {(source == "" ? "все" : source)}");
                lines.Add($"Записей: {entries.Count}");
                lines.Add("");

                if (entries.Count == 0)
                {
                    AnsiConsole.MarkupLine("[yellow]Записи не найдены.[/]");
                    lines.Add("Записи не найдены.");
                }
                else
                {
                    var table = new Table();
                    table.Border(TableBorder.Rounded);
                    table.AddColumn("Время");
                    table.AddColumn("Уровень");
                    table.AddColumn("Источник");
                    table.AddColumn("Сообщение");

                    foreach (EventLogEntryInfo entry in entries)
                    {
                        table.AddRow(
                            Markup.Escape(entry.Time),
                            Markup.Escape(entry.Level),
                            Markup.Escape(entry.Source),
                            Markup.Escape(entry.Message));

                        lines.Add($"{entry.Time} | {entry.Level} | {entry.Source} | {entry.Message}");
                    }

                    AnsiConsole.Write(table);
                }
            }
            catch (Exception ex)
            {
                string error = $"Не удалось прочитать журнал: {ex.Message}";
                AnsiConsole.MarkupLine($"[red]{Markup.Escape(error)}[/]");
                lines.Add(error);
            }

            SaveAndShowReport($"event_log_{logName.ToLower()}", lines);

            UIHelper.WaitForExit();

            DrawDiagnosticsMenu();
        }

        private static void SaveAndShowReport(string operationName, List<string> lines)
        {
            string? path = ReportService.SaveReport(operationName, string.Join(Environment.NewLine, lines));

            if (path != null)
            {
                AnsiConsole.MarkupLine($"\n[grey]Отчёт сохранён: {Markup.Escape(path)}[/]");
            }
            else
            {
                AnsiConsole.MarkupLine("\n[red]Не удалось сохранить отчёт.[/]");
            }
        }
    }
}
