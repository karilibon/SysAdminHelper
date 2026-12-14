using System.Management;
using Spectre.Console;
using SysAdminHelper.UI;

namespace SysAdminHelper.Services
{
    public static class UsersService 
    {
        public static void GetLocalUsers()
        {
            var searcher = new ManagementObjectSearcher("SELECT Name, Domain, Disabled, LocalAccount FROM Win32_UserAccount WHERE LocalAccount = TRUE");

            using (searcher)
            {
                var table = new Table();

                table.AddColumn("Имя пользователя");
                table.AddColumn("Домен");
                table.AddColumn("Статус");

                foreach (ManagementObject user in searcher.Get())
                {

                    table.AddRow(
                        user["Name"]?.ToString() ?? "Неизвестно",
                        user["Domain"]?.ToString() ?? "Неизвестно",
                        Convert.ToBoolean(user["Disabled"]) ? "[red]Отключён[/]" : "[green]Активен[/]");
                }

                AnsiConsole.Write(table);

                UIHelper.WaitForExit();
            }
        }

        public static void GetCurrentSession()
        {
            AnsiConsole.MarkupLine("[bold green]Текущая сессия[/]");

            AnsiConsole.MarkupLine(
                $"[yellow]Пользователь:[/] {Environment.UserName}");

            AnsiConsole.MarkupLine(
                $"[yellow]Домен:[/] {Environment.UserDomainName}");

            AnsiConsole.MarkupLine(
                $"[yellow]Компьютер:[/] {Environment.MachineName}");
        }
    }
    
}