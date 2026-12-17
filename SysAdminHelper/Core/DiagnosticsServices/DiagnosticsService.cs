using System.Management;
using System.Runtime.InteropServices;

namespace SysAdminHelper.Services
{
    public static class DiagnosticsService
    {
        public static string GetOsVersion()
        {
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT Caption, Version FROM Win32_OperatingSystem");

                foreach (ManagementObject obj in searcher.Get())
                {
                    return $"{obj["Caption"]} ({obj["Version"]})";
                }
            }
            catch
            {
                // Если WMI недоступен, берём данные из .NET.
            }

            return RuntimeInformation.OSDescription;
        }

        public static string GetUptime()
        {
            TimeSpan uptime = TimeSpan.FromMilliseconds(Environment.TickCount64);

            return $"{(int)uptime.TotalDays} д. {uptime.Hours} ч. {uptime.Minutes} мин. {uptime.Seconds} сек.";
        }

        public static int GetCpuLoad()
        {
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT LoadPercentage FROM Win32_Processor");

                foreach (ManagementObject obj in searcher.Get())
                {
                    return Convert.ToInt32(obj["LoadPercentage"]);
                }
            }
            catch
            {
                // Не удалось получить загрузку CPU.
            }

            return 0;
        }

        public static List<string> GetQuickDiagnostics()
        {
            double totalRam = MemoryService.GetVisibleMemorySize();
            double freeRam = MemoryService.GetFreePhysicalMemory();
            double usedRam = Math.Round(totalRam - freeRam, 2);
            double usedPercent = totalRam > 0 ? Math.Round(usedRam / totalRam * 100, 1) : 0;

            return new List<string>
            {
                $"Версия ОС: {GetOsVersion()}",
                $"Аптайм: {GetUptime()}",
                $"ОЗУ всего: {totalRam} ГБ",
                $"ОЗУ занято: {usedRam} ГБ ({usedPercent}%)",
                $"ОЗУ свободно: {freeRam} ГБ",
                $"Загрузка CPU: {GetCpuLoad()}%"
            };
        }
    }
}
