using System.Management;
using Spectre.Console;

namespace SysAdminHelper.Services
{
    public static class OSService
    {
        public static string GetOSName()
        {
            var searcher = new ManagementObjectSearcher("SELECT Caption FROM Win32_OperatingSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["Caption"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }

        public static string GetManufacturer()
        {
            var searcher = new ManagementObjectSearcher("SELECT Manufacturer FROM Win32_OperatingSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["Manufacturer"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }

        public static string GetVersion()
        {
            var searcher = new ManagementObjectSearcher("SELECT Version FROM Win32_OperatingSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["Version"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }

        public static string GetBuildNumber()
        {
            var searcher = new ManagementObjectSearcher("SELECT BuildNumber FROM Win32_OperatingSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["BuildNumber"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }

        public static string GetOSArchitecture()
        {
            var searcher = new ManagementObjectSearcher("SELECT OSArchitecture FROM Win32_OperatingSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["OSArchitecture"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }

        public static string GetSerialNumber()
        {
            var searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_OperatingSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["SerialNumber"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }

        public static string GetRegisteredUser()
        {
            var searcher = new ManagementObjectSearcher("SELECT RegisteredUser FROM Win32_OperatingSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["RegisteredUser"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }

        public static string LastBootUpTime()
        {
            var searcher = new ManagementObjectSearcher("SELECT LastBootUpTime FROM Win32_OperatingSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["LastBootUpTime"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }

        public static string GetLocalDateTime()
        {
            var searcher = new ManagementObjectSearcher("SELECT LocalDateTime FROM Win32_OperatingSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["LocalDateTime"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }

        public static string GetStatus()
        {
            var searcher = new ManagementObjectSearcher("SELECT Status FROM Win32_OperatingSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["Status"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }
    }   
}