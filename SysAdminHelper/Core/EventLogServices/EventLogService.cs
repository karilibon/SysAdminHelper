using System.Diagnostics;
using System.Runtime.Versioning;

namespace SysAdminHelper.Services
{
    public class EventLogEntryInfo
    {
        public string Time { get; set; } = "";
        public string Level { get; set; } = "";
        public string Source { get; set; } = "";
        public string Message { get; set; } = "";
    }

    [SupportedOSPlatform("windows")]
    public static class EventLogService
    {
        // Возвращает последние count записей журнала с фильтром по уровню и источнику.
        public static List<EventLogEntryInfo> GetEntries(string logName, string? level, string? source, int count)
        {
            List<EventLogEntryInfo> result = new List<EventLogEntryInfo>();

            if (count <= 0)
            {
                return result;
            }

            using EventLog log = new EventLog(logName);

            for (int i = log.Entries.Count - 1; i >= 0 && result.Count < count; i--)
            {
                EventLogEntry entry = log.Entries[i];

                if (level == "Error" && entry.EntryType != EventLogEntryType.Error)
                {
                    continue;
                }

                if (level == "Warning" && entry.EntryType != EventLogEntryType.Warning)
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(source) &&
                    !entry.Source.Equals(source, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string message = (entry.Message ?? "").Replace("\r", " ").Replace("\n", " ");

                if (message.Length > 200)
                {
                    message = message[..200] + "...";
                }

                result.Add(new EventLogEntryInfo
                {
                    Time = entry.TimeGenerated.ToString("yyyy-MM-dd HH:mm:ss"),
                    Level = entry.EntryType.ToString(),
                    Source = entry.Source,
                    Message = message
                });
            }

            return result;
        }
    }
}
