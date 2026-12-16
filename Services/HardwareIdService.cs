using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;

namespace GStockSW4.Services;

/// <summary>
/// Generates a stable hardware fingerprint ("XXXX-XXXX-XXXX-XXXX") bound to the Windows installation and system drive.
/// </summary>
public static class HardwareIdService
{
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool GetVolumeInformationW(
        string lpRootPathName,
        StringBuilder? lpVolumeNameBuffer,
        int nVolumeNameSize,
        out uint lpVolumeSerialNumber,
        out uint lpMaximumComponentLength,
        out uint lpFileSystemFlags,
        StringBuilder? lpFileSystemNameBuffer,
        int nFileSystemNameSize);

    public static string GetMachineId()
    {
        var guid = ReadMachineGuid();
        var volSerial = ReadSystemDriveSerial();
        var raw = $"{guid}|{volSerial}";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        var hex = Convert.ToHexString(hash)[..16];
        return $"{hex[..4]}-{hex[4..8]}-{hex[8..12]}-{hex[12..16]}";
    }

    private static string ReadMachineGuid()
    {
        try
        {
            using var key = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64)
                .OpenSubKey(@"SOFTWARE\Microsoft\Cryptography");
            var val = key?.GetValue("MachineGuid")?.ToString();
            if (!string.IsNullOrWhiteSpace(val)) return val.Trim().ToUpperInvariant();
        }
        catch { }

        return Environment.MachineName.ToUpperInvariant();
    }

    private static string ReadSystemDriveSerial()
    {
        try
        {
            var root = Path.GetPathRoot(Environment.SystemDirectory) ?? "C:\\";
            if (GetVolumeInformationW(root, null, 0, out var serial, out _, out _, null, 0))
            {
                return serial.ToString("X8");
            }
        }
        catch { }

        return "00000000";
    }
}
