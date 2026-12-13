using Spectre.Console;

namespace SysAdminHelper.UI
{
    public static class UIHelper
    {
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