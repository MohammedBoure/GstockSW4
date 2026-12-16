using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace GStockSW4.Services;

public enum NetworkRole
{
    Server = 0,
    Client = 1
}

/// <summary>
/// Persisted SQL Server & LAN network configuration for GStockSW4.
/// Passwords are never persisted in plaintext; they use Windows DPAPI (LocalMachine scope).
/// </summary>
public sealed class NetworkConfig
{
    public NetworkRole Role { get; set; } = NetworkRole.Server;
    public string ServerName { get; set; } = DatabaseSettings.DefaultServerName;
    public string DatabaseName { get; set; } = "gstock";
    public bool UseSqlAuth { get; set; }
    public string SqlUser { get; set; } = string.Empty;
    public string EncryptedSqlPassword { get; set; } = string.Empty;
    public int DiscoveryPort { get; set; } = 45890;
    public int ConnectTimeoutSeconds { get; set; } = 8;

    public string GetSqlPassword() => DatabaseSettings.UnprotectSecret(EncryptedSqlPassword);

    public void SetSqlPassword(string? plainText)
    {
        EncryptedSqlPassword = string.IsNullOrEmpty(plainText)
            ? string.Empty
            : DatabaseSettings.ProtectSecret(plainText);
    }

    public NetworkConfig Clone() => new()
    {
        Role = Role,
        ServerName = ServerName,
        DatabaseName = DatabaseName,
        UseSqlAuth = UseSqlAuth,
        SqlUser = SqlUser,
        EncryptedSqlPassword = EncryptedSqlPassword,
        DiscoveryPort = DiscoveryPort,
        ConnectTimeoutSeconds = ConnectTimeoutSeconds
    };
}

/// <summary>
/// SQL Server connection configuration supporting LAN network mode, environment overrides,
/// DPAPI-protected credentials, and backwards compatibility with server.cfg.
/// </summary>
public static class DatabaseSettings
{
    public const string DefaultServerName = @".\SQLEXPRESS";
    public const int DefaultDiscoveryPort = 45890;

    public const string DefaultConnectionString =
        @"Server=.\SQLEXPRESS;Database=gstock;Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static string UserConfigDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "GStockSW4");

    public static string MachineConfigDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
        "GStockSW4");

    public static string ServerConfigFile => Path.Combine(UserConfigDirectory, "server.cfg");
    public static string NetworkConfigFile => Path.Combine(UserConfigDirectory, "network.json");
    public static string MachineNetworkConfigFile => Path.Combine(MachineConfigDirectory, "network.json");

    public static NetworkConfig LoadConfig(string? overridePath = null)
    {
        if (!string.IsNullOrWhiteSpace(overridePath))
        {
            var custom = TryReadNetworkJson(overridePath);
            if (custom != null)
                return NormalizeConfig(custom);
            return new NetworkConfig();
        }

        // Prefer per-user network.json, then machine-wide ProgramData\GStockSW4\network.json (written by Installer),
        // then legacy server.cfg, then defaults.
        var userCfg = TryReadNetworkJson(NetworkConfigFile);
        if (userCfg != null)
            return NormalizeConfig(userCfg);

        var machineCfg = TryReadNetworkJson(MachineNetworkConfigFile);
        if (machineCfg != null)
            return NormalizeConfig(machineCfg);

        var legacyServer = TryReadLegacyServerCfg();
        return new NetworkConfig
        {
            ServerName = string.IsNullOrWhiteSpace(legacyServer) ? DefaultServerName : legacyServer,
            Role = IsLocalServerName(legacyServer) ? NetworkRole.Server : NetworkRole.Client
        };
    }

    public static void SaveConfig(NetworkConfig config, string? overridePath = null, bool writeMachineCopy = false)
    {
        var normalized = NormalizeConfig(config);
        var json = JsonSerializer.Serialize(normalized, JsonOptions);

        if (!string.IsNullOrWhiteSpace(overridePath))
        {
            var dir = Path.GetDirectoryName(overridePath);
            if (!string.IsNullOrWhiteSpace(dir))
                Directory.CreateDirectory(dir);
            File.WriteAllText(overridePath, json, Encoding.UTF8);
            return;
        }

        Directory.CreateDirectory(UserConfigDirectory);
        File.WriteAllText(NetworkConfigFile, json, Encoding.UTF8);
        File.WriteAllText(ServerConfigFile, normalized.ServerName, Encoding.UTF8);

        if (writeMachineCopy)
        {
            try
            {
                Directory.CreateDirectory(MachineConfigDirectory);
                File.WriteAllText(MachineNetworkConfigFile, json, Encoding.UTF8);
            }
            catch
            {
                // Ignore ProgramData permission restrictions when running non-elevated
            }
        }
    }

    public static string BuildConnectionString(NetworkConfig config)
    {
        var cfg = NormalizeConfig(config);
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = cfg.ServerName,
            InitialCatalog = cfg.DatabaseName,
            TrustServerCertificate = true,
            Encrypt = SqlConnectionEncryptOption.Optional,
            MultipleActiveResultSets = true,
            Pooling = true,
            ConnectTimeout = Math.Clamp(cfg.ConnectTimeoutSeconds, 3, 30),
            ConnectRetryCount = 3,
            ConnectRetryInterval = 2,
            ApplicationName = "GStockSW4"
        };

        if (cfg.UseSqlAuth && !string.IsNullOrWhiteSpace(cfg.SqlUser))
        {
            builder.IntegratedSecurity = false;
            builder.UserID = cfg.SqlUser.Trim();
            builder.Password = cfg.GetSqlPassword();
        }
        else
        {
            builder.IntegratedSecurity = true;
        }

        return builder.ConnectionString;
    }

    public static string BuildConnectionString(string serverName)
    {
        var cfg = LoadConfig();
        cfg.ServerName = string.IsNullOrWhiteSpace(serverName) ? DefaultServerName : serverName.Trim();
        return BuildConnectionString(cfg);
    }

    public static string GetSavedServerName() => LoadConfig().ServerName;

    public static void SaveServerName(string serverName)
    {
        var cfg = LoadConfig();
        cfg.ServerName = string.IsNullOrWhiteSpace(serverName) ? DefaultServerName : serverName.Trim();
        if (!IsLocalServerName(cfg.ServerName))
            cfg.Role = NetworkRole.Client;
        SaveConfig(cfg);
    }

    public static string GetConnectionString(string? serverOverride = null)
    {
        if (!string.IsNullOrWhiteSpace(serverOverride))
            return BuildConnectionString(serverOverride);

        var env = Environment.GetEnvironmentVariable("GSTOCK_CONNECTION_STRING");
        if (!string.IsNullOrWhiteSpace(env))
            return env;

        return BuildConnectionString(LoadConfig());
    }

    public static bool IsLocalServerName(string? serverName)
    {
        if (string.IsNullOrWhiteSpace(serverName))
            return true;

        var s = serverName.Trim();
        return s.StartsWith(@".\", StringComparison.OrdinalIgnoreCase)
            || s.Equals(".", StringComparison.OrdinalIgnoreCase)
            || s.StartsWith("localhost", StringComparison.OrdinalIgnoreCase)
            || s.StartsWith("127.0.0.1", StringComparison.OrdinalIgnoreCase)
            || s.StartsWith("(local)", StringComparison.OrdinalIgnoreCase)
            || s.StartsWith(Environment.MachineName, StringComparison.OrdinalIgnoreCase);
    }

    public static string ProtectSecret(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            return string.Empty;

        var inputBytes = Encoding.UTF8.GetBytes(plainText);
        var protectedBytes = DpapiHelper.Protect(inputBytes);
        return Convert.ToBase64String(protectedBytes);
    }

    public static string UnprotectSecret(string? encryptedBase64)
    {
        if (string.IsNullOrWhiteSpace(encryptedBase64))
            return string.Empty;

        try
        {
            var cipherBytes = Convert.FromBase64String(encryptedBase64);
            var plainBytes = DpapiHelper.Unprotect(cipherBytes);
            return Encoding.UTF8.GetString(plainBytes);
        }
        catch
        {
            return string.Empty;
        }
    }

    private static NetworkConfig NormalizeConfig(NetworkConfig cfg) => new()
    {
        Role = cfg.Role,
        ServerName = string.IsNullOrWhiteSpace(cfg.ServerName) ? DefaultServerName : cfg.ServerName.Trim(),
        DatabaseName = string.IsNullOrWhiteSpace(cfg.DatabaseName) ? "gstock" : cfg.DatabaseName.Trim(),
        UseSqlAuth = cfg.UseSqlAuth,
        SqlUser = cfg.SqlUser?.Trim() ?? string.Empty,
        EncryptedSqlPassword = cfg.EncryptedSqlPassword ?? string.Empty,
        DiscoveryPort = cfg.DiscoveryPort is > 1024 and <= 65535 ? cfg.DiscoveryPort : DefaultDiscoveryPort,
        ConnectTimeoutSeconds = Math.Clamp(cfg.ConnectTimeoutSeconds <= 0 ? 8 : cfg.ConnectTimeoutSeconds, 3, 30)
    };

    private static NetworkConfig? TryReadNetworkJson(string path)
    {
        try
        {
            if (!File.Exists(path))
                return null;
            var json = File.ReadAllText(path, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(json))
                return null;
            return JsonSerializer.Deserialize<NetworkConfig>(json, JsonOptions);
        }
        catch
        {
            return null;
        }
    }

    private static string? TryReadLegacyServerCfg()
    {
        try
        {
            if (File.Exists(ServerConfigFile))
            {
                var content = File.ReadAllText(ServerConfigFile, Encoding.UTF8).Trim();
                if (!string.IsNullOrWhiteSpace(content))
                    return content;
            }
        }
        catch
        {
            // Ignore IO errors
        }
        return null;
    }

    private static class DpapiHelper
    {
        private const uint CryptProtectUiForbidden = 0x01;
        private const uint CryptProtectLocalMachine = 0x04;

        [StructLayout(LayoutKind.Sequential)]
        private struct DataBlob
        {
            public int cbData;
            public IntPtr pbData;
        }

        [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CryptProtectData(
            ref DataBlob pDataIn,
            string? szDataDescr,
            IntPtr pOptionalEntropy,
            IntPtr pvReserved,
            IntPtr pPromptStruct,
            uint dwFlags,
            ref DataBlob pDataOut);

        [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CryptUnprotectData(
            ref DataBlob pDataIn,
            IntPtr ppszDataDescr,
            IntPtr pOptionalEntropy,
            IntPtr pvReserved,
            IntPtr pPromptStruct,
            uint dwFlags,
            ref DataBlob pDataOut);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr LocalFree(IntPtr hMem);

        public static byte[] Protect(byte[] plainBytes)
        {
            var inBlob = new DataBlob();
            var outBlob = new DataBlob();
            try
            {
                inBlob.cbData = plainBytes.Length;
                inBlob.pbData = Marshal.AllocHGlobal(plainBytes.Length);
                Marshal.Copy(plainBytes, 0, inBlob.pbData, plainBytes.Length);

                if (!CryptProtectData(
                        ref inBlob,
                        "GStockSW4",
                        IntPtr.Zero,
                        IntPtr.Zero,
                        IntPtr.Zero,
                        CryptProtectUiForbidden | CryptProtectLocalMachine,
                        ref outBlob))
                {
                    throw new InvalidOperationException($"DPAPI Protect failed: {Marshal.GetLastWin32Error()}");
                }

                var result = new byte[outBlob.cbData];
                Marshal.Copy(outBlob.pbData, result, 0, outBlob.cbData);
                return result;
            }
            finally
            {
                if (inBlob.pbData != IntPtr.Zero) Marshal.FreeHGlobal(inBlob.pbData);
                if (outBlob.pbData != IntPtr.Zero) LocalFree(outBlob.pbData);
            }
        }

        public static byte[] Unprotect(byte[] cipherBytes)
        {
            var inBlob = new DataBlob();
            var outBlob = new DataBlob();
            try
            {
                inBlob.cbData = cipherBytes.Length;
                inBlob.pbData = Marshal.AllocHGlobal(cipherBytes.Length);
                Marshal.Copy(cipherBytes, 0, inBlob.pbData, cipherBytes.Length);

                if (!CryptUnprotectData(
                        ref inBlob,
                        IntPtr.Zero,
                        IntPtr.Zero,
                        IntPtr.Zero,
                        IntPtr.Zero,
                        CryptProtectUiForbidden,
                        ref outBlob))
                {
                    throw new InvalidOperationException($"DPAPI Unprotect failed: {Marshal.GetLastWin32Error()}");
                }

                var result = new byte[outBlob.cbData];
                Marshal.Copy(outBlob.pbData, result, 0, outBlob.cbData);
                return result;
            }
            finally
            {
                if (inBlob.pbData != IntPtr.Zero) Marshal.FreeHGlobal(inBlob.pbData);
                if (outBlob.pbData != IntPtr.Zero) LocalFree(outBlob.pbData);
            }
        }
    }
}
