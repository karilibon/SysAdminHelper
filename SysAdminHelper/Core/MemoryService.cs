using System.Management;
using Spectre.Console;

namespace SysAdminHelper.Services
{
    public static class MemoryService
    {
        public static double GetVisibleMemorySize()
        {
            var searcher = new ManagementObjectSearcher("SELECT TotalVisibleMemorySize FROM Win32_OperatingSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                double memory = Convert.ToDouble(obj["TotalVisibleMemorySize"]) / (1024.0 * 1024.0);
                return Math.Round(memory, 2);
            }

            return 0;
        }

        public static double GetFreePhysicalMemory()
        {
            var searcher = new ManagementObjectSearcher("SELECT FreePhysicalMemory FROM Win32_OperatingSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                double memory = Convert.ToDouble(obj["FreePhysicalMemory"]) / (1024.0 * 1024.0);
                return Math.Round(memory, 2);
            }

            return 0;
        }

        public static double GetTotalVirtualMemorySize()
        {
            var searcher = new ManagementObjectSearcher("SELECT TotalVirtualMemorySize FROM Win32_OperatingSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                double memory = Convert.ToDouble(obj["TotalVirtualMemorySize"]) / (1024.0 * 1024.0);
                return Math.Round(memory, 2);
            }

            return 0;
        }


        public static double GetFreeVirtualMemory()
        {
            var searcher = new ManagementObjectSearcher("SELECT FreeVirtualMemory FROM Win32_OperatingSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                return Convert.ToUInt64(obj["FreeVirtualMemory"]) / (1024.0 * 1024.0);
            }

            return 0;
        }

        public static double GetSizeStoredInPagingFiles()
        {
            var searcher = new ManagementObjectSearcher("SELECT SizeStoredInPagingFiles FROM Win32_OperatingSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                return Convert.ToUInt64(obj["SizeStoredInPagingFiles"]) / (1024.0 * 1024.0);
            }

            return 0;
        }

        public static double GetTotalSwapSpaceSize()
        {
            var searcher = new ManagementObjectSearcher("SELECT TotalSwapSpaceSize FROM Win32_OperatingSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                return Convert.ToUInt64(obj["TotalSwapSpaceSize"]) / 1024.0;
            }

            return 0;
        }
    }
}