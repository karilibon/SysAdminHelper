using Spectre.Console;
using SysAdminHelper.Services;
using SysAdminHelper.UI;


namespace SysAdminHelper.UI
{
    public static class StartMenu
    {
        public static async Task DrawStartMenu()
        {
            Console.Clear();

            bool isRunning = true;

            AnsiConsole.MarkupLine("[bold green]SysAdminHelper[/]");

            while (isRunning)
            {
                var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]Выберите действие:[/]")
                    .AddChoices("Информация о системе", "Сеть", "Пользователи", "Управление процессами и службами", "Выход"));

                switch (choice)
                {
                    case "Информация о системе":
                        SystemInfoMenu.SystemInfoMenuDraw();
                        break;

                    case "Сеть":
                        AnsiConsole.Prompt(
                            new SelectionPrompt<string>()
                                .Title("[green]Работа с сетью[/]")
                                .AddChoices("Информация о сетевых интерфейсах", "Доступность узла в сети (ping)", "Трассировка маршрута"));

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
