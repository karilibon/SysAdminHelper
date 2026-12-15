using System.IO;

namespace SysAdminHelper.Services
{
    public static class FileSearch
    {
        public static List<string> SearchByMask(string folder, string mask)
        {
            List<string> result = new List<string>();

            FindByMask(folder, mask, result);

            return result;
        }

        private static void FindByMask(string folder, string mask, List<string> result)
        {
            try
            {
                foreach (string file in Directory.GetFiles(folder, mask))
                {
                    result.Add(file);
                }
            }
            catch
            {
                // Папка недоступна.
            }

            try
            {
                foreach (string subFolder in Directory.GetDirectories(folder))
                {
                    FindByMask(subFolder, mask, result);
                }
            }
            catch
            {
            }
        }

        public static List<string> SearchByContent(string folder, string text)
        {
            List<string> result = new List<string>();

            FindByContent(folder, text, result);

            return result;
        }

        private static void FindByContent(string folder, string text, List<string> result)
        {
            try
            {
                foreach (string file in Directory.GetFiles(folder))
                {
                    try
                    {
                        string content = File.ReadAllText(file);

                        if (content.Contains(text, StringComparison.OrdinalIgnoreCase))
                        {
                            result.Add(file);
                        }
                    }
                    catch
                    {
                        // Файл недоступен или не является текстовым.
                    }
                }
            }
            catch
            {
                // Папка недоступна.
            }

            try
            {
                foreach (string subFolder in Directory.GetDirectories(folder))
                {
                    FindByContent(subFolder, text, result);
                }
            }
            catch
            {
                // Не удалось получить список подпапок.
            }
        }
    }
}
