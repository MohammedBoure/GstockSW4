namespace GStockSW4.Services.Hardware;

public sealed record ScaleBarcodeResult(
    string RawBarcode,
    string Prefix,
    string PluPadded5,
    string PluTrimmed,
    bool IsPriceEncoded,
    double? WeightKg,
    decimal? EncodedPrice);

/// <summary>
/// Parses standard 13-digit EAN-13 weighing-scale barcodes (prefixes 20..29):
/// Format: [PP][IIIII][VVVVV][C]
///   PP    = 2-digit prefix (weight vs price)
///   IIIII = 5-digit PLU / product reference
///   VVVVV = 5-digit weight (grams => /1000 kg) or total price (centimes => /100 DA)
///   C     = EAN-13 check digit
/// </summary>
public static class ScaleBarcodeParser
{
    public static bool TryParse(string? barcode, HardwareSettings? settings, out ScaleBarcodeResult result)
    {
        result = null!;
        var clean = (barcode ?? string.Empty).Trim();
        if (clean.Length != 13 || !clean.All(char.IsDigit))
            return false;

        if (!BarcodeRenderer.IsValidEan13(clean))
            return false;

        var prefix = clean[..2];
        if (!int.TryParse(prefix, out int pfxNum) || pfxNum < 20 || pfxNum > 29)
            return false;

        var cfg = settings ?? HardwareSettings.Load();
        var pricePrefixes = SplitPrefixes(cfg.ScalePricePrefixes);
        bool isPrice = pricePrefixes.Contains(prefix, StringComparer.OrdinalIgnoreCase)
            || (!SplitPrefixes(cfg.ScaleWeightPrefixes).Contains(prefix, StringComparer.OrdinalIgnoreCase) && pfxNum >= 22);

        var plu5 = clean.Substring(2, 5);
        var pluTrimmed = plu5.TrimStart('0');
        if (string.IsNullOrEmpty(pluTrimmed)) pluTrimmed = "0";

        if (!int.TryParse(clean.Substring(7, 5), out int rawVal))
            return false;

        double? weightKg = isPrice ? null : Math.Round(rawVal / 1000.0, 3);
        decimal? price = isPrice ? Math.Round(rawVal / 100m, 2) : null;

        result = new ScaleBarcodeResult(clean, prefix, plu5, pluTrimmed, isPrice, weightKg, price);
        return true;
    }

    private static string[] SplitPrefixes(string csv) =>
        (csv ?? string.Empty)
            .Split([',', ';', ' '], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
