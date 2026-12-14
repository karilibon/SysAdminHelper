using System.Diagnostics;
using Spectre.Console;

namespace SysAdminHelper.Services
{
    public class ProcessInfo
    {
        public int Pid { get; set; }
        public string Name { get; set; } = "";
        public double CpuPercent { get; set; }
        public double MemoryMb { get; set; }
        public string Path { get; set; } = "";
        public string Priority { get; set; } = "";
    }

    public static class Processes
    {
        public static void TaskManager()
        {
            string? search = null;
            string sortBy = "CPU";
            bool descending = true;

            while (true)
            {
                Console.Clear();

                List<ProcessInfo> processes = GetProcesses(search, sortBy, descending);
                DrawTable(processes, search, sortBy, descending);

                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[green]Выберите действие:[/]")
                        .AddChoices(
                            "Сортировка",
                            "Поиск",
                            "Сбросить поиск",
                            "Завершить процесс по PID",
                            "Завершить процесс по имени",
                            "Обновить",
                            "Выход"));

                switch (choice)
                {
                    case "Сортировка":
                        sortBy = AnsiConsole.Prompt(
                            new SelectionPrompt<string>()
                                .Title("[green]Сортировать по:[/]")
                                .AddChoices("CPU", "Память", "Имя"));

                        // Имя удобнее читать по возрастанию, а нагрузку — по убыванию.
                        descending = sortBy != "Имя";
                        break;

                    case "Поиск":
                        search = AnsiConsole.Ask<string>("Введите часть имени процесса или PID:");
                        if (string.IsNullOrWhiteSpace(search))
                        {
                            search = null;
                        }
                        else
                        {
                            search = search.Trim();
                        }
                        break;

                    case "Сбросить поиск":
                        search = null;
                        break;

                    case "Завершить процесс по PID":
                        KillProcessByPid();
                        break;

                    case "Завершить процесс по имени":
                        KillProcessByName();
                        break;

                    case "Обновить":
                        break;

                    case "Выход":
                        Console.Clear();
                        return;
                }
            }
        }

        // // Просто вывести список процессов по умолчанию (по CPU).
        // public static void GetAllProcesses()
        // {
        //     List<ProcessInfo> processes = GetProcesses(null, "CPU", true);
        //     DrawTable(processes, null, "CPU", true);
        // }

        // Получаем список процессов. CPU считается по разнице двух замеров с паузой 500 мс.
        public static List<ProcessInfo> GetProcesses(string? search, string sortBy, bool descending)
        {
            Process[] allProcesses;

            try
            {
                allProcesses = Process.GetProcesses();
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Не удалось получить процессы: {Markup.Escape(ex.Message)}[/]");
                return new List<ProcessInfo>();
            }

            // Запоминаем CPU до паузы.
            var cpuBefore = new Dictionary<int, TimeSpan>();

            foreach (Process process in allProcesses)
            {
                try
                {
                    cpuBefore[process.Id] = process.TotalProcessorTime;
                }
                catch
                {
                    // Некоторым системным процессам нельзя прочитать CPU.
                }
            }

            Thread.Sleep(500);

            var result = new List<ProcessInfo>();

            foreach (Process process in allProcesses)
            {
                try
                {
                    string name = process.ProcessName;

                    // Поиск по имени или PID.
                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        bool nameMatches = name.Contains(search, StringComparison.OrdinalIgnoreCase);
                        bool pidMatches = process.Id.ToString().Contains(search);

                        if (!nameMatches && !pidMatches)
                        {
                            continue;
                        }
                    }

                    double cpu = 0;

                    if (cpuBefore.ContainsKey(process.Id))
                    {
                        TimeSpan before = cpuBefore[process.Id];
                        TimeSpan now = process.TotalProcessorTime;

                        cpu = (now - before).TotalMilliseconds
                            / 500.0
                            / Environment.ProcessorCount
                            * 100.0;

                        if (cpu < 0)
                        {
                            cpu = 0;
                        }
                    }

                    string path;

                    try
                    {
                        path = process.MainModule?.FileName ?? "Недоступно";
                    }
                    catch
                    {
                        path = "Недоступно";
                    }

                    string priority;

                    try
                    {
                        priority = process.PriorityClass.ToString();
                    }
                    catch
                    {
                        priority = "Недоступно";
                    }

                    result.Add(new ProcessInfo
                    {
                        Pid = process.Id,
                        Name = name,
                        CpuPercent = cpu,
                        MemoryMb = process.WorkingSet64 / 1024.0 / 1024.0,
                        Path = path,
                        Priority = priority
                    });
                }
                catch
                {
                    // Процесс уже завершился или доступ к нему запрещён.
                }
            }

            foreach (Process process in allProcesses)
            {
                process.Dispose();
            }

