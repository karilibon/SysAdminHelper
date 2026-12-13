using Spectre.Console;
using SysAdminHelper.Services;

namespace SysAdminHelper.UI
{
    public static class ProcessesMenu
    {
        public static void DrawProcessesMenu()
        {
            Console.Clear();

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]Управление процессами и службами[/]")
                    .AddChoices("Список процессов", "Список запущенных служб", "Выход"));

            switch (choice)
            {
                case "Список процессов":
                    DrawListOfProcesses();
                    break;
                
                case "Список запущенных служб":
                    DrawListOfServices();
                    break;

                case "Выход":
                    Console.Clear();
                    return;
            }

        }

        private static void DrawListOfProcesses()
        {
            Processes.TaskManager();
        }

        private static void DrawListOfServices()
        {
            throw new NotImplementedException();
        }
    }
}