using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using GStockSW4.Setup.Models;
using Microsoft.Win32;

namespace GStockSW4.Setup.Services;

/// <summary>
/// Detects existing GStockSW4 installations, saved network settings, local SQL Server instances,
/// and elevation privileges without hardcoding paths or machine assumptions.
/// </summary>
public static class EnvironmentDetector
{
    public static string DefaultInstallDir => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Programs",
        "GStockSW4");

    public static bool IsRunningAsAdministrator()
    {
        try
        {
            using var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }
        catch
        {
            return false;
        }
    }

    public static ExistingInstallationInfo DetectExistingInstall()
    {
        var info = new ExistingInstallationInfo();
        string? detectedDir = null;
        string detectedVersion = "4.0.0";

        // 1. Check Registry HKCU & HKLM
        foreach (var root in new[] { Registry.CurrentUser, Registry.LocalMachine })
        {
            try
            {
                using var key = root.OpenSubKey(@"Software\GStockSW4");
                if (key != null)
                {
                    var p = key.GetValue("InstallPath") as string;
                    if (!string.IsNullOrWhiteSpace(p) && File.Exists(Path.Combine(p, "GStockSW4.exe")))
                    {
                        detectedDir = p;
                        detectedVersion = key.GetValue("Version") as string ?? detectedVersion;
                        break;
                    }
                }
            }
            catch { }
        }

        // 2. Fallback check standard install directories
        if (detectedDir == null)
        {
            var candidates = new[]
            {
                DefaultInstallDir,
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "GStockSW4"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "GStockSW4")
            };

            foreach (var c in candidates)
            {
                if (File.Exists(Path.Combine(c, "GStockSW4.exe")) &&
                    !File.Exists(Path.Combine(c, "GStockSW4.csproj")))
                {
                    detectedDir = c;
                    break;
                }
            }
        }

        if (detectedDir != null)
        {
            info.IsInstalled = true;
            info.InstallPath = detectedDir;
            info.InstalledVersion = detectedVersion;
        }

        // 3. Load existing network.json / server.cfg
        TryPopulateSavedNetwork(info);
        return info;
    }

    private static void TryPopulateSavedNetwork(ExistingInstallationInfo info)
    {
        var paths = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GStockSW4", "network.json"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "GStockSW4", "network.json")
        };

        foreach (var p in paths)
        {
            try
            {
                if (!File.Exists(p)) continue;
                using var doc = JsonDocument.Parse(File.ReadAllText(p, Encoding.UTF8));
                var root = doc.RootElement;
                if (root.TryGetProperty("Role", out var roleProp))
                {
                    info.CurrentRole = roleProp.ValueKind == JsonValueKind.Number
                        ? (roleProp.GetInt32() == 1 ? "Client" : "Server")
                        : (roleProp.GetString() ?? "Server");
                }
                if (root.TryGetProperty("ServerName", out var srvProp) && !string.IsNullOrWhiteSpace(srvProp.GetString()))
                    info.CurrentServer = srvProp.GetString()!;
                if (root.TryGetProperty("UseSqlAuth", out var authProp))
                    info.CurrentUseSqlAuth = authProp.GetBoolean();
                if (root.TryGetProperty("SqlUser", out var usrProp))
                    info.CurrentSqlUser = usrProp.GetString() ?? string.Empty;
                return;
            }
            catch { }
        }

        var legacyPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "GStockSW4",
            "server.cfg");
        if (File.Exists(legacyPath))
        {
            var srv = File.ReadAllText(legacyPath).Trim();
            if (!string.IsNullOrWhiteSpace(srv))
                info.CurrentServer = srv;
        }
    }

    public static List<LocalSqlInstanceInfo> DetectLocalSqlInstances()
    {
        var list = new List<LocalSqlInstanceInfo>();
        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(
                @"SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL");
            if (key != null)
            {
                foreach (var instName in key.GetValueNames())
                {
                    var svcName = string.Equals(instName, "MSSQLSERVER", StringComparison.OrdinalIgnoreCase)
                        ? "MSSQLSERVER"
                        : $"MSSQL${instName}";
                    var target = string.Equals(instName, "MSSQLSERVER", StringComparison.OrdinalIgnoreCase)
                        ? "."
                        : $@".\{instName}";
                    list.Add(new LocalSqlInstanceInfo
                    {
                        InstanceName = instName,
                        ServiceName = svcName,
                        ConnectionTarget = target,
                        IsRunning = IsWindowsServiceRunning(svcName)
                    });
                }
            }
        }
        catch { }

        return list
            .OrderByDescending(i => string.Equals(i.InstanceName, "SQLEXPRESS", StringComparison.OrdinalIgnoreCase))
            .ThenByDescending(i => i.IsRunning)
            .ToList();
    }

    public static bool IsWindowsServiceRunning(string serviceName)
    {
        try
        {
            var psi = new ProcessStartInfo("sc.exe", $"query \"{serviceName}\"")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var proc = Process.Start(psi);
            if (proc == null) return false;
            var output = proc.StandardOutput.ReadToEnd();
            proc.WaitForExit(3000);
            return output.Contains("RUNNING", StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    public static string GetPrimaryLanIpv4()
    {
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
}
