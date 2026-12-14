using System.ServiceProcess;
using SysAdminHelper.UI;
using Spectre.Console;
using System.Security.Principal;
using System.ComponentModel;

namespace SysAdminHelper.Services
{
    public static class Services
    {
        public static void ServiceManager()
        {
            string? search = null;

            while (true)
            {
                Console.Clear();

                ServiceController[] services = ServiceController.GetServices();

                DrawTable(services, search);

                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[green]Выберите действие:[/]")
                        .AddChoices(
                            "Поиск",
                            "Информация о службе",
                            "Запустить службу",
                            "Остановить службу",
                            "Перезапустить службу"
                        ));

                switch (choice)
                {
                    case "Поиск":
                        search = AnsiConsole.Ask<string>("Введите часть имени службы:");
                        if (string.IsNullOrWhiteSpace(search))
                        {
                            search = null;
                        }
                        else
                        {
                            search = search.Trim();
                        }
                        UIHelper.WaitForExit();
                        break;
                    case "Информация о службе":
                        GetServiceStatus(AnsiConsole.Ask<string>("Введите имя службы:"));
                        UIHelper.WaitForExit();
                        break;
                    case "Запустить службу":
                        StartService(AnsiConsole.Ask<string>("Введите имя службы:"));
                        UIHelper.WaitForExit();
                        break;
                    case "Остановить службу":
                        StopService(AnsiConsole.Ask<string>("Введите имя службы:"));
                        UIHelper.WaitForExit();
                        break;
                    case "Перезапустить службу":
                        RestartService(AnsiConsole.Ask<string>("Введите имя службы:"));
                        UIHelper.WaitForExit();
                        break;


                }
            }
        }

        private static void DrawTable(ServiceController[] services, string? search)
        {
            Console.Clear();

            AnsiConsole.MarkupLine("[bold green]Службы[/]");

            if (!string.IsNullOrWhiteSpace(search))
            {
                services = services.Where(service =>
                    service.ServiceName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    service.DisplayName.Contains(search, StringComparison.OrdinalIgnoreCase)).ToArray();
            }

            if (services.Length == 0)
            {
                AnsiConsole.MarkupLine("[yellow]Службы не найдены.[/]");
                return;
            }

            var table = new Table();
            table.Border(TableBorder.Rounded);

            table.AddColumn("Служба");
            table.AddColumn("Название");
            table.AddColumn("Тип");
            table.AddColumn("Статус");
            table.AddColumn("Возможность остановки");
            table.AddColumn("Возможность приостановки");

            foreach (var service in services)
            {
                table.AddRow(
                    new Markup(Markup.Escape(service.ServiceName)),
                    new Markup(Markup.Escape(service.DisplayName)),
                    new Markup(Markup.Escape(service.ServiceType.ToString())),
                    new Markup(Markup.Escape(service.Status.ToString())),
                    new Markup(service.CanStop ? "Да" : "Нет"),
                    new Markup(service.CanPauseAndContinue ? "Да" : "Нет")
                );
            }

            AnsiConsole.Write(table);
            AnsiConsole.MarkupLine($"[grey]Всего служб: {services.Count()}[/]");
        }

        private static bool IsAdministrator()
        {
            using WindowsIdentity identity = WindowsIdentity.GetCurrent();

            WindowsPrincipal principal = new WindowsPrincipal(identity);

            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }


        private static void StartService(string serviceName)
        {
            Console.Clear();
            if (!IsAdministrator())
            {
                AnsiConsole.MarkupLine(
                    "[red]Недостаточно прав. Запустите программу от имени администратора.[/]");
                return;
            }

            try
            {
                using var service = new ServiceController(serviceName);

                service.Refresh();

                if (service.Status == ServiceControllerStatus.Running)
                {
                    AnsiConsole.MarkupLine("[yellow]Служба уже запущена.[/]");
                    return;
                }

                if (service.Status != ServiceControllerStatus.Stopped)
                {
                    AnsiConsole.MarkupLine("[yellow]Служба находится в переходном состоянии.[/]");
                    return;
                }

                service.Start();
                service.WaitForStatus(
                    ServiceControllerStatus.Running,
                    TimeSpan.FromSeconds(30));

                AnsiConsole.MarkupLine("[green]Служба успешно запущена.[/]");
            }
            catch (Win32Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Ошибка доступа или запуска: {ex.Message}[/]");
            }
            catch (InvalidOperationException ex)
            {
                AnsiConsole.MarkupLine($"[red]Невозможно запустить службу: {ex.Message}[/]");
            }
            catch (System.TimeoutException)
            {
                AnsiConsole.MarkupLine("[red]Превышено время ожидания запуска.[/]");
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Ошибка: {ex.Message}[/]");
            }
        }

