using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using GStockSW4.Setup.Models;
using Microsoft.Win32;

namespace GStockSW4.Setup.Services;

/// <summary>
/// Persists GStockSW4 network configuration (with DPAPI-encrypted password),
/// creates Desktop & Start Menu shortcuts using gstock.ico, and manages Uninstall registration.
/// </summary>
public static class ShortcutAndRegistryService
{
    public static void SaveNetworkConfiguration(InstallOptions opts)
    {
        var encrypted = string.IsNullOrEmpty(opts.SqlPassword)
            ? string.Empty
            : ProtectSecret(opts.SqlPassword);

        var configObj = new
        {
            Role = opts.Mode == SetupInstallMode.Client ? 1 : 0,
            ServerName = string.IsNullOrWhiteSpace(opts.ServerAddress) ? @".\SQLEXPRESS" : opts.ServerAddress.Trim(),
            DatabaseName = string.IsNullOrWhiteSpace(opts.DatabaseName) ? "gstock" : opts.DatabaseName.Trim(),
            UseSqlAuth = opts.UseSqlAuth,
            SqlUser = opts.SqlUser?.Trim() ?? string.Empty,
            EncryptedSqlPassword = encrypted,
            DiscoveryPort = LanServerScanner.DefaultDiscoveryPort,
            ConnectTimeoutSeconds = 8
        };

        var json = JsonSerializer.Serialize(configObj, new JsonSerializerOptions { WriteIndented = true });

        var appDataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GStockSW4");
        Directory.CreateDirectory(appDataDir);
        File.WriteAllText(Path.Combine(appDataDir, "network.json"), json, Encoding.UTF8);
        File.WriteAllText(Path.Combine(appDataDir, "server.cfg"), configObj.ServerName, Encoding.UTF8);

        if (EnvironmentDetector.IsRunningAsAdministrator())
        {
            try
            {
                var progDataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "GStockSW4");
                Directory.CreateDirectory(progDataDir);
                File.WriteAllText(Path.Combine(progDataDir, "network.json"), json, Encoding.UTF8);
            }
            catch { }
        }
    }

    public static void CreateShortcutsAndRegister(InstallOptions opts)
    {
        var exePath = Path.Combine(opts.InstallDir, "GStockSW4.exe");
        var iconPath = Path.Combine(opts.InstallDir, "Assets", "gstock.ico");
        if (!File.Exists(iconPath))
            iconPath = exePath;

        if (opts.CreateDesktopShortcut)
        {
            var desktopLnk = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                "GStockSW4.lnk");
            CreateWindowsShortcut(desktopLnk, exePath, opts.InstallDir, iconPath, "GStockSW4 — Gestion Commerciale & Stock");
        }

        if (opts.CreateStartMenuShortcut)
        {
            var startDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Programs),
                "GStockSW4");
            Directory.CreateDirectory(startDir);
            CreateWindowsShortcut(
                Path.Combine(startDir, "GStockSW4.lnk"),
                exePath,
                opts.InstallDir,
                iconPath,
                "GStockSW4 — Gestion Commerciale & Stock");

            var setupCopy = Path.Combine(opts.InstallDir, "GStockSW4_Setup.exe");
            if (File.Exists(setupCopy))
            {
                CreateWindowsShortcut(
                    Path.Combine(startDir, "Configuration Réseau & Mise à jour GStockSW4.lnk"),
                    setupCopy,
                    opts.InstallDir,
                    iconPath,
                    "Configurer ou mettre à jour GStockSW4");
            }
        }

        // Write Registry state for Update / Repair & Windows Apps & Features Uninstall
        using (var appKey = Registry.CurrentUser.CreateSubKey(@"Software\GStockSW4"))
        {
            appKey.SetValue("InstallPath", opts.InstallDir);
            appKey.SetValue("Version", "4.0.0");
            appKey.SetValue("Role", opts.Mode == SetupInstallMode.Client ? "Client" : "Server");
            appKey.SetValue("ServerName", opts.ServerAddress);
        }

        var uninstallerExe = Path.Combine(opts.InstallDir, "GStockSW4_Setup.exe");
        using (var uninstKey = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\GStockSW4"))
        {
            uninstKey.SetValue("DisplayName", "GStockSW4 — Gestion Commerciale & Stock");
            uninstKey.SetValue("DisplayVersion", "4.0.0");
            uninstKey.SetValue("Publisher", "codded");
            uninstKey.SetValue("InstallLocation", opts.InstallDir);
            uninstKey.SetValue("DisplayIcon", iconPath);
            uninstKey.SetValue("UninstallString", $"\"{uninstallerExe}\" --uninstall");
            uninstKey.SetValue("NoModify", 0, RegistryValueKind.DWord);
            uninstKey.SetValue("NoRepair", 0, RegistryValueKind.DWord);
        }
    }

    public static void RemoveShortcutsAndRegistry()
    {
        try
        {
            var desktopLnk = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                "GStockSW4.lnk");
            if (File.Exists(desktopLnk)) File.Delete(desktopLnk);
        }
        catch { }

        try
        {
            var startDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Programs),
                "GStockSW4");
            if (Directory.Exists(startDir)) Directory.Delete(startDir, recursive: true);
        }
        catch { }

        try { Registry.CurrentUser.DeleteSubKeyTree(@"Software\GStockSW4", throwOnMissingSubKey: false); } catch { }
        try { Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\GStockSW4", throwOnMissingSubKey: false); } catch { }
        try { Registry.LocalMachine.DeleteSubKeyTree(@"Software\GStockSW4", throwOnMissingSubKey: false); } catch { }
        try { Registry.LocalMachine.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\GStockSW4", throwOnMissingSubKey: false); } catch { }
    }

    public static void RemoveAllLocalDataAndFirewall()
    {
        var dirs = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GStockSW4"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "GStockSW4")
        };

        foreach (var dir in dirs)
        {
            try
            {
                if (Directory.Exists(dir))
                    Directory.Delete(dir, recursive: true);
            }
            catch { }
        }

        if (EnvironmentDetector.IsRunningAsAdministrator())
        {
            foreach (var ruleName in new[] { "GStockSW4 SQL TCP 1433", "GStockSW4 SQL Browser UDP 1434", "GStockSW4 LAN Discovery UDP 45890" })
            {
                try
                {
                    using var p = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = "netsh.exe",
                        Arguments = $"advfirewall firewall delete rule name=\"{ruleName}\"",
                        UseShellExecute = false,
                        CreateNoWindow = true
                    });
                    p?.WaitForExit(3000);
                }
                catch { }
            }
        }
    }

    private static void CreateWindowsShortcut(
        string shortcutPath,
        string targetPath,
        string workingDir,
        string iconPath,
        string description)
    {
        try
        {
            var shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) return;
            dynamic? shell = Activator.CreateInstance(shellType);
            if (shell == null) return;
            dynamic shortcut = shell.CreateShortcut(shortcutPath);
            shortcut.TargetPath = targetPath;
            shortcut.WorkingDirectory = workingDir;
            shortcut.IconLocation = $"{iconPath},0";
            shortcut.Description = description;
            shortcut.Save();
            Marshal.FinalReleaseComObject(shortcut);
            Marshal.FinalReleaseComObject(shell);
        }
        catch
        {
            // Ignore COM shortcut failure in restricted environments
        }
    }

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

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr LocalFree(IntPtr hMem);

    private static string ProtectSecret(string plainText)
    {
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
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
                return string.Empty;
            }

            var result = new byte[outBlob.cbData];
            Marshal.Copy(outBlob.pbData, result, 0, outBlob.cbData);
            return Convert.ToBase64String(result);
        }
        finally
        {
            if (inBlob.pbData != IntPtr.Zero) Marshal.FreeHGlobal(inBlob.pbData);
            if (outBlob.pbData != IntPtr.Zero) LocalFree(outBlob.pbData);
        }
    }
}
