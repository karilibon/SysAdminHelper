using System.Net.NetworkInformation;
using System.Security.Principal;

namespace SysAdminHelper.Services
{
    public static class Ping
    {
        // Функция проверки узла в сети
        public static int PingHost(string address, int count = 5, int timeout = 0, int bufferSize = 32, List<string>? report = null)
        {
            byte[] buffer = new byte[bufferSize];

            int successPing = 0;

            using System.Net.NetworkInformation.Ping ping = new();

            for (int i = 0; i < count; i++)
            {
                try
                {
                    PingReply reply = ping.Send(address, timeout, buffer);

                    if (reply.Status == IPStatus.Success)
                    {
                        successPing++;
                        string line = $"Ответ от {reply.Address}: время= {reply.RoundtripTime}мс | размер пакета= {reply.Buffer.Length} байт | TTL={reply.Options?.Ttl}";
                        Console.WriteLine(line);
                        report?.Add(line);
                    }
                    else
                    {
                        string line = $"Ошибка: {reply.Status}";
                        Console.WriteLine(line);
                        report?.Add(line);
                    }
                }
                catch (PingException ex)
                {
                    Console.Write(ex);
                    report?.Add($"Ошибка: {ex.Message}");
                }
                
            }

            return successPing;
        }
    }
}