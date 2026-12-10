using System.Net.NetworkInformation;
using System.Security.Principal;

namespace SysAdminHelper.Services
{
    public static class Ping
    {
        public static void PingHost(string address, int count, int timeout, int bufferSize)
        {
            byte[] buffer = new byte[bufferSize];

            using System.Net.NetworkInformation.Ping ping = new();

            for (int i = 0; i < count; i++)
            {
                PingReply reply = ping.Send(address, timeout, buffer);

                if (reply.Status == IPStatus.Success)
                {
                    Console.WriteLine($"Ответ от {reply.Address}: время={reply.RoundtripTime}мс | размер пакета={reply.Buffer.Length} байт | TTL={reply.Options?.Ttl}");
                }
                else
                {
                    Console.WriteLine($"Ошибка: {reply.Status}"); 
                }
            }

            
        }
    }
}