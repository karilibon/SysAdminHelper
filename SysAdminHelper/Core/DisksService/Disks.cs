using System.IO;
using Spectre.Console;
using SysAdminHelper.UI;

namespace SysAdminHelper.Services
{
    public static class Disks
    {
        public static void GetDisks()
        {
            DriveInfo[] drives = DriveInfo.GetDrives();

            var table = new Table();
            List<string> lines = new List<string>();
            table.Border(TableBorder.Rounded);

            table.Title("[bold green]Информация о дисках[/]");

            table.AddColumn("Диск");
            table.AddColumn("Тип");
            table.AddColumn("Файловая система");
            table.AddColumn("Объём (ГБ)");
            table.AddColumn("Занято (ГБ)");
            table.AddColumn("Свободно (ГБ)");

            foreach (DriveInfo drive in drives)
            {
                try
                {
                    if (!drive.IsReady)
                        continue;

                    double total = drive.TotalSize / Math.Pow(1024, 3);
                    double free = drive.TotalFreeSpace / Math.Pow(1024, 3);
                    double used = total - free;

                    table.AddRow(
                        drive.Name,
                        drive.DriveType.ToString(),
                        drive.DriveFormat,
                        total.ToString("F2"),
                        used.ToString("F2"),
                        free.ToString("F2")
                    );

                    lines.Add($"{drive.Name} | {drive.DriveType} | {drive.DriveFormat} | всего: {total:F2} ГБ | занято: {used:F2} ГБ | свободно: {free:F2} ГБ");
                }
                catch (IOException)
                {
                    // Пропускаем недоступный диск
                }
                catch (UnauthorizedAccessException)
                {
                    // Нет доступа к диску
                }
            }

            AnsiConsole.Write(table);
            UIHelper.SaveReport("disks_info", lines);
        }
    }
}