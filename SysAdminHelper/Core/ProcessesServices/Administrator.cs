using Spectre.Console;
using System.Security.Principal;

namespace SysAdminHelper.Services
{
    public static class Administrator
    {
        public static bool RequireAdministrator(string featureName)
        {
            if (IsAdministrator())
                return true;

            AnsiConsole.MarkupLine(
                $"[red]Недостаточно прав для выполнения операции: {featureName}[/]");

            AnsiConsole.MarkupLine(
                "[yellow]Запустите программу от имени администратора.[/]");

            return false;
        }

        public static bool IsAdministrator()
        {
            using WindowsIdentity identity = WindowsIdentity.GetCurrent();

            WindowsPrincipal principal = new WindowsPrincipal(identity);

            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }
    }
}