        private static void StopService(string serviceName)
        {
            Console.Clear();

            if (!IsAdministrator())
            {
                AnsiConsole.MarkupLine(
                    "[red]Недостаточно прав. Запустите программу от имени администратора.[/]");
                return;
            }

            try
            {
                using var service = new ServiceController(serviceName);

                service.Refresh();

                if (service.Status == ServiceControllerStatus.Stopped)
                {
                    AnsiConsole.MarkupLine("[yellow]Служба уже остановлена.[/]");
                    return;
                }

                if (service.Status != ServiceControllerStatus.Running)
                {
                    AnsiConsole.MarkupLine("[yellow]Служба находится в переходном состоянии.[/]");
                    return;
                }

                if (!service.CanStop)
                {
                    AnsiConsole.MarkupLine("[red]Остановка данной службы невозможна.[/]");
                    return;
                }

                service.Stop();
                service.WaitForStatus(
                    ServiceControllerStatus.Stopped,
                    TimeSpan.FromSeconds(30));

                AnsiConsole.MarkupLine("[green]Служба успешно остановлена.[/]");
            }
            catch (Win32Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Ошибка доступа или остановки: {ex.Message}[/]");
            }
            catch (InvalidOperationException ex)
            {
                AnsiConsole.MarkupLine($"[red]Невозможно остановить службу: {ex.Message}[/]");
            }
            catch (System.TimeoutException)
            {
                AnsiConsole.MarkupLine("[red]Превышено время ожидания остановки.[/]");
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Ошибка: {ex.Message}[/]");
            }
        }

        private static void RestartService(string serviceName)
        {
            Console.Clear();

            if (!IsAdministrator())
            {
                AnsiConsole.MarkupLine(
                    "[red]Недостаточно прав. Запустите программу от имени администратора.[/]");
                return;
            }

            try
            {
                using var service = new ServiceController(serviceName);

                service.Refresh();

                if (service.Status != ServiceControllerStatus.Running)
                {
                    AnsiConsole.MarkupLine("[yellow]Служба не запущена. Перезапуск невозможен.[/]");
                    return;
                }

                if (!service.CanStop)
                {
                    AnsiConsole.MarkupLine("[red]Остановка данной службы невозможна.[/]");
                    return;
                }

                service.Stop();
                service.WaitForStatus(
                    ServiceControllerStatus.Stopped,
                    TimeSpan.FromSeconds(30));

                service.Start();
                service.WaitForStatus(
                    ServiceControllerStatus.Running,
                    TimeSpan.FromSeconds(30));

                AnsiConsole.MarkupLine("[green]Служба успешно перезапущена.[/]");
            }
            catch (Win32Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Ошибка доступа или перезапуска: {ex.Message}[/]");
            }
            catch (InvalidOperationException ex)
            {
                AnsiConsole.MarkupLine($"[red]Ошибка операции: {ex.Message}[/]");
            }
            catch (System.TimeoutException)
            {
                AnsiConsole.MarkupLine("[red]Превышено время ожидания операции.[/]");
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Ошибка: {ex.Message}[/]");
            }
        }

        private static void GetServiceStatus(string serviceName)
        {
            Console.Clear();

            try
            {
                using var service = new ServiceController(serviceName);

                service.Refresh();

                AnsiConsole.MarkupLine($"[bold]Служба:[/] {service.DisplayName}");
                AnsiConsole.MarkupLine($"[bold]Имя:[/] {service.ServiceName}");
                AnsiConsole.MarkupLine($"[bold]Состояние:[/] {service.Status}");
                AnsiConsole.MarkupLine($"[bold]Тип:[/] {service.ServiceType}");
                AnsiConsole.MarkupLine($"[bold]Можно остановить:[/] {(service.CanStop ? "Да" : "Нет")}");
                AnsiConsole.MarkupLine($"[bold]Можно приостановить:[/] {(service.CanPauseAndContinue ? "Да" : "Нет")}");
            }
            catch (Win32Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Ошибка доступа: {ex.Message}[/]");
            }
            catch (InvalidOperationException ex)
            {
                AnsiConsole.MarkupLine($"[red]Служба не найдена или недоступна: {ex.Message}[/]");
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Ошибка: {ex.Message}[/]");
            }
        }

    }
}