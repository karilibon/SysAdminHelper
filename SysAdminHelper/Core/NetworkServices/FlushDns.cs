using System.Diagnostics;

namespace SysAdminHelper.Services
{
    public static class FlushDns
    {
        public static bool Flush()
        {
            var process = new Process();

            process.StartInfo.FileName = "ipconfig";
            process.StartInfo.Arguments = "/flushdns";

            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;

            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;

            process.Start();

            // string output = process.StandardOutput.ReadToEnd();
            // string error = process.StandardError.ReadToEnd();

            process.WaitForExit();

            if (process.ExitCode == 0)
            {
                // AnsiConsole.MarkupLine("[green]DNS-кэш успешно очищен![/]");
                // AnsiConsole.WriteLine(output);
                return true;
            }
            else
            {
                // AnsiConsole.MarkupLine("[red]Не удалось очистить DNS-кэш.[/]");
                // AnsiConsole.WriteLine(error);
                return false;
            }
        }
    }
}