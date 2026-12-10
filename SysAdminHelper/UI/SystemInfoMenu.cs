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
                case "Операционная система":
                    OSInfo();
                    break;

                case "Процессор":
                    ProcessorInfo();
                    break;

                case "Память":
                    MemoryInfo();
                    break;
                
                case "Графический ускоритель":
                    break;
                
                case "Выход":
                    return;
            }
        }


        private static void ProcessorInfo()
        {
            Console.Clear();

            AnsiConsole.MarkupLine("[green]Информация о процессоре[/]");

            AnsiConsole.MarkupLine($"[bold]Процессор:[/] {Markup.Escape(ProcessorService.GetProcessorName())}");
            AnsiConsole.MarkupLine($"[bold]Производитель:[/] {Markup.Escape(ProcessorService.GetManufacturer())}");
            AnsiConsole.MarkupLine($"[bold]Id Процессора:[/] {Markup.Escape(ProcessorService.GetProcessorId())}");
            AnsiConsole.MarkupLine($"[bold]Сокет:[/] {Markup.Escape(ProcessorService.GetSocketDesignation())}");
            AnsiConsole.MarkupLine($"[bold]Архитектура:[/] {Markup.Escape(ProcessorService.GetArchitecture())}");
            AnsiConsole.MarkupLine($"[bold]Семейство:[/] {Markup.Escape(ProcessorService.GetFamily())}");
            AnsiConsole.MarkupLine($"[bold]Кол-во физических ядер:[/] {Markup.Escape(ProcessorService.GetNumberOfCores())}");
            AnsiConsole.MarkupLine($"[bold]Кол-во логических ядер:[/] {Markup.Escape(ProcessorService.GetNumberOfLogicalProcessors())}");
            AnsiConsole.MarkupLine($"[bold]Разрядность:[/] {Markup.Escape(ProcessorService.AddressWidth())}");

            AnsiConsole.MarkupLine("\n[grey italic]Нажмите любую клавишу для продолжения...[/]");
            Console.ReadKey();

            SystemInfoMenuDraw();
        }

        private static void OSInfo()
        {
            Console.Clear();

            AnsiConsole.MarkupLine("[green]Информация о операционной системе[/]");

            AnsiConsole.MarkupLine($"[bold]Название:[/] {Markup.Escape(OSService.GetOSName())}");
            AnsiConsole.MarkupLine($"[bold]Производитель:[/] {Markup.Escape(OSService.GetManufacturer())}");
            AnsiConsole.MarkupLine($"[bold]Версия:[/] {Markup.Escape(OSService.GetVersion())}");
            AnsiConsole.MarkupLine($"[bold]Версия сборки:[/] {Markup.Escape(OSService.GetBuildNumber())}");
            AnsiConsole.MarkupLine($"[bold]Архитектура ОС:[/] {Markup.Escape(OSService.GetOSArchitecture())}");
            AnsiConsole.MarkupLine($"[bold]Серийный номер:[/] {Markup.Escape(OSService.GetSerialNumber())}");
            AnsiConsole.MarkupLine($"[bold]Зарегестрированный пользователь:[/] {Markup.Escape(OSService.GetRegisteredUser())}");
            AnsiConsole.MarkupLine($"[bold]Дата и время последней загрузки ОС:[/] {Markup.Escape(OSService.LastBootUpTime())}");
            AnsiConsole.MarkupLine($"[bold]Статус системы:[/] {Markup.Escape(OSService.GetStatus())}");

            AnsiConsole.MarkupLine("\n[grey italic]Нажмите любую клавишу для продолжения...[/]");
            Console.ReadKey();

            SystemInfoMenuDraw();
        }

        private static void MemoryInfo()
        {
            Console.Clear();

            AnsiConsole.MarkupLine("[green]Информация о памяти[/]");

            AnsiConsole.MarkupLine($"[bold]Память(занято | свободно | всего):[/] {Markup.Escape((MemoryService.GetVisibleMemorySize() / MemoryService.GetFreePhysicalMemory()).ToString())} Гб | {Markup.Escape(MemoryService.GetFreePhysicalMemory().ToString())} Гб | {Markup.Escape(MemoryService.GetVisibleMemorySize().ToString())} Гб");
            AnsiConsole.MarkupLine($"[bold]Виртуальная память[/] {Markup.Escape(MemoryService.GetTotalVirtualMemorySize().ToString())}");
            AnsiConsole.MarkupLine($"[bold]Свободная виртуальная память:[/] {Markup.Escape(MemoryService.GetFreeVirtualMemory().ToString())}");
            AnsiConsole.MarkupLine($"[bold]Размер файла подкачки:[/] {Markup.Escape(MemoryService.GetSizeStoredInPagingFiles().ToString())}");
            AnsiConsole.MarkupLine($"[bold]Размер swap:[/] {Markup.Escape(MemoryService.GetTotalSwapSpaceSize().ToString())}");

            AnsiConsole.MarkupLine("\n[grey italic]Нажмите любую клавишу для продолжения...[/]");
            Console.ReadKey();

            SystemInfoMenuDraw();
        }
    }
}