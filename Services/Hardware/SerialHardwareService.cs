using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace GStockSW4.Services.Hardware;

/// <summary>
/// Dependency-free RS-232 / USB-Serial helper for VFD customer pole displays and serial weighing scales.
/// </summary>
public static class SerialHardwareService
{
    public static IReadOnlyList<string> ListComPorts()
    {
        var ports = new List<string>();
        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DEVICEMAP\SERIALCOMM");
            if (key != null)
            {
                foreach (var name in key.GetValueNames())
                {
                    if (key.GetValue(name) is string port && !string.IsNullOrWhiteSpace(port))
                        ports.Add(port.Trim());
                }
            }
        }
        catch { }
        return ports.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(p => p).ToList();
    }

    public static (bool Ok, string Message) SendToPoleDisplay(string comPort, string line1, string line2)
    {
        if (string.IsNullOrWhiteSpace(comPort))
            return (false, "Port COM non configuré.");

        try
        {
            var l1 = (line1 ?? string.Empty).PadRight(20)[..20];
            var l2 = (line2 ?? string.Empty).PadRight(20)[..20];
            var bytes = new List<byte> { 0x0C }; // Form feed (clear display)
            bytes.AddRange(Encoding.ASCII.GetBytes(l1));
            bytes.AddRange(Encoding.ASCII.GetBytes(l2));

            using var fs = new FileStream($@"\\.\{comPort.Trim()}", FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
            fs.Write(bytes.ToArray(), 0, bytes.Count);
            fs.Flush();
            return (true, $"Affiché sur {comPort}");
        }
        catch (Exception ex)
        {
            return (false, $"Port {comPort}: {ex.Message}");
        }
    }

    public static (bool Ok, double WeightKg, string Message) ReadWeightFromSerialScale(string comPort)
    {
        if (string.IsNullOrWhiteSpace(comPort))
            return (false, 0, "Port COM balance non configuré.");

        try
        {
            using var fs = new FileStream($@"\\.\{comPort.Trim()}", FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
            fs.ReadTimeout = 1200;
            var buf = new byte[128];
            int read = fs.Read(buf, 0, buf.Length);
            var text = Encoding.ASCII.GetString(buf, 0, Math.Max(0, read));
            var m = Regex.Match(text, @"(\d+(?:[.,]\d+)?)");
            if (m.Success && double.TryParse(m.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double kg))
                return (true, kg, $"{kg:0.000} kg");
            return (false, 0, "Aucune lecture poids valide reçue.");
        }
        catch (Exception ex)
        {
            return (false, 0, $"Balance {comPort}: {ex.Message}");
        }
    }
}
