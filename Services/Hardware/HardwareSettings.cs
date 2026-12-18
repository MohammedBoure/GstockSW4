using System.IO;
using System.Text;
using System.Text.Json;

namespace GStockSW4.Services.Hardware;

/// <summary>
/// Persisted POS printer, barcode label printer, cash drawer, weighing scale, and VFD pole display settings.
/// </summary>
public sealed class HardwareSettings
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static string SettingsFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "GStockSW4",
        "hardware.json");

    public string DocumentPrinterName { get; set; } = string.Empty;
    public int PosTerminalNumber { get; set; } = 1;
    public string PosPrinterName { get; set; } = string.Empty;
    public int PosPaperWidthMm { get; set; } = 80;
    public bool PosAutoPrintOnSale { get; set; }
    public bool PosUseRawEscPos { get; set; }

    public string BarcodePrinterName { get; set; } = string.Empty;
    public string BarcodeDefaultSymbology { get; set; } = "Auto";

    public bool CashDrawerEnabled { get; set; } = true;
    public bool CashDrawerAutoOpenOnPosSale { get; set; }
    public string CashDrawerPrinterName { get; set; } = string.Empty;

    public string ScaleMode { get; set; } = "BarcodeOnly";
    public string ScaleIpAddress { get; set; } = "192.168.1.87";
    public string ScaleComPort { get; set; } = "COM1";
    public int ScaleBaudRate { get; set; } = 9600;
    public string ScaleWeightPrefixes { get; set; } = "20,21";
    public string ScalePricePrefixes { get; set; } = "22,23";

    public bool PoleDisplayEnabled { get; set; }
    public string PoleDisplayComPort { get; set; } = "COM2";

    public static HardwareSettings Load(string? overridePath = null)
    {
        var path = string.IsNullOrWhiteSpace(overridePath) ? SettingsFilePath : overridePath;
        try
        {
            if (File.Exists(path))
            {
                var json = File.ReadAllText(path, Encoding.UTF8);
                if (!string.IsNullOrWhiteSpace(json))
                {
                    var loaded = JsonSerializer.Deserialize<HardwareSettings>(json, JsonOptions);
                    if (loaded != null) return Normalize(loaded);
                }
            }
        }
        catch { }
        return new HardwareSettings();
    }

    private static int? _cachedTerminalNumber;

    public static short CurrentTerminalNumber
    {
        get
        {
            if (_cachedTerminalNumber is >= 1 and <= 99)
                return (short)_cachedTerminalNumber.Value;
            var loaded = Load().PosTerminalNumber;
            _cachedTerminalNumber = loaded;
            return (short)loaded;
        }
    }

    public static void Save(HardwareSettings settings, string? overridePath = null)
    {
        var path = string.IsNullOrWhiteSpace(overridePath) ? SettingsFilePath : overridePath;
        var normalized = Normalize(settings);
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(dir))
            Directory.CreateDirectory(dir);
        File.WriteAllText(path, JsonSerializer.Serialize(normalized, JsonOptions), Encoding.UTF8);
        if (string.IsNullOrWhiteSpace(overridePath))
            _cachedTerminalNumber = normalized.PosTerminalNumber;
    }

    private static HardwareSettings Normalize(HardwareSettings s)
    {
        s.PosTerminalNumber = Math.Clamp(s.PosTerminalNumber, 1, 99);
        s.PosPaperWidthMm = s.PosPaperWidthMm == 58 ? 58 : 80;
        s.ScaleBaudRate = s.ScaleBaudRate > 0 ? s.ScaleBaudRate : 9600;
        s.ScaleWeightPrefixes = string.IsNullOrWhiteSpace(s.ScaleWeightPrefixes) ? "20,21" : s.ScaleWeightPrefixes.Trim();
        s.ScalePricePrefixes = string.IsNullOrWhiteSpace(s.ScalePricePrefixes) ? "22,23" : s.ScalePricePrefixes.Trim();
        return s;
    }
}
