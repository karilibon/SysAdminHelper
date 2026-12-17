using Spectre.Console;
using Spectre.Console.Rendering;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using SysAdminHelper.UI;

namespace SysAdminHelper.Services
{
    public static class NetworkService
    {
        public static void GetNetworkAdapters()
        {
            Console.Clear();

            NetworkInterface[] adapters = NetworkInterface.GetAllNetworkInterfaces();

            if (adapters.Length == 0)
            {
                AnsiConsole.MarkupLine(
                    "[red]Сетевые адаптеры не найдены.[/]");
                return;
            }

            AnsiConsole.Write(
                new Rule("[bold cyan]Сетевые адаптеры[/]")
                    .RuleStyle("cyan"));

            int activeCount = adapters.Count(a => a.OperationalStatus == OperationalStatus.Up);

            AnsiConsole.MarkupLine($"[grey]Всего адаптеров: {adapters.Length} | Активных: {activeCount}[/]\n");

            List<string> report = new List<string>();

            foreach (NetworkInterface adapter in adapters)
            {
                DisplayAdapter(adapter);

                IPInterfaceProperties properties = adapter.GetIPProperties();
                report.Add($"Адаптер: {adapter.Name}");
                report.Add($"  Описание: {adapter.Description}");
                report.Add($"  Статус: {adapter.OperationalStatus}");
                report.Add($"  Тип: {adapter.NetworkInterfaceType}");
                report.Add($"  Скорость: {adapter.Speed / 1_000_000.0:F2} Мбит/с");

                foreach (UnicastIPAddressInformation ip in properties.UnicastAddresses)
                {
                    report.Add($"  IP: {ip.Address}");
                }

                foreach (GatewayIPAddressInformation gateway in properties.GatewayAddresses)
                {
                    report.Add($"  Шлюз: {gateway.Address}");
                }

                foreach (IPAddress dns in properties.DnsAddresses)
                {
                    report.Add($"  DNS: {dns}");
                }
            }

            AnsiConsole.Write(
                new Rule().RuleStyle("cyan"));

            UIHelper.SaveReport("network_adapters", report);
        }

        private static void DisplayAdapter(NetworkInterface adapter)
        {
            var panel = new Panel(CreateAdapterContent(adapter))
            {
                Header = new PanelHeader(
                    $"[bold cyan]{Markup.Escape(adapter.Name)}[/]"),
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Grey)
            };

            AnsiConsole.Write(panel);
            AnsiConsole.WriteLine();
        }

        private static Rows CreateAdapterContent(NetworkInterface adapter)
        {
            IPInterfaceProperties properties = adapter.GetIPProperties();

            var infoTable = new Table()
                .Border(TableBorder.None)
                .HideHeaders()
                .AddColumn("Параметр")
                .AddColumn("Значение");

            string status = adapter.OperationalStatus switch
            {
                OperationalStatus.Up => "[green]Активен[/]",
                OperationalStatus.Down => "[red]Отключён[/]",
                _ => "[yellow]Неизвестно[/]"
            };

            string mac = string.Join(":",
                adapter.GetPhysicalAddress()
                    .GetAddressBytes()
                    .Select(b => b.ToString("X2")));

            infoTable.AddRow("[grey]Описание[/]", Markup.Escape(adapter.Description));

            infoTable.AddRow("[grey]Статус[/]", status);

            infoTable.AddRow("[grey]Тип[/]", adapter.NetworkInterfaceType.ToString());

            infoTable.AddRow("[grey]MAC[/]", string.IsNullOrEmpty(mac) ? "—" : mac);

            infoTable.AddRow("[grey]Скорость[/]", $"{adapter.Speed / 1_000_000.0:F2} Мбит/с");

            // IP-адреса
            var ipTable = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Grey)
                .AddColumn("[cyan]IP-адрес[/]")
                .AddColumn("[cyan]Маска[/]");

            foreach (UnicastIPAddressInformation ip in properties.UnicastAddresses)
            {
                string mask = ip.Address.AddressFamily ==
                    AddressFamily.InterNetwork
                    ? ip.IPv4Mask.ToString()
                    : "—";

                ipTable.AddRow(ip.Address.ToString(), mask);
            }

            // Шлюзы
            var gatewayTable = CreateListTable("Шлюзы");

            foreach (GatewayIPAddressInformation gateway in properties.GatewayAddresses)
            {
                gatewayTable.AddRow(gateway.Address.ToString());
            }

            // DNS
            var dnsTable = CreateListTable("DNS-серверы");

            foreach (IPAddress dns in properties.DnsAddresses)
            {
                dnsTable.AddRow(dns.ToString());
            }

            // DHCP
            var dhcpTable = CreateListTable("DHCP-серверы");

            foreach (IPAddress dhcp in properties.DhcpServerAddresses)
            {
                dhcpTable.AddRow(dhcp.ToString());
            }

            return new Rows(
                new IRenderable[]
                {
                    infoTable,
                    new Rule("[yellow]IP-адреса[/]").RuleStyle("grey"),
                    ipTable,
                    new Rule("[yellow]Шлюзы[/]").RuleStyle("grey"),
                    gatewayTable,
                    new Rule("[yellow]DNS[/]").RuleStyle("grey"),
                    dnsTable,
                    new Rule("[yellow]DHCP[/]").RuleStyle("grey"),
                    dhcpTable
                });
        }

        private static Table CreateListTable(string title)
        {
            return new Table()
                .Border(TableBorder.None)
                .HideHeaders()
                .AddColumn(title);
        }
    }
}
