using Spectre.Console;
using SysAdminHelper.Services;
using SysAdminHelper.UI;


namespace SysAdminHelper.UI
{
    public static class StartMenu
    {
        public static void DrawStartMenu()
        {
            Console.Clear();

            bool isRunning = true;

            AnsiConsole.MarkupLine("[bold green]SysAdminHelper[/]");

            while (isRunning)
            {
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[green]Выберите действие:[/]")
                        .AddChoices("Информация о системе", "Сеть", "Пользователи", "Диски", "Управление процессами и службами", "Диагностика и журнал", "Выход"));

                switch (choice)
                {
                    case "Информация о системе":
                        SystemInfoMenu.SystemInfoMenuDraw();
                        break;

                    case "Сеть":
                        NetworkMenu.DrawNetworkMenu();
                        break;

                    case "Пользователи":
                        UsersMenu.DrawDisksMenu();
                        break;

                    case "Диски":
                        DisksMenu.DrawDisksMenu();
                        break;

                    case "Управление процессами и службами":
                        ProcessesMenu.DrawProcessesMenu();
                        break;

                    case "Диагностика и журнал":
                        DiagnosticsMenu.DrawDiagnosticsMenu();
                        break;

                    case "Выход":
                        Console.Clear();
                        AnsiConsole.MarkupLine($"[green]Создано отчётов за сессию: {ReportService.ReportsCreated}[/]");
                        return;
                }
            }
        }
    }
}
