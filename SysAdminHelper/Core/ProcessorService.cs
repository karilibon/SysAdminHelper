using System.Management;
using Spectre.Console;

namespace SysAdminHelper.Services
{
    public static class ProcessorService
    {
        public static string GetProcessorName()
        {
            var searcher = new ManagementObjectSearcher("SELECT Name FROM Win32_Processor");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["Name"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }

        public static string GetManufacturer()
        {
            var searcher = new ManagementObjectSearcher("SELECT Manufacturer FROM Win32_Processor");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["Manufacturer"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }

        public static string GetProcessorId()
        {
            var searcher = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["ProcessorId"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }

        public static string GetSocketDesignation()
        {
            var searcher = new ManagementObjectSearcher("SELECT SocketDesignation FROM Win32_Processor");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["SocketDesignation"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }

        public static string GetArchitecture()
        {
            var searcher = new ManagementObjectSearcher("SELECT Architecture FROM Win32_Processor");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["Architecture"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }

        public static string GetFamily()
        {
            var searcher = new ManagementObjectSearcher("SELECT Family FROM Win32_Processor");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["Family"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }

        public static string GetNumberOfCores()
        {
            var searcher = new ManagementObjectSearcher("SELECT NumberOfCores FROM Win32_Processor");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["NumberOfCores"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }

        public static string GetNumberOfLogicalProcessors()
        {
            var searcher = new ManagementObjectSearcher("SELECT NumberOfLogicalProcessors FROM Win32_Processor");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["NumberOfLogicalProcessors"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }

        public static string AddressWidth()
        {
            var searcher = new ManagementObjectSearcher("SELECT AddressWidth FROM Win32_Processor");

            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["AddressWidth"]?.ToString() ?? "Неизвествно";
            }

            return "Неизвестно";
        }
    }
}