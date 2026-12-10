using Spectre.Console;
using SysAdminHelper.Services;

namespace SysAdminHelper.UI
{
    public static class SystemInfoMenu
    {
        public static void SystemInfoMenuDraw()
        {
            Console.Clear();

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]Выберите действие:[/]")
                    .AddChoices("Общая информация", "Операционная система", "Процессор", "Память", "Диски", "Графический ускоритель", "Выход"));

            switch (choice)
            {
                case "Процессор":
                    ProcessorInfo();
                    break;
                
                case "Выход":
                    return;
            }
        }


        private static void ProcessorInfo()
        {
            Console.Clear();

            AnsiConsole.MarkupLine("[green]Информация о процессоре[/]");

            AnsiConsole.MarkupLine($"Процессор: {Markup.Escape(ProcessorService.GetProcessorName())}");
            AnsiConsole.MarkupLine($"Производитель: {Markup.Escape(ProcessorService.GetManufacturer())}");
            AnsiConsole.MarkupLine($"Id Процессора: {Markup.Escape(ProcessorService.GetProcessorId())}");
            AnsiConsole.MarkupLine($"Сокет: {Markup.Escape(ProcessorService.GetSocketDesignation())}");
            AnsiConsole.MarkupLine($"Архитектура: {Markup.Escape(ProcessorService.GetArchitecture())}");
            AnsiConsole.MarkupLine($"Семейство: {Markup.Escape(ProcessorService.GetFamily())}");
            AnsiConsole.MarkupLine($"Кол-во физических ядер: {Markup.Escape(ProcessorService.GetNumberOfCores())}");
            AnsiConsole.MarkupLine($"Кол-во логических ядер {Markup.Escape(ProcessorService.GetNumberOfLogicalProcessors())}");
            AnsiConsole.MarkupLine($"Разрядность: {Markup.Escape(ProcessorService.AddressWidth())}");

            AnsiConsole.MarkupLine("\n[grey]Нажмите любую клавишу для продолжения...[/]");
            Console.ReadKey();

            SystemInfoMenuDraw();
        }
    }
}