using System.Text;

namespace SysAdminHelper.Services
{
    public static class ReportService
    {
        public static int ReportsCreated { get; private set; }

        // Сохраняет текст отчёта в папку reports и возвращает путь к файлу.
        public static string? SaveReport(string operationName, string content)
        {
            try
            {
                string folder = Path.Combine(Directory.GetCurrentDirectory(), "reports");
                Directory.CreateDirectory(folder);

                string safeName = operationName.Trim();

                foreach (char c in Path.GetInvalidFileNameChars())
                {
                    safeName = safeName.Replace(c, '_');
                }

                safeName = safeName.Replace(' ', '_');

                if (string.IsNullOrWhiteSpace(safeName))
                {
                    safeName = "report";
                }

                string fileName = $"{safeName}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt";
                string path = Path.Combine(folder, fileName);

                File.WriteAllText(path, content, Encoding.UTF8);
                ReportsCreated++;

                return path;
            }
            catch
            {
                return null;
            }
        }
    }
}
