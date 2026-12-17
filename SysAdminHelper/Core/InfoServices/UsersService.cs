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
                List<string> lines = new List<string>();

                table.AddColumn("Имя пользователя");
                table.AddColumn("Домен");
                table.AddColumn("Статус");

                foreach (ManagementObject user in searcher.Get())
                {
                    string name = user["Name"]?.ToString() ?? "Неизвестно";
                    string domain = user["Domain"]?.ToString() ?? "Неизвестно";
                    bool disabled = Convert.ToBoolean(user["Disabled"]);

                    table.AddRow(
                        name,
                        domain,
                        disabled ? "[red]Отключён[/]" : "[green]Активен[/]");

                    lines.Add($"{name} | {domain} | {(disabled ? "Отключён" : "Активен")}");
                }

                AnsiConsole.Write(table);

                UIHelper.SaveReport("local_users", lines);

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

            UIHelper.SaveReport("current_session", new List<string>
            {
                $"Пользователь: {Environment.UserName}",
                $"Домен: {Environment.UserDomainName}",
                $"Компьютер: {Environment.MachineName}"
            });
        }
    }
    
}