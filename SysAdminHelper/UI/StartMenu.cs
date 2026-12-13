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
                    .AddChoices("Информация о системе", "Сеть", "Пользователи", "Диски", "Управление процессами и службами", "Выход"));

                switch (choice)
                {
                    case "Информация о системе":
                        SystemInfoMenu.SystemInfoMenuDraw();
                        break;

                    case "Сеть":
                        NetworkMenu.DrawNetworkMenu();
                        break;

                    case "Управление процессами и службами":
                        AnsiConsole.Prompt(
                            new SelectionPrompt<string>()
                                .Title("[green]Управление процессами и службами[/]")
                                .AddChoices("Список процессов", "Список запущенных служб"));

                        break;

                    case "Выход":   
                        return;
                }
            }
        }
    }
}
