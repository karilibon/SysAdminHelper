using Spectre.Console;
using SysAdminHelper.Services;

namespace SysAdminHelper.UI
{
    public static class NetworkMenu
    {
        public static void DrawNetworkMenu()
        {
            Console.Clear();

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]Работа с сетью[/]")
                    .AddChoices("Информация о сетевых интерфейсах", "Доступность узла в сети (ping)", "Трассировка маршрута", "Выход"));

            switch (choice)
            {
                case "Информация о сетевых интерфейсах":
                    break;

                case "Доступность узла в сети (ping)":
                    PingMenu();
                    break;

                case "Выход":
                    return;
            }
        }

        public static void PingMenu()
        {
            Console.Clear();

            AnsiConsole.MarkupLine("[green]Доступность узла в сети (ping)[/]");

            string address = AnsiConsole.Ask<string>("Введите IP или доменное имя:");

            int timeout = AnsiConsole.Ask<int>("Тайм-аут в мс:");

            int buffer = AnsiConsole.Ask<int>("Размер пакета данных в байтах:");

            int count = AnsiConsole.Ask<int>("Количество запросов:");

            Ping.PingHost(address, count, timeout, buffer);

            AnsiConsole.MarkupLine("\n[grey italic]Нажмите любую клавишу для продолжения...[/]");
            Console.ReadKey();

            DrawNetworkMenu();
        }
    }
}