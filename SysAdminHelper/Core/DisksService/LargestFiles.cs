using System.IO;

namespace SysAdminHelper.Services
{
    public static class LargestFiles
    {
        public static List<string> Search(string folder, int count)
        {
            List<FileInfo> files = new List<FileInfo>();

            CollectFiles(folder, files);

            files.Sort((a, b) => b.Length.CompareTo(a.Length));

            List<string> result = new List<string>();

            for (int i = 0; i < files.Count && i < count; i++)
            {
                FileInfo file = files[i];

                result.Add($"{FormatSize(file.Length)} | {file.FullName}");
            }

            return result;
        }

        private static void CollectFiles(string folder, List<FileInfo> files)
        {
            try
            {
                foreach (string path in Directory.GetFiles(folder))
                {
                    try
                    {
                        files.Add(new FileInfo(path));
                    }
                    catch
                    {
                    }
                }
            }
            catch
            {
                return;
            }

            try
            {
                foreach (string subFolder in Directory.GetDirectories(folder))
                {
                    CollectFiles(subFolder, files);
                }
            }
            catch
            {
            }
        }
        public static string FormatSize(long bytes)
        {
            double gb = bytes / 1024.0 / 1024.0 / 1024.0;

            return gb.ToString("F2") + " ГБ";
        }
    }
}
