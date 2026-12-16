using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using GStockSW4.Setup.Models;

namespace GStockSW4.Setup.Services;

/// <summary>
/// Discovers running GStockSW4 Server beacons (UDP 45890) and SQL Server Browser nodes (UDP 1434)
/// on the local area network so Client installations require zero manual IP guesswork.
/// </summary>
public static class LanServerScanner
{
    public const int DefaultDiscoveryPort = 45890;
    public const string ProbeToken = "GSTOCK_DISCOVER_V1";

    public static async Task<List<DiscoveredLanServer>> ScanAsync(
        int discoveryPort = DefaultDiscoveryPort,
        int timeoutMs = 1800,
        CancellationToken ct = default)
    {
        var hits = new List<DiscoveredLanServer>();
        var sync = new object();

        var t1 = ProbeBeaconsAsync(discoveryPort, timeoutMs, info => { lock (sync) hits.Add(info); }, ct);
        var t2 = ProbeSqlBrowserAsync(timeoutMs, info => { lock (sync) hits.Add(info); }, ct);

        await Task.WhenAll(t1, t2);

        var deduped = new Dictionary<string, DiscoveredLanServer>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in hits.OrderBy(h => h.Source == "GStock Beacon" ? 0 : 1))
        {
            var key = $"{item.HostName}|{item.SqlInstance}";
            deduped.TryAdd(key, item);
        }

        return deduped.Values
            .OrderBy(h => h.Source == "GStock Beacon" ? 0 : 1)
            .ThenBy(h => h.HostName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static async Task ProbeBeaconsAsync(
        int port,
        int timeoutMs,
        Action<DiscoveredLanServer> onFound,
        CancellationToken ct)
    {
        try
        {
            using var udp = new UdpClient(AddressFamily.InterNetwork);
            udp.EnableBroadcast = true;
            var payload = Encoding.UTF8.GetBytes(ProbeToken);

            foreach (var ep in GetBroadcastTargets(port))
            {
                try { await udp.SendAsync(payload, ep, ct); } catch { }
            }

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(timeoutMs);

            while (!timeoutCts.IsCancellationRequested)
            {
                var res = await udp.ReceiveAsync(timeoutCts.Token);
                var json = Encoding.UTF8.GetString(res.Buffer);
                var parsed = JsonSerializer.Deserialize<DiscoveredLanServer>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (parsed != null)
                {
                    if (string.IsNullOrWhiteSpace(parsed.IpAddress))
                        parsed.IpAddress = res.RemoteEndPoint.Address.ToString();
                    onFound(parsed);
                }
            }
        }
        catch { }
    }

    private static async Task ProbeSqlBrowserAsync(
        int timeoutMs,
        Action<DiscoveredLanServer> onFound,
        CancellationToken ct)
    {
        try
        {
            using var udp = new UdpClient(AddressFamily.InterNetwork);
            udp.EnableBroadcast = true;
            var probe = new byte[] { 0x02 };

            foreach (var ep in GetBroadcastTargets(1434))
            {
                try { await udp.SendAsync(probe, ep, ct); } catch { }
            }

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(timeoutMs);

            while (!timeoutCts.IsCancellationRequested)
            {
                var res = await udp.ReceiveAsync(timeoutCts.Token);
                if (res.Buffer.Length <= 3) continue;

                var text = Encoding.ASCII.GetString(res.Buffer, 3, res.Buffer.Length - 3);
                foreach (var block in text.Split(";;", StringSplitOptions.RemoveEmptyEntries))
                {
                    var tokens = block.Split(';', StringSplitOptions.None);
                    var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    for (int i = 0; i + 1 < tokens.Length; i += 2)
                        map[tokens[i]] = tokens[i + 1];

                    if (!map.TryGetValue("ServerName", out var host) || string.IsNullOrWhiteSpace(host))
                        continue;

                    map.TryGetValue("InstanceName", out var inst);
                    int port = 1433;
                    if (map.TryGetValue("tcp", out var tcp) && int.TryParse(tcp, out int p))
                        port = p;

                    onFound(new DiscoveredLanServer
                    {
                        HostName = host,
                        IpAddress = res.RemoteEndPoint.Address.ToString(),
                        SqlInstance = string.Equals(inst, "MSSQLSERVER", StringComparison.OrdinalIgnoreCase) ? string.Empty : (inst ?? string.Empty),
                        SqlPort = port,
                        DatabaseName = "gstock",
                        AuthHint = "Sql",
                        Source = "SQL Browser"
                    });
                }
            }
        }
        catch { }
    }

    private static List<IPEndPoint> GetBroadcastTargets(int port)
    {
        var seen = new HashSet<string>();
        var list = new List<IPEndPoint>
        {
            new(IPAddress.Broadcast, port),
            new(IPAddress.Loopback, port)
        };
        seen.Add(IPAddress.Broadcast.ToString());
        seen.Add(IPAddress.Loopback.ToString());

        try
        {
            foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus != OperationalStatus.Up ||
                    ni.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                    continue;

                foreach (var ua in ni.GetIPProperties().UnicastAddresses)
                {
                    if (ua.Address.AddressFamily != AddressFamily.InterNetwork || ua.IPv4Mask == null)
                        continue;

                    var ip = ua.Address.GetAddressBytes();
                    var mask = ua.IPv4Mask.GetAddressBytes();
                    var bcast = new byte[4];
                    for (int i = 0; i < 4; i++)
                        bcast[i] = (byte)(ip[i] | ~mask[i]);

                    var addr = new IPAddress(bcast);
                    if (seen.Add(addr.ToString()))
                        list.Add(new IPEndPoint(addr, port));
                }
            }
        }
        catch { }

        return list;
    }
}
