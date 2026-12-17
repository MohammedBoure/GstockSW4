using System.Drawing.Printing;
using System.Runtime.InteropServices;
using System.Text;
using GStockSW4.Models;

namespace GStockSW4.Services.Hardware;

/// <summary>
/// Direct Win32 RAW printer spooler (winspool.drv) for ESC/POS thermal receipts and RJ11 cash drawer kick pulses.
/// </summary>
public static class RawPrinterService
{
    public static IReadOnlyList<string> GetInstalledPrinters()
    {
        var list = new List<string>();
        try
        {
            foreach (string p in PrinterSettings.InstalledPrinters)
                list.Add(p);
        }
        catch { }
        return list;
    }

    public static string? ResolvePrinterName(string? preferred)
    {
        if (!string.IsNullOrWhiteSpace(preferred))
            return preferred.Trim();
        try
        {
            var ps = new PrinterSettings();
            return string.IsNullOrWhiteSpace(ps.PrinterName) ? null : ps.PrinterName;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Standard ESC/POS cash drawer pulse (Pin 2: ESC p 0 25 250).
    /// </summary>
    public static byte[] BuildCashDrawerPulseBytes() => [0x1B, 0x70, 0x00, 0x19, 0xFA];

    public static (bool Ok, string Message) OpenCashDrawer(string? printerName = null)
    {
        var target = ResolvePrinterName(printerName);
        if (string.IsNullOrWhiteSpace(target))
            return (false, "Aucune imprimante configurée pour le tiroir-caisse.");

        return SendRawBytes(target, BuildCashDrawerPulseBytes(), "GStockSW4 Cash Drawer");
    }

    public static byte[] BuildEscPosReceiptBytes(
        PosDocument doc,
        IReadOnlyList<PosLine> lines,
        CompanyInfo? company,
        int paperWidthMm = 80,
        bool openDrawer = false)
    {
        int cols = paperWidthMm == 58 ? 32 : 42;
        var sb = new List<byte>();

        // ESC @ Initialize
        sb.AddRange([0x1B, 0x40]);
        if (openDrawer)
            sb.AddRange(BuildCashDrawerPulseBytes());

        void WriteLine(string text)
        {
            sb.AddRange(Encoding.UTF8.GetBytes(text + "\n"));
        }

        // Center + Bold header
        sb.AddRange([0x1B, 0x61, 0x01, 0x1B, 0x45, 0x01]);
        WriteLine(string.IsNullOrWhiteSpace(company?.Nom) ? "GSTOCK COMPTOIR" : company.Nom.Trim());
        sb.AddRange([0x1B, 0x45, 0x00]);
        if (!string.IsNullOrWhiteSpace(company?.Tel))
            WriteLine($"Tel: {company.Tel.Trim()}");
        WriteLine($"Bon N° {doc.Ref}  {doc.DateF:dd/MM/yyyy} {doc.Tim}");

        // Left align
        sb.AddRange([0x1B, 0x61, 0x00]);
        WriteLine(new string('-', cols));
        WriteLine($"Client: {doc.Raison}");
        WriteLine(new string('-', cols));

        foreach (var l in lines)
        {
            var qtyPrice = $"{l.Qv:0.##}x{l.Pv:0.00}";
            var tot = $"{l.Mont:0.00}";
            var nameMax = Math.Max(8, cols - tot.Length - 1);
            var title = l.Nomp.Length > nameMax ? l.Nomp[..nameMax] : l.Nomp;
            WriteLine($"{title.PadRight(cols - tot.Length)}{tot}");
            WriteLine($"  {qtyPrice}");
        }

        WriteLine(new string('-', cols));
        sb.AddRange([0x1B, 0x45, 0x01]);
        WriteLine($"TOTAL  : {doc.Mont:0.00} DA");
        sb.AddRange([0x1B, 0x45, 0x00]);
        if (doc.Rms > 0) WriteLine($"Remise : {doc.Rms:0.00} DA");
        WriteLine($"Verse  : {doc.Vers:0.00} DA");
        WriteLine($"Reste  : {doc.Rest:0.00} DA");
        WriteLine(new string('-', cols));

        sb.AddRange([0x1B, 0x61, 0x01]);
        WriteLine("Merci de votre visite !");
        sb.AddRange([0x0A, 0x0A, 0x0A]);
        // GS V 66 0 (partial cut)
        sb.AddRange([0x1D, 0x56, 0x42, 0x00]);
        return sb.ToArray();
    }

    public static (bool Ok, string Message) SendRawBytes(string printerName, byte[] bytes, string documentName = "GStockSW4 RAW")
    {
        if (bytes.Length == 0)
            return (false, "Aucune donnée à envoyer.");

        IntPtr hPrinter = IntPtr.Zero;
        IntPtr unmanagedBytes = IntPtr.Zero;
        try
        {
            if (!OpenPrinter(printerName, out hPrinter, IntPtr.Zero))
                return (false, $"Impossible d'ouvrir l'imprimante '{printerName}' (Code {Marshal.GetLastWin32Error()}).");

            var docInfo = new DocInfoA
            {
                pDocName = documentName,
                pDataType = "RAW"
            };

            if (!StartDocPrinter(hPrinter, 1, docInfo))
                return (false, $"StartDocPrinter échoué (Code {Marshal.GetLastWin32Error()}).");

            try
            {
                if (!StartPagePrinter(hPrinter))
                    return (false, $"StartPagePrinter échoué (Code {Marshal.GetLastWin32Error()}).");

                try
                {
                    unmanagedBytes = Marshal.AllocCoTaskMem(bytes.Length);
                    Marshal.Copy(bytes, 0, unmanagedBytes, bytes.Length);
                    if (!WritePrinter(hPrinter, unmanagedBytes, bytes.Length, out int written) || written != bytes.Length)
                        return (false, $"WritePrinter incomplet ({written}/{bytes.Length}).");
                }
                finally
                {
                    EndPagePrinter(hPrinter);
                }
            }
            finally
            {
                EndDocPrinter(hPrinter);
            }

            return (true, $"Envoyé vers '{printerName}' ({bytes.Length} octets).");
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
        finally
        {
            if (unmanagedBytes != IntPtr.Zero) Marshal.FreeCoTaskMem(unmanagedBytes);
            if (hPrinter != IntPtr.Zero) ClosePrinter(hPrinter);
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    private sealed class DocInfoA
    {
        [MarshalAs(UnmanagedType.LPStr)] public string? pDocName;
        [MarshalAs(UnmanagedType.LPStr)] public string? pOutputFile;
        [MarshalAs(UnmanagedType.LPStr)] public string? pDataType;
    }

    [DllImport("winspool.drv", EntryPoint = "OpenPrinterA", SetLastError = true, CharSet = CharSet.Ansi)]
    private static extern bool OpenPrinter(string szPrinter, out IntPtr hPrinter, IntPtr pd);

    [DllImport("winspool.drv", EntryPoint = "ClosePrinter", SetLastError = true)]
    private static extern bool ClosePrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", EntryPoint = "StartDocPrinterA", SetLastError = true, CharSet = CharSet.Ansi)]
    private static extern bool StartDocPrinter(IntPtr hPrinter, int level, [In] DocInfoA di);

    [DllImport("winspool.drv", EntryPoint = "EndDocPrinter", SetLastError = true)]
    private static extern bool EndDocPrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", EntryPoint = "StartPagePrinter", SetLastError = true)]
    private static extern bool StartPagePrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", EntryPoint = "EndPagePrinter", SetLastError = true)]
    private static extern bool EndPagePrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", EntryPoint = "WritePrinter", SetLastError = true)]
    private static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, int dwCount, out int dwWritten);
}
