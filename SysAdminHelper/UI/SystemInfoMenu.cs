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
                    Console.Clear();
                    return;
            }
        }


        private static void ProcessorInfo()
        {
            Console.Clear();

            AnsiConsole.MarkupLine("[green]Информация о процессоре[/]");

            List<string> lines = new List<string>
            {
                $"Процессор: {ProcessorService.GetProcessorName()}",
                $"Производитель: {ProcessorService.GetManufacturer()}",
                $"Id Процессора: {ProcessorService.GetProcessorId()}",
                $"Сокет: {ProcessorService.GetSocketDesignation()}",
                $"Архитектура: {ProcessorService.GetArchitecture()}",
                $"Семейство: {ProcessorService.GetFamily()}",
                $"Кол-во физических ядер: {ProcessorService.GetNumberOfCores()}",
                $"Кол-во логических ядер: {ProcessorService.GetNumberOfLogicalProcessors()}",
                $"Разрядность: {ProcessorService.AddressWidth()}"
            };

            foreach (string line in lines)
            {
                AnsiConsole.MarkupLine(Markup.Escape(line));
            }

            UIHelper.SaveReport("processor_info", lines);

            UIHelper.WaitForExit();

            SystemInfoMenuDraw();
        }

        private static void OSInfo()
        {
            Console.Clear();

            AnsiConsole.MarkupLine("[green]Информация о операционной системе[/]");

            List<string> lines = new List<string>
            {
                $"Название: {OSService.GetOSName()}",
                $"Производитель: {OSService.GetManufacturer()}",
                $"Версия: {OSService.GetVersion()}",
                $"Версия сборки: {OSService.GetBuildNumber()}",
                $"Архитектура ОС: {OSService.GetOSArchitecture()}",
                $"Серийный номер: {OSService.GetSerialNumber()}",
                $"Зарегистрированный пользователь: {OSService.GetRegisteredUser()}",
                $"Дата и время последней загрузки ОС: {OSService.LastBootUpTime()}",
                $"Статус системы: {OSService.GetStatus()}"
            };

            foreach (string line in lines)
            {
                AnsiConsole.MarkupLine(Markup.Escape(line));
            }

            UIHelper.SaveReport("os_info", lines);

            UIHelper.WaitForExit();

            SystemInfoMenuDraw();
        }

        private static void MemoryInfo()
        {
            Console.Clear();

            AnsiConsole.MarkupLine("[green]Информация о памяти[/]");

            double total = MemoryService.GetVisibleMemorySize();
            double free = MemoryService.GetFreePhysicalMemory();
            double used = Math.Round(total - free, 2);

            List<string> lines = new List<string>
            {
                $"Память (занято | свободно | всего): {used} Гб | {free} Гб | {total} Гб",
                $"Виртуальная память: {MemoryService.GetTotalVirtualMemorySize()} Гб",
                $"Свободная виртуальная память: {MemoryService.GetFreeVirtualMemory()} Гб",
                $"Размер файла подкачки: {MemoryService.GetSizeStoredInPagingFiles()} Гб",
                $"Размер swap: {MemoryService.GetTotalSwapSpaceSize()} Гб"
            };

            foreach (string line in lines)
            {
                AnsiConsole.MarkupLine(Markup.Escape(line));
            }

            UIHelper.SaveReport("memory_info", lines);

            UIHelper.WaitForExit();

            SystemInfoMenuDraw();
        }
    }
}