            if (sortBy == "Память")
            {
                result.Sort((a, b) => descending
                    ? b.MemoryMb.CompareTo(a.MemoryMb)
                    : a.MemoryMb.CompareTo(b.MemoryMb));
            }
            else if (sortBy == "Имя")
            {
                result.Sort((a, b) => descending
                    ? string.Compare(b.Name, a.Name, StringComparison.CurrentCultureIgnoreCase)
                    : string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase));
            }
            else
            {
                result.Sort((a, b) => descending
                    ? b.CpuPercent.CompareTo(a.CpuPercent)
                    : a.CpuPercent.CompareTo(b.CpuPercent));
            }

            return result;
        }

        public static bool KillByPid(int pid, out string message)
        {
            if (pid == Environment.ProcessId)
            {
                message = "Нельзя завершить текущую программу.";
                return false;
            }

            try
            {
                using Process process = Process.GetProcessById(pid);

                string name = process.ProcessName;
                process.Kill(true);
                process.WaitForExit(5000);

                message = $"Процесс {name} (PID {pid}) завершён.";
                return true;
            }
            catch (Exception ex)
            {
                message = $"Не удалось завершить процесс с PID {pid}: {ex.Message}";
                return false;
            }
        }

        public static int KillByName(string name, out string message)
        {
            name = name.Trim();

            if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            {
                name = name[..^4];
            }

            Process[] found = Process.GetProcessesByName(name);

            if (found.Length == 0)
            {
                message = $"Процессы с именем \"{name}\" не найдены.";
                return 0;
            }

            int killed = 0;
            var errors = new List<string>();

            foreach (Process process in found)
            {
                if (process.Id == Environment.ProcessId)
                {
                    errors.Add($"PID {process.Id} пропущен: это текущая программа");
                    process.Dispose();
                    continue;
                }

                try
                {
                    process.Kill(true);
                    process.WaitForExit(5000);
                    killed++;
                }
                catch (Exception ex)
                {
                    errors.Add($"PID {process.Id}: {ex.Message}");
                }

                process.Dispose();
            }

            message = $"Завершено процессов: {killed}.";

            if (errors.Count > 0)
            {
                message += $" Ошибки: {string.Join("; ", errors)}";
            }

            return killed;
        }

        private static void DrawTable(List<ProcessInfo> processes, string? search, string sortBy, bool descending)
        {
            string direction = descending ? "по убыванию" : "по возрастанию";

            AnsiConsole.MarkupLine("[bold green]Процессы[/]");
            AnsiConsole.MarkupLine(
                $"[grey]Сортировка: {sortBy} ({direction}) | Поиск: {Markup.Escape(search ?? "нет")}[/]");

            if (processes.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]Процессы не найдены.[/]");
                return;
            }

            var table = new Table();
            table.Border(TableBorder.Rounded);

            table.AddColumn("PID");
            table.AddColumn("Процесс");
            table.AddColumn("CPU (%)");
            table.AddColumn("Память (Мб)");
            table.AddColumn("Приоритет");
            table.AddColumn("Полный путь к EXE");

            foreach (ProcessInfo process in processes)
            {
                table.AddRow(
                    process.Pid.ToString(),
                    Markup.Escape(process.Name),
                    process.CpuPercent.ToString("F1"),
                    process.MemoryMb.ToString("F1"),
                    Markup.Escape(process.Priority),
                    Markup.Escape(process.Path));
            }

            AnsiConsole.Write(table);
            AnsiConsole.MarkupLine($"[grey]Всего процессов: {processes.Count}[/]");
        }

        private static void KillProcessByPid()
        {
            int pid = AnsiConsole.Ask<int>("Введите PID процесса:");

            if (KillByPid(pid, out string message))
            {
                AnsiConsole.MarkupLine($"[green]{Markup.Escape(message)}[/]");
            }
            else
            {
                AnsiConsole.MarkupLine($"[red]{Markup.Escape(message)}[/]");
            }

            WaitForAnyKey();
        }

        private static void KillProcessByName()
        {
            string name = AnsiConsole.Ask<string>("Введите имя процесса (например, notepad или notepad.exe):").Trim();

            if (name == "")
            {
                return;
            }

            if (!AnsiConsole.Confirm($"Завершить все процессы с именем [yellow]{Markup.Escape(name)}[/]?"))
            {
                return;
            }

            int killed = KillByName(name, out string message);

            if (killed > 0)
            {
                AnsiConsole.MarkupLine($"[green]{Markup.Escape(message)}[/]");
            }
            else
            {
                AnsiConsole.MarkupLine($"[red]{Markup.Escape(message)}[/]");
            }

            WaitForAnyKey();
        }

        private static void WaitForAnyKey()
        {
            AnsiConsole.MarkupLine("[grey]Нажмите любую клавишу для продолжения...[/]");
            Console.ReadKey(true);
        }
    }
}
