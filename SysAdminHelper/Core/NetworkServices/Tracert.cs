using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using Spectre.Console;


// Трассировка маршрута к google.com [142.250.x.x]
// Максимальное количество узлов: 30

//   1    1 ms    1 ms    1 ms    192.168.1.1
//   2    5 ms    4 ms    5 ms    10.10.0.1
//   3   12 ms   11 ms   13 ms    172.16.0.1
//   4    *       *       *       -
//   5   25 ms   24 ms   26 ms    ...
//   6   31 ms   30 ms   32 ms    142.250.x.x

// Трассировка завершена.

namespace SysAdminHelper.Services
{
    public static class Tracert
    {
        public static void TraceRoute(string destination, int bufferSize = 32, int maxHops = 30, int timeout = 4000, List<string>? report = null)
        {
            IPAddress? address;

            if (!IPAddress.TryParse(destination, out address))
            {
                address = Dns.GetHostAddresses(destination)
                    .FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);
            }

            if (address == null)
            {
                AnsiConsole.MarkupLine("[red]Не удалось определить IP-адрес.[/]");
                report?.Add($"Трассировка {destination}: не удалось определить IP-адрес.");
                return;
            }

            AnsiConsole.MarkupLine($"[green]Трассировка маршрута к [/]{destination} ({address})");
            AnsiConsole.MarkupLine($"[green]Максимальное количество узлов:[/] {maxHops}");

            report?.Add($"Трассировка маршрута к {destination} ({address})");
            report?.Add($"Максимальное количество узлов: {maxHops}");

            using System.Net.NetworkInformation.Ping ping = new();

            byte[] buffer = new byte[bufferSize];

            bool destinationReached = false;

            for (int ttl = 1; ttl <= maxHops; ttl++)
            {
                IPAddress? hopAddress = null;
                string reportLine = $"Узел {ttl}:";

                AnsiConsole.Markup($"Узел {ttl}:");

                for (int i = 0; i < 3; i++)
                {
                    PingOptions options = new PingOptions(ttl, true);

                    try
                    {
                        PingReply reply = ping.Send(address.ToString(), timeout, buffer, options);
                        
                        if (reply.Status == IPStatus.TimedOut)
                        {
                            AnsiConsole.Markup(" * ");
                            reportLine += " * ";
                            continue;
                        }
                        
                        if (reply.Address != null)
                        {
                            AnsiConsole.Markup($" {reply.RoundtripTime} мс ");
                            reportLine += $" {reply.RoundtripTime} мс ";
                            hopAddress = reply.Address;
                        }

                        if (reply.Status == IPStatus.Success)
                        {
                            destinationReached = true;
                        }
                        else if (reply.Status == IPStatus.TtlExpired)
                        {
                        }
                        else
                        {
                            AnsiConsole.Markup($"Ошибка: {reply.Status}");
                            reportLine += $" Ошибка: {reply.Status}";
                        }
                    }
                    catch (PingException ex)
                    {
                        Console.Write(ex);
                        reportLine += $" Ошибка: {ex.Message}";
                    }
                }

                AnsiConsole.Markup($"{hopAddress?.ToString() ?? "-"} \n");
                report?.Add($"{reportLine} {hopAddress?.ToString() ?? "-"}");

                if (destinationReached)
                {
                    AnsiConsole.MarkupLine("[green]Трассировка завершена.[/]");
                    report?.Add("Трассировка завершена.");
                    break;
                }
            }
        }
    }
}