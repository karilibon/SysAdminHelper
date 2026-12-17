using Spectre.Console;
using SysAdminHelper.Services;

namespace SysAdminHelper.UI
{
    public static class UIHelper
    {
        public static void SaveReport(string operationName, List<string> lines)
        {
            string? path = ReportService.SaveReport(operationName, string.Join(Environment.NewLine, lines));

            if (path != null)
            {
                AnsiConsole.MarkupLine($"\n[grey]Отчёт сохранён: {Markup.Escape(path)}[/]");
            }
        }

        public static void WaitForExit()
        {
            AnsiConsole.MarkupLine("\n[grey]Нажмите [yellow]Q[/] для возврата в меню[/]");

            while (Console.ReadKey(true).Key != ConsoleKey.Q)
            {
            }

            Console.Clear();
        }
    }
}