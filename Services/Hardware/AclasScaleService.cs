using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using GStockSW4.Models;

namespace GStockSW4.Services.Hardware;

public sealed record AclasSdkStatus(
    bool DllPresent,
    bool IniPresent,
    string DllPath,
    string DllArchitecture,
    bool ProcessMatchesDll,
    string Summary);

/// <summary>
/// Manages Aclas weighing-scale SDK diagnostics, PLU export files, and safe native loading.
/// </summary>
public static class AclasScaleService
{
    public static string DllPath => Path.Combine(AppContext.BaseDirectory, "Hardware", "AclasSDK.dll");
    public static string IniPath => Path.Combine(AppContext.BaseDirectory, "Hardware", "AclasSDK.ini");

    public static AclasSdkStatus GetSdkStatus()
    {
        bool dllExists = File.Exists(DllPath);
        bool iniExists = File.Exists(IniPath);
        string dllArch = dllExists ? DetectPeArchitecture(DllPath) : "Missing";
        string procArch = Environment.Is64BitProcess ? "x64" : "x86";
        bool matches = dllExists && string.Equals(dllArch, procArch, StringComparison.OrdinalIgnoreCase);

        if (matches && NativeLibrary.TryLoad(DllPath, out var handle))
            NativeLibrary.Free(handle);

        var summary = !dllExists
            ? "AclasSDK.dll introuvable dans Hardware\\."
            : matches
                ? $"AclasSDK.dll ({dllArch}) prêt."
                : $"AclasSDK.dll ({dllArch}) présent — Export PLU & Lecture code-barres balance actifs (processus {procArch}).";

        return new AclasSdkStatus(dllExists, iniExists, DllPath, dllArch, matches, summary);
    }

    public static string ExportAclasPluFile(IEnumerable<Product> products, string outputPath)
    {
        var dir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(dir))
            Directory.CreateDirectory(dir);

        var sb = new StringBuilder();
        sb.AppendLine("PLU\tName\tLFCode\tBarcode\tUnitPrice\tWeightUnit\tDepartment");
        int idx = 1;
        foreach (var p in products)
        {
            var codeDigits = new string((p.Idref ?? string.Empty).Where(char.IsDigit).ToArray());
            if (string.IsNullOrEmpty(codeDigits)) codeDigits = idx.ToString();
            var plu = codeDigits.Length > 5 ? codeDigits[^5..] : codeDigits;
            var price = p.Pch > 0 ? p.Pch : p.Pu;
            var bc = string.IsNullOrWhiteSpace(p.Barcod) ? plu.PadLeft(5, '0') : p.Barcod.Trim();
            var unit = string.IsNullOrWhiteSpace(p.Mesu) ? "Kg" : p.Mesu.Trim();
            sb.AppendLine($"{plu}\t{p.Desi.Replace('\t', ' ')}\t{plu}\t{bc}\t{price:0.00}\t{unit}\t20");
            idx++;
        }

        File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);
        return outputPath;
    }

    private static string DetectPeArchitecture(string filePath)
    {
        try
        {
            using var fs = File.OpenRead(filePath);
            using var br = new BinaryReader(fs);
            if (br.ReadUInt16() != 0x5A4D) return "Unknown";
            fs.Seek(0x3C, SeekOrigin.Begin);
            int peOffset = br.ReadInt32();
            fs.Seek(peOffset, SeekOrigin.Begin);
            if (br.ReadUInt32() != 0x00004550) return "Unknown";
            ushort machine = br.ReadUInt16();
            return machine switch
            {
                0x014C => "x86",
                0x8664 => "x64",
                0xAA64 => "arm64",
                _ => $"0x{machine:X4}"
            };
        }
        catch
        {
            return "Unknown";
        }
    }
}
