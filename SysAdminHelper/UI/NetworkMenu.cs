using Spectre.Console;
using SysAdminHelper.Services;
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
                    DrawAllNetworkInterfaces();
                    break;

                case "Доступность узла в сети (ping)":
                    DrawPingMenu();
                    break;

                case "Трассировка маршрута":
                    break;

                case "Выход":
                    return;
            }
        }

        public static void DrawPingMenu()
        {
            Console.Clear();

            AnsiConsole.MarkupLine("[green]Доступность узла в сети (ping)[/]");

            string address = AnsiConsole.Ask<string>("Введите IP или доменное имя:");

            int timeout = AnsiConsole.Ask<int>("Тайм-аут в мс:");

            int buffer = AnsiConsole.Ask<int>("Размер пакета данных в байтах:");

            int count = AnsiConsole.Ask<int>("Количество запросов:");

            int successCount = Ping.PingHost(address, count, timeout, buffer);

            Console.WriteLine("\n");

            AnsiConsole.MarkupLine($"[green]Статистика Ping для {address}[/]");
            AnsiConsole.MarkupLine($"\tПакетов: отправлено = {count}, получено = {successCount}, потеряно = {count - successCount} \n");

            AnsiConsole.MarkupLine("\n[grey italic]Нажмите любую клавишу для продолжения...[/]");
            Console.ReadKey();

            DrawNetworkMenu();
        }

        public static void DrawAllNetworkInterfaces()
        {
            Console.Clear();

            AnsiConsole.MarkupLine("[green] Информация о сетевых адаптерах[/]");

            NetworkService.GetNetworkAdapters();

            UIHelper.WaitForExit();

            DrawNetworkMenu();
        }
    }
}