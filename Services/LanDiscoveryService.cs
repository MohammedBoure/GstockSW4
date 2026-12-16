using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace GStockSW4.Services;

/// <summary>
/// Metadata advertised or discovered for a GStock SQL Server node on the local network.
/// </summary>
public sealed class DiscoveredServerInfo
{
    public string HostName { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string SqlInstance { get; set; } = "SQLEXPRESS";
    public int SqlPort { get; set; } = 1433;
    public string DatabaseName { get; set; } = "gstock";
    public string AuthHint { get; set; } = "Sql";
    public string SqlUserHint { get; set; } = string.Empty;
    public string Source { get; set; } = "GStock Beacon";

    public string SuggestedServerAddress
    {
        get
        {
            var host = !string.IsNullOrWhiteSpace(IpAddress) ? IpAddress : HostName;
            if (SqlPort > 0)
                return $"{host},{SqlPort}";
            return string.IsNullOrWhiteSpace(SqlInstance) ? host : $@"{host}\{SqlInstance}";
        }
    }

    public string DisplayLabel =>
        $"{HostName} ({IpAddress}) — {(string.IsNullOrWhiteSpace(SqlInstance) ? "MSSQL" : SqlInstance)} [{Source}]";
}

/// <summary>
/// Handles LAN server discovery via UDP beacon (for active GStock Server instances)
/// and SQL Server Browser (UDP 1434) probing for automatic client configuration.
/// </summary>
public sealed class LanDiscoveryService : IDisposable
{
    public const string ProbeToken = "GSTOCK_DISCOVER_V1";

    public static LanDiscoveryService Instance { get; } = new();

    private readonly object _sync = new();
    private CancellationTokenSource? _beaconCts;
    private Task? _beaconTask;

    public bool IsBeaconRunning { get; private set; }

    public void StartServerBeacon(NetworkConfig config)
    {
        StopServerBeacon();

        var snapshot = config.Clone();
        var cts = new CancellationTokenSource();
        lock (_sync)
        {
            _beaconCts = cts;
            IsBeaconRunning = true;
            _beaconTask = Task.Run(() => RunBeaconLoopAsync(snapshot, cts.Token), cts.Token);
        }
    }

    public void StopServerBeacon()
    {
        lock (_sync)
        {
            IsBeaconRunning = false;
            try { _beaconCts?.Cancel(); } catch { }
            try { _beaconCts?.Dispose(); } catch { }
            _beaconCts = null;
            _beaconTask = null;
        }
    }

    private async Task RunBeaconLoopAsync(NetworkConfig cfg, CancellationToken ct)
    {
        try
        {
            using var udp = new UdpClient(AddressFamily.InterNetwork);
            udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            udp.EnableBroadcast = true;
            udp.Client.Bind(new IPEndPoint(IPAddress.Any, cfg.DiscoveryPort));

            while (!ct.IsCancellationRequested)
            {
                var received = await udp.ReceiveAsync(ct);
                var msg = Encoding.UTF8.GetString(received.Buffer).Trim();
                if (!string.Equals(msg, ProbeToken, StringComparison.Ordinal))
                    continue;

                var info = BuildLocalAdvertisedInfo(cfg, received.RemoteEndPoint.Address);
                var replyBytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(info));
                await udp.SendAsync(replyBytes, received.RemoteEndPoint, ct);
            }
        }
        catch (OperationCanceledException)
        {
            // Expected on shutdown
        }
        catch
        {
            // Do not crash UI if UDP port is already bound by another instance or blocked
        }
        finally
        {
            IsBeaconRunning = false;
        }
    }

    public static DiscoveredServerInfo BuildLocalAdvertisedInfo(NetworkConfig cfg, IPAddress? requester = null)
    {
        var ip = GetBestLanIpv4(requester);
        var instance = ExtractInstanceName(cfg.ServerName);
        return new DiscoveredServerInfo
        {
            HostName = Environment.MachineName,
            IpAddress = ip,
            SqlInstance = instance,
            SqlPort = ExtractPortOrDefault(cfg.ServerName, 1433),
            DatabaseName = cfg.DatabaseName,
            AuthHint = cfg.UseSqlAuth ? "Sql" : "Windows",
            SqlUserHint = cfg.UseSqlAuth ? cfg.SqlUser : string.Empty,
            Source = "GStock Beacon"
        };
    }

    public static async Task<List<DiscoveredServerInfo>> DiscoverServersAsync(
        int discoveryPort = DatabaseSettings.DefaultDiscoveryPort,
        int timeoutMs = 1800,
        CancellationToken ct = default)
    {
        var results = new List<DiscoveredServerInfo>();
        var lockObj = new object();

        var beaconTask = ProbeGStockBeaconsAsync(discoveryPort, timeoutMs, info =>
        {
            lock (lockObj) results.Add(info);
        }, ct);

        var sqlBrowserTask = ProbeSqlBrowserAsync(timeoutMs, info =>
        {
            lock (lockObj) results.Add(info);
        }, ct);

        await Task.WhenAll(beaconTask, sqlBrowserTask);

        // Deduplicate, prioritizing active GStock Beacon results over generic SQL Browser hits
        var deduped = new Dictionary<string, DiscoveredServerInfo>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in results.OrderBy(r => r.Source == "GStock Beacon" ? 0 : 1))
        {
            var key = $"{item.HostName}|{item.SqlInstance}";
            deduped.TryAdd(key, item);
        }

        return deduped.Values
            .OrderBy(r => r.Source == "GStock Beacon" ? 0 : 1)
            .ThenBy(r => r.HostName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static async Task ProbeGStockBeaconsAsync(
        int port,
        int timeoutMs,
        Action<DiscoveredServerInfo> onFound,
        CancellationToken ct)
    {
        try
        {
            using var client = new UdpClient(AddressFamily.InterNetwork);
            client.EnableBroadcast = true;
            client.Client.ReceiveTimeout = timeoutMs;

            var payload = Encoding.UTF8.GetBytes(ProbeToken);
            var targets = GetBroadcastEndpoints(port);
            foreach (var ep in targets)
            {
                try { await client.SendAsync(payload, ep, ct); } catch { }
            }

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(timeoutMs);

            while (!timeoutCts.IsCancellationRequested)
            {
                var recv = await client.ReceiveAsync(timeoutCts.Token);
                var json = Encoding.UTF8.GetString(recv.Buffer);
                var info = JsonSerializer.Deserialize<DiscoveredServerInfo>(json);
                if (info != null)
                {
                    if (string.IsNullOrWhiteSpace(info.IpAddress))
                        info.IpAddress = recv.RemoteEndPoint.Address.ToString();
                    onFound(info);
                }
            }
        }
        catch
        {
            // Timeout or socket unreachable ends the scan cleanly
        }
    }

    private static async Task ProbeSqlBrowserAsync(
        int timeoutMs,
        Action<DiscoveredServerInfo> onFound,
        CancellationToken ct)
    {
        try
        {
            using var client = new UdpClient(AddressFamily.InterNetwork);
            client.EnableBroadcast = true;

            var packet = new byte[] { 0x02 }; // CLNT_BCAST_EX
            foreach (var ep in GetBroadcastEndpoints(1434))
            {
                try { await client.SendAsync(packet, ep, ct); } catch { }
            }

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(timeoutMs);

            while (!timeoutCts.IsCancellationRequested)
            {
                var recv = await client.ReceiveAsync(timeoutCts.Token);
                if (recv.Buffer.Length <= 3) continue;

                var text = Encoding.ASCII.GetString(recv.Buffer, 3, recv.Buffer.Length - 3);
                foreach (var parsed in ParseSqlBrowserResponse(text, recv.RemoteEndPoint.Address.ToString()))
                {
                    onFound(parsed);
                }
            }
        }
        catch
        {
            // Expected at end of timeout
        }
    }

    public static IEnumerable<DiscoveredServerInfo> ParseSqlBrowserResponse(string raw, string remoteIp)
    {
        var blocks = raw.Split(";;", StringSplitOptions.RemoveEmptyEntries);
        foreach (var block in blocks)
        {
            var tokens = block.Split(';', StringSplitOptions.None);
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i + 1 < tokens.Length; i += 2)
            {
                map[tokens[i]] = tokens[i + 1];
            }

            if (!map.TryGetValue("ServerName", out var serverName) || string.IsNullOrWhiteSpace(serverName))
                continue;

            map.TryGetValue("InstanceName", out var inst);
            int port = 1433;
            if (map.TryGetValue("tcp", out var tcpStr) && int.TryParse(tcpStr, out var parsedPort))
                port = parsedPort;

            yield return new DiscoveredServerInfo
            {
                HostName = serverName,
                IpAddress = remoteIp,
                SqlInstance = string.Equals(inst, "MSSQLSERVER", StringComparison.OrdinalIgnoreCase) ? string.Empty : (inst ?? string.Empty),
                SqlPort = port,
                DatabaseName = "gstock",
                AuthHint = "Sql",
                Source = "SQL Browser"
            };
        }
    }

    private static List<IPEndPoint> GetBroadcastEndpoints(int port)
    {
        var endpoints = new HashSet<string>();
        var list = new List<IPEndPoint>
        {
            new(IPAddress.Broadcast, port),
            new(IPAddress.Loopback, port)
        };
        endpoints.Add(IPAddress.Broadcast.ToString());
        endpoints.Add(IPAddress.Loopback.ToString());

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

                    var ipBytes = ua.Address.GetAddressBytes();
                    var maskBytes = ua.IPv4Mask.GetAddressBytes();
                    var bcastBytes = new byte[4];
                    for (int i = 0; i < 4; i++)
                        bcastBytes[i] = (byte)(ipBytes[i] | ~maskBytes[i]);

                    var bcast = new IPAddress(bcastBytes);
                    if (endpoints.Add(bcast.ToString()))
                        list.Add(new IPEndPoint(bcast, port));
                }
            }
        }
        catch
        {
            // Ignore interface enumeration issues
        }

        return list;
    }

    private static string GetBestLanIpv4(IPAddress? requester)
    {
        if (requester != null && IPAddress.IsLoopback(requester))
            return "127.0.0.1";

        try
        {
            foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus != OperationalStatus.Up ||
                    ni.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                    continue;

                foreach (var ua in ni.GetIPProperties().UnicastAddresses)
                {
                    if (ua.Address.AddressFamily == AddressFamily.InterNetwork)
                        return ua.Address.ToString();
                }
            }
        }
        catch { }

        return "127.0.0.1";
    }

    private static string ExtractInstanceName(string serverName)
    {
        var idx = serverName.IndexOf('\\');
        return idx >= 0 && idx + 1 < serverName.Length
            ? serverName[(idx + 1)..].Split(',')[0].Trim()
            : "SQLEXPRESS";
    }

    private static int ExtractPortOrDefault(string serverName, int fallback)
    {
        var idx = serverName.IndexOf(',');
        if (idx >= 0 && int.TryParse(serverName[(idx + 1)..].Trim(), out int port) && port > 0)
            return port;
        return fallback;
    }

    public void Dispose() => StopServerBeacon();
}
