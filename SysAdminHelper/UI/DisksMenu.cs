using Spectre.Console;
using SysAdminHelper.Services;

namespace SysAdminHelper.UI
{
    public static class DisksMenu
    {
        public static void DrawDisksMenu()
        {
            Console.Clear();

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]Работа с дисками и файлами[/]")
                    .AddChoices("Информация о дисках", "Крупнейшие файлы в папке", "Поиск файлов по маске", "Поиск файлов по содержимому", "Выход"));

            switch (choice)
            {
                case "Информация о дисках":
                    DrawInfoOfDisks();
                    break;

                case "Крупнейшие файлы в папке":
                    DrawLargestFiles();
                    break;

                case "Поиск файлов по маске":
                    DrawSearchFiles();
                    break;

                case "Поиск файлов по содержимому":
                    DrawSearchByContent();
                    break;

                case "Выход":
                    Console.Clear();
                    return;
            }
        }

        private static void DrawInfoOfDisks()
        {
            Console.Clear();

            Disks.GetDisks();

            UIHelper.WaitForExit();

            DrawDisksMenu();
        }

        private static void DrawLargestFiles()
        {
            Console.Clear();

            AnsiConsole.MarkupLine("[green]Крупнейшие файлы в папке[/]");

            string folder = AnsiConsole.Ask<string>("Введите путь к папке:");
            int count = AnsiConsole.Ask<int>("Сколько файлов вывести:");

            List<string> files = LargestFiles.Search(folder, count);

            if (files.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]Файлы не найдены.[/]");
            }
            else
            {
                foreach (string file in files)
                {
                    AnsiConsole.MarkupLine(Markup.Escape(file));
                }
            }

            UIHelper.SaveReport("largest_files", files);

            UIHelper.WaitForExit();

            DrawDisksMenu();
        }

        private static void DrawSearchFiles()
        {
            Console.Clear();

            AnsiConsole.MarkupLine("[green]Поиск файлов по маске[/]");

            string folder = AnsiConsole.Ask<string>("Введите путь к папке:");
            string mask = AnsiConsole.Ask<string>("Введите маску (например, *.txt):");

            List<string> files = FileSearch.SearchByMask(folder, mask);

            if (files.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]Файлы не найдены.[/]");
            }
            else
            {
                foreach (string file in files)
                {
                    AnsiConsole.MarkupLine(Markup.Escape(file));
                }

                AnsiConsole.MarkupLine($"[grey]Найдено файлов: {files.Count}[/]");
            }

            UIHelper.SaveReport("file_search_mask", files);

            UIHelper.WaitForExit();

            DrawDisksMenu();
        }

        private static void DrawSearchByContent()
        {
            Console.Clear();

            AnsiConsole.MarkupLine("[green]Поиск файлов по содержимому[/]");

            string folder = AnsiConsole.Ask<string>("Введите путь к папке:");
            string text = AnsiConsole.Ask<string>("Введите текст для поиска:");

            List<string> files = FileSearch.SearchByContent(folder, text);

            if (files.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]Файлы не найдены.[/]");
            }
            else
            {
                foreach (string file in files)
                {
                    AnsiConsole.MarkupLine(Markup.Escape(file));
                }

                AnsiConsole.MarkupLine($"[grey]Найдено файлов: {files.Count}[/]");
            }

            UIHelper.SaveReport("file_search_content", files);

            UIHelper.WaitForExit();

            DrawDisksMenu();
        }
    }
}
