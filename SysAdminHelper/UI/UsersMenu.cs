using Spectre.Console;
using SysAdminHelper.Services;

namespace SysAdminHelper.UI
{
    public static class UsersMenu 
    {
        public static void DrawDisksMenu()
        {
            Console.Clear();

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]Работа с сетью[/]")
                    .AddChoices("Список локальных пользователей", "Информация о текущей сессии", "Выход"));

            switch (choice)
            {
                case "Список локальных пользователей":
                    DrawListUsers();
                    break;

                case "Информация о текущей сессии":
                    DrawInfoOfSession();
                    break;

                case "Выход":
                    Console.Clear();
                    return;
            }
        }

        private static void DrawListUsers()
        {
            UsersService.GetLocalUsers();
        }

        private static void DrawInfoOfSession()
        {
            UsersService.GetCurrentSession();
        }
    }

}