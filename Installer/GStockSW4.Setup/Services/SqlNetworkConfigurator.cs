using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.Win32;

namespace GStockSW4.Setup.Services;

public sealed record LanSqlConfigureResult(bool Success, bool RequiresElevation, string Message);

/// <summary>
/// Provisions the [gstock] SQL Server database from bundled SQL scripts on new Server installs
/// and configures SQL Server TCP/IP (1433), SQL Browser (1434), Mixed Mode SQL Auth, and Windows Firewall.
/// </summary>
public static class SqlNetworkConfigurator
{
    private static readonly Regex GoBatchRegex = new(
        @"^\s*GO\s*(?:--.*)?$",
        RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static async Task EnsureDatabaseReadyAsync(
        string serverAddress,
        string sqlScriptsDir,
        IProgress<(int pct, string msg)> progress,
        CancellationToken ct = default)
    {
        progress.Report((52, "Vérification de la base de données [gstock]..."));

        var masterConnStr = new SqlConnectionStringBuilder
        {
            DataSource = serverAddress,
            InitialCatalog = "master",
            IntegratedSecurity = true,
            TrustServerCertificate = true,
            Encrypt = SqlConnectionEncryptOption.Optional,
            ConnectTimeout = 10
        }.ConnectionString;

        bool dbExists;
        await using (var masterConn = new SqlConnection(masterConnStr))
        {
            await masterConn.OpenAsync(ct);
            await using var checkCmd = masterConn.CreateCommand();
            checkCmd.CommandText = "SELECT CASE WHEN DB_ID(N'gstock') IS NULL THEN 0 ELSE 1 END;";
            dbExists = Convert.ToInt32(await checkCmd.ExecuteScalarAsync(ct)) == 1;

            if (!dbExists)
            {
                progress.Report((56, "Création de la base de données [gstock]..."));
                await using var createCmd = masterConn.CreateCommand();
                createCmd.CommandText = "CREATE DATABASE [gstock];";
                await createCmd.ExecuteNonQueryAsync(ct);
            }
        }

        if (dbExists)
        {
            progress.Report((68, "Base de données [gstock] existante conservée intacte."));
            return;
        }

        var gstockConnStr = new SqlConnectionStringBuilder
        {
            DataSource = serverAddress,
            InitialCatalog = "gstock",
            IntegratedSecurity = true,
            TrustServerCertificate = true,
            Encrypt = SqlConnectionEncryptOption.Optional,
            MultipleActiveResultSets = true,
            ConnectTimeout = 15
        }.ConnectionString;

        // Order matches GStock schema dependencies
        var orderedScripts = new[]
        {
            ("gstock.sql", 60, false),
            ("gstockalter.sql", 64, false),
            ("gstockdbalter.sql", 66, true),
            ("gstockviews.sql", 70, false),
            ("gstockinsert.sql", 74, false)
        };

        foreach (var (fileName, pct, runOnMaster) in orderedScripts)
        {
            var scriptPath = Path.Combine(sqlScriptsDir, fileName);
            if (!File.Exists(scriptPath))
                continue;

            progress.Report((pct, $"Exécution du script SQL : {fileName}..."));
            var sqlText = await File.ReadAllTextAsync(scriptPath, Encoding.UTF8, ct);
            await using var conn = new SqlConnection(runOnMaster ? masterConnStr : gstockConnStr);
            await conn.OpenAsync(ct);

            foreach (var rawBatch in GoBatchRegex.Split(sqlText))
            {
                var batch = StripUseStatement(rawBatch).Trim();
                if (string.IsNullOrWhiteSpace(batch))
                    continue;

                try
                {
                    await using var cmd = conn.CreateCommand();
                    cmd.CommandTimeout = 60;
                    cmd.CommandText = batch;
                    await cmd.ExecuteNonQueryAsync(ct);
                }
                catch when (runOnMaster)
                {
                    // Collation or database option alterations can be skipped safely if already aligned
                }
            }
        }
    }

    public static async Task<LanSqlConfigureResult> ConfigureLanAccessAsync(
        string serverAddress,
        string sqlUser,
        string sqlPassword,
        IProgress<(int pct, string msg)> progress,
        CancellationToken ct = default)
    {
        if (!EnvironmentDetector.IsRunningAsAdministrator())
        {
            return new LanSqlConfigureResult(
                false,
                true,
                "Les droits Administrateur sont requis pour activer TCP/IP 1433, le pare-feu et le compte SQL réseau.");
        }

        progress.Report((78, "Activation du protocole TCP/IP (port 1433) et Mode Mixte SQL Server..."));

        var instances = EnvironmentDetector.DetectLocalSqlInstances();
        var targetInst = SelectMatchingLocalInstance(serverAddress, instances);

        if (targetInst != null)
        {
            ConfigureSqlRegistryTcpAndMixedMode(targetInst.InstanceName);

            progress.Report((82, "Démarrage du service SQL Server Browser et redémarrage SQL..."));
            RunProcess("sc.exe", "config SQLBrowser start= auto");
            RunProcess("sc.exe", "start SQLBrowser");

            // Restart SQL Server service so Mixed Mode & TCP/IP port 1433 take effect immediately
            RunProcess("net", $"stop \"{targetInst.ServiceName}\" /y");
            RunProcess("net", $"start \"{targetInst.ServiceName}\"");
            await WaitForSqlReadyAsync(serverAddress, ct);
        }

        if (!string.IsNullOrWhiteSpace(sqlUser) && !string.IsNullOrWhiteSpace(sqlPassword))
        {
            progress.Report((86, $"Configuration du compte SQL réseau ({sqlUser})..."));
            await EnsureNetworkSqlLoginAsync(serverAddress, sqlUser, sqlPassword, ct);
        }

        progress.Report((89, "Ouverture des ports Pare-feu Windows (TCP 1433, UDP 1434, UDP 45890)..."));
        EnsureFirewallRule("GStockSW4 SQL TCP 1433", "TCP", 1433);
        EnsureFirewallRule("GStockSW4 SQL Browser UDP 1434", "UDP", 1434);
        EnsureFirewallRule("GStockSW4 LAN Discovery UDP 45890", "UDP", LanServerScanner.DefaultDiscoveryPort);

        return new LanSqlConfigureResult(true, false, "Partage réseau LAN SQL Server activé.");
    }

    public static List<string> DetectInstancesWithGstockDatabase(IEnumerable<Models.LocalSqlInstanceInfo> instances)
    {
        var found = new List<string>();
        foreach (var inst in instances)
        {
            if (!inst.IsRunning) continue;
            try
            {
                var connStr = new SqlConnectionStringBuilder
                {
                    DataSource = inst.ConnectionTarget,
                    InitialCatalog = "master",
                    IntegratedSecurity = true,
                    TrustServerCertificate = true,
                    Encrypt = SqlConnectionEncryptOption.Optional,
                    ConnectTimeout = 2
                }.ConnectionString;

                using var conn = new SqlConnection(connStr);
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT CASE WHEN DB_ID(N'gstock') IS NULL THEN 0 ELSE 1 END;";
                if (Convert.ToInt32(cmd.ExecuteScalar()) == 1)
                    found.Add(inst.ConnectionTarget);
            }
            catch { }
        }
        return found;
    }

    public static async Task<(bool Dropped, string Message)> DropDatabaseIfExistsAsync(
        string serverAddress,
        string databaseName = "gstock",
        CancellationToken ct = default)
    {
        try
        {
            var masterConnStr = new SqlConnectionStringBuilder
            {
                DataSource = string.IsNullOrWhiteSpace(serverAddress) ? @".\SQLEXPRESS" : serverAddress.Trim(),
                InitialCatalog = "master",
                IntegratedSecurity = true,
                TrustServerCertificate = true,
                Encrypt = SqlConnectionEncryptOption.Optional,
                ConnectTimeout = 8
            }.ConnectionString;

            await using var conn = new SqlConnection(masterConnStr);
            await conn.OpenAsync(ct);

            var dbEscaped = databaseName.Replace("]", "]]");
            var dbLit = databaseName.Replace("'", "''");
            await using var checkCmd = conn.CreateCommand();
            checkCmd.CommandText = $"SELECT CASE WHEN DB_ID(N'{dbLit}') IS NULL THEN 0 ELSE 1 END;";
            bool exists = Convert.ToInt32(await checkCmd.ExecuteScalarAsync(ct)) == 1;
            if (!exists)
                return (false, $"Base [{databaseName}] introuvable sur {serverAddress}.");

            await using var dropCmd = conn.CreateCommand();
            dropCmd.CommandTimeout = 30;
            dropCmd.CommandText = $@"
ALTER DATABASE [{dbEscaped}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
DROP DATABASE [{dbEscaped}];
IF SUSER_ID(N'gstock_lan') IS NOT NULL DROP LOGIN [gstock_lan];";
            await dropCmd.ExecuteNonQueryAsync(ct);

            return (true, $"Base de données [{databaseName}] supprimée de {serverAddress}.");
        }
        catch (Exception ex)
        {
            return (false, $"Impossible de supprimer [{databaseName}] : {ex.Message}");
        }
    }

    private static async Task EnsureNetworkSqlLoginAsync(
        string serverAddress,
        string sqlUser,
        string sqlPassword,
        CancellationToken ct)
    {
        var masterConnStr = new SqlConnectionStringBuilder
        {
            DataSource = serverAddress,
            InitialCatalog = "master",
            IntegratedSecurity = true,
            TrustServerCertificate = true,
            Encrypt = SqlConnectionEncryptOption.Optional,
            ConnectTimeout = 12
        }.ConnectionString;

        var escapedUser = sqlUser.Replace("]", "]]");
        var escapedPwd = sqlPassword.Replace("'", "''");

        await using var conn = new SqlConnection(masterConnStr);
        await conn.OpenAsync(ct);

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = $@"
IF SUSER_ID(N'{sqlUser.Replace("'", "''")}') IS NULL
    CREATE LOGIN [{escapedUser}] WITH PASSWORD = N'{escapedPwd}', CHECK_POLICY = OFF;
ELSE
    ALTER LOGIN [{escapedUser}] WITH PASSWORD = N'{escapedPwd}', CHECK_POLICY = OFF;

IF DB_ID(N'gstock') IS NOT NULL
BEGIN
    EXEC(N'USE [gstock]; IF USER_ID(N''{sqlUser.Replace("'", "''")}'') IS NULL CREATE USER [{escapedUser}] FOR LOGIN [{escapedUser}]; ALTER ROLE [db_owner] ADD MEMBER [{escapedUser}];');
END";
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task WaitForSqlReadyAsync(string serverAddress, CancellationToken ct)
    {
        var connStr = new SqlConnectionStringBuilder
        {
            DataSource = serverAddress,
            InitialCatalog = "master",
            IntegratedSecurity = true,
            TrustServerCertificate = true,
            Encrypt = SqlConnectionEncryptOption.Optional,
            ConnectTimeout = 3
        }.ConnectionString;

        for (int attempt = 0; attempt < 15; attempt++)
        {
            try
            {
                await using var conn = new SqlConnection(connStr);
                await conn.OpenAsync(ct);
                return;
            }
            catch
            {
                await Task.Delay(700, ct);
            }
        }
    }

    private static void ConfigureSqlRegistryTcpAndMixedMode(string instanceName)
    {
        try
        {
            using var instMap = Registry.LocalMachine.OpenSubKey(
                @"SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL");
            var internalId = instMap?.GetValue(instanceName) as string;
            if (string.IsNullOrWhiteSpace(internalId))
                return;

            var mssqlRoot = $@"SOFTWARE\Microsoft\Microsoft SQL Server\{internalId}\MSSQLServer";
            using (var mssqlKey = Registry.LocalMachine.OpenSubKey(mssqlRoot, writable: true))
            {
                // 2 = Mixed Mode (SQL Server and Windows Authentication)
                mssqlKey?.SetValue("LoginMode", 2, RegistryValueKind.DWord);
            }

            using (var tcpKey = Registry.LocalMachine.OpenSubKey(
                $@"{mssqlRoot}\SuperSocketNetLib\Tcp", writable: true))
            {
                tcpKey?.SetValue("Enabled", 1, RegistryValueKind.DWord);
            }

            using (var ipAllKey = Registry.LocalMachine.OpenSubKey(
                $@"{mssqlRoot}\SuperSocketNetLib\Tcp\IPAll", writable: true))
            {
                if (ipAllKey != null)
                {
                    ipAllKey.SetValue("TcpDynamicPorts", string.Empty, RegistryValueKind.String);
                    ipAllKey.SetValue("TcpPort", "1433", RegistryValueKind.String);
                }
            }
        }
        catch
        {
            // Continue gracefully if SQL registry layout differs
        }
    }

    private static void EnsureFirewallRule(string ruleName, string protocol, int port)
    {
        RunProcess("netsh", $"advfirewall firewall delete rule name=\"{ruleName}\"");
        RunProcess("netsh", $"advfirewall firewall add rule name=\"{ruleName}\" dir=in action=allow protocol={protocol} localport={port} profile=any");
    }

    private static void RunProcess(string fileName, string args)
    {
        try
        {
            var psi = new ProcessStartInfo(fileName, args)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var p = Process.Start(psi);
            p?.WaitForExit(15000);
        }
        catch { }
    }

    private static GStockSW4.Setup.Models.LocalSqlInstanceInfo? SelectMatchingLocalInstance(
        string serverAddress,
        List<GStockSW4.Setup.Models.LocalSqlInstanceInfo> instances)
    {
        if (instances.Count == 0) return null;
        var idx = serverAddress.IndexOf('\\');
        if (idx >= 0 && idx + 1 < serverAddress.Length)
        {
            var instName = serverAddress[(idx + 1)..].Split(',')[0].Trim();
            var match = instances.FirstOrDefault(i =>
                string.Equals(i.InstanceName, instName, StringComparison.OrdinalIgnoreCase));
            if (match != null) return match;
        }
        return instances[0];
    }

    private static string StripUseStatement(string sql)
    {
        var lines = sql.Split(["\r\n", "\n"], StringSplitOptions.None);
        var sb = new StringBuilder();
        foreach (var line in lines)
        {
            if (Regex.IsMatch(line, @"^\s*USE\s+\[?gstock\]?\s*;?\s*$", RegexOptions.IgnoreCase))
                continue;
            sb.AppendLine(line);
        }
        return sb.ToString();
    }

    public static async Task<(bool Ok, string Message)> TestConnectionAsync(
        string serverAddress,
        string database,
        bool useSqlAuth,
        string sqlUser,
        string sqlPassword,
        CancellationToken ct = default)
    {
        try
        {
            var b = new SqlConnectionStringBuilder
            {
                DataSource = serverAddress,
                InitialCatalog = string.IsNullOrWhiteSpace(database) ? "gstock" : database.Trim(),
                TrustServerCertificate = true,
                Encrypt = SqlConnectionEncryptOption.Optional,
                ConnectTimeout = 6
            };

            if (useSqlAuth && !string.IsNullOrWhiteSpace(sqlUser))
            {
                b.IntegratedSecurity = false;
                b.UserID = sqlUser.Trim();
                b.Password = sqlPassword;
            }
            else
            {
                b.IntegratedSecurity = true;
            }

            await using var conn = new SqlConnection(b.ConnectionString);
            await conn.OpenAsync(ct);
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT 1";
            await cmd.ExecuteScalarAsync(ct);
            return (true, $"Connexion réussie à {serverAddress}");
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }
}
