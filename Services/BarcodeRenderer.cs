using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;

namespace GStockSW4.Services;

public enum TicketSize
{
    Small4x2,
    Medium5x3,
    Large58x43
}

public enum BarcodeSymbology
{
    Auto,
    Ean13,
    Code128,
    Code39
}

/// <summary>
/// Pure GDI+ EAN-13, Code-128B, and Code-39 barcode encoder and label ticket bitmap generator.
/// </summary>
public static class BarcodeRenderer
{
    private static readonly Dictionary<char, string> Code39Patterns = new()
    {
        ['0'] = "nnnwwnwnn", ['1'] = "wnnwnnnnw", ['2'] = "nnwwnnnnw", ['3'] = "wnwwnnnnn",
        ['4'] = "nnnwwnnnw", ['5'] = "wnnwwnnnn", ['6'] = "nnwwwnnnn", ['7'] = "nnnwnnwnw",
        ['8'] = "wnnwnnwnn", ['9'] = "nnwwnnwnn", ['A'] = "wnnnnwnnw", ['B'] = "nnwnnwnnw",
        ['C'] = "wnwnnwnnn", ['D'] = "nnnnwwnnw", ['E'] = "wnnnwwnnn", ['F'] = "nnwnwwnnn",
        ['G'] = "nnnnnwwnw", ['H'] = "wnnnnwwnn", ['I'] = "nnwnnwwnn", ['J'] = "nnnnwwwnn",
        ['K'] = "wnnnnnnww", ['L'] = "nnwnnnnww", ['M'] = "wnwnnnnwn", ['N'] = "nnnnwnnww",
        ['O'] = "wnnnwnnwn", ['P'] = "nnwnwnnwn", ['Q'] = "nnnnnnwww", ['R'] = "wnnnnnwwn",
        ['S'] = "nnwnnnwwn", ['T'] = "nnnnwnwwn", ['U'] = "wwnnnnnnw", ['V'] = "nwwnnnnnw",
        ['W'] = "wwwnnnnnn", ['X'] = "nwnnwnnnw", ['Y'] = "wwnnwnnnn", ['Z'] = "nwwnwnnnn",
        ['-'] = "nwnnnnwnw", ['.'] = "wwnnnnwnn", [' '] = "nwwnnnwnn", ['$'] = "nwnwnwnnn",
        ['/'] = "nwnwnnnwn", ['+'] = "nwnnnwnwn", ['%'] = "nnnwnwnwn", ['*'] = "nwnnwnwnn"
    };

    private static readonly string[] EanL =
    [
        "0001101", "0011001", "0010011", "0111101", "0100011",
        "0110001", "0101111", "0111011", "0110111", "0001011"
    ];

    private static readonly string[] EanG =
    [
        "0100111", "0110011", "0011011", "0100001", "0011101",
        "0111001", "0000101", "0010001", "0001001", "0010111"
    ];

    private static readonly string[] EanR =
    [
        "1110010", "1100110", "1101100", "1000010", "1011100",
        "1001110", "1010000", "1000100", "1001000", "1110100"
    ];

    private static readonly string[] EanFirstDigitParity =
    [
        "LLLLLL", "LLGLGG", "LLGGLG", "LLGGGL", "LGLLGG",
        "LGGLLG", "LGGGLL", "LGLGLG", "LGLGGL", "LGGLGL"
    ];

    // Standard Code-128 bar/space module widths (codes 0..106)
    private static readonly string[] Code128Patterns =
    [
        "212222","222122","222221","121223","121322","131222","122213","122312","132212","221213",
        "221312","231212","112232","122132","122231","113222","123122","123221","223211","221132",
        "221231","213212","223112","312131","311222","321122","321221","312212","322112","322211",
        "212123","212321","232121","111323","131123","131321","112313","132113","132311","211313",
        "231113","231311","112133","112331","132131","113123","113321","133121","313121","211331",
        "231131","213113","213311","213131","311123","311321","331121","312113","312311","332111",
        "314111","221411","431111","111224","111422","121124","121421","141122","141221","112214",
        "112412","122114","122411","142112","142211","241211","221114","413111","241112","134111",
        "111242","121142","121241","114212","124112","124211","411212","421112","421211","212141",
        "214121","412121","111143","111341","131141","114113","114311","411113","411311","113141",
        "114131","311141","411131","211412","211214","211232","2331112"
    ];

    public static Size GetTicketPixelSize(TicketSize size) => size switch
    {
        TicketSize.Small4x2 => new Size(472, 236),
        TicketSize.Medium5x3 => new Size(590, 354),
        _ => new Size(685, 508)
    };

    public static char ComputeEan13CheckDigit(string digits12)
    {
        if (string.IsNullOrWhiteSpace(digits12) || digits12.Length != 12 || !digits12.All(char.IsDigit))
            throw new ArgumentException("EAN-13 requires exactly 12 digits before check digit.", nameof(digits12));

        int sum = 0;
        for (int i = 0; i < 12; i++)
        {
            int d = digits12[i] - '0';
            sum += (i % 2 == 0) ? d : d * 3;
        }
        int check = (10 - (sum % 10)) % 10;
        return (char)('0' + check);
    }

    public static bool IsValidEan13(string? code)
    {
        if (string.IsNullOrWhiteSpace(code) || code.Length != 13 || !code.All(char.IsDigit))
            return false;
        return ComputeEan13CheckDigit(code[..12]) == code[12];
    }

    public static string GenerateEan13(string? prefix, string? seed = null)
    {
        var pfxDigits = new string((prefix ?? string.Empty).Where(char.IsDigit).ToArray());
        if (string.IsNullOrEmpty(pfxDigits)) pfxDigits = "613";
        if (pfxDigits.Length > 7) pfxDigits = pfxDigits[..7];

        var seedDigits = new string((seed ?? string.Empty).Where(char.IsDigit).ToArray());
        if (string.IsNullOrEmpty(seedDigits))
            seedDigits = DateTime.Now.ToString("HHmmss");

        var bodyLen = 12 - pfxDigits.Length;
        var body = seedDigits.Length >= bodyLen
            ? seedDigits[^bodyLen..]
            : seedDigits.PadLeft(bodyLen, '0');

        var first12 = pfxDigits + body;
        return first12 + ComputeEan13CheckDigit(first12);
    }

    public static BarcodeSymbology ResolveSymbology(string? rawCode, BarcodeSymbology requested)
    {
        var trimmed = (rawCode ?? string.Empty).Trim();
        if (requested == BarcodeSymbology.Ean13)
        {
            if (trimmed.All(char.IsDigit) && (trimmed.Length == 12 || IsValidEan13(trimmed)))
                return BarcodeSymbology.Ean13;
            return BarcodeSymbology.Code128;
        }

        if (requested == BarcodeSymbology.Code128) return BarcodeSymbology.Code128;
        if (requested == BarcodeSymbology.Code39) return BarcodeSymbology.Code39;

        if (trimmed.All(char.IsDigit) && (trimmed.Length == 12 || IsValidEan13(trimmed)))
            return BarcodeSymbology.Ean13;

        if (!string.IsNullOrEmpty(trimmed) && trimmed.All(c => c >= 32 && c <= 126))
            return BarcodeSymbology.Code128;

        return BarcodeSymbology.Code39;
    }

    public static void DrawBarcode(
        Graphics g,
        string? rawCode,
        RectangleF bounds,
        BarcodeSymbology symbology = BarcodeSymbology.Auto,
        bool drawHumanReadable = false)
    {
        var resolved = ResolveSymbology(rawCode, symbology);
        switch (resolved)
        {
            case BarcodeSymbology.Ean13:
                DrawEan13(g, rawCode!, bounds, drawHumanReadable);
                break;
            case BarcodeSymbology.Code128:
                DrawCode128B(g, rawCode, bounds);
                break;
            default:
                DrawCode39(g, rawCode, bounds);
                break;
        }
    }

    public static void DrawEan13(Graphics g, string rawDigits, RectangleF bounds, bool drawDigits = true)
    {
        var clean = (rawDigits ?? string.Empty).Trim();
        if (clean.Length == 12 && clean.All(char.IsDigit))
            clean += ComputeEan13CheckDigit(clean);
        if (!IsValidEan13(clean))
        {
            DrawCode128B(g, rawDigits, bounds);
            return;
        }

        var firstDigit = clean[0] - '0';
        var parity = EanFirstDigitParity[firstDigit];

        var bits = new StringBuilder(95);
        bits.Append("101"); // Start guard
        for (int i = 0; i < 6; i++)
        {
            int d = clean[i + 1] - '0';
            bits.Append(parity[i] == 'L' ? EanL[d] : EanG[d]);
        }
        bits.Append("01010"); // Center guard
        for (int i = 6; i < 12; i++)
        {
            int d = clean[i + 1] - '0';
            bits.Append(EanR[d]);
        }
        bits.Append("101"); // End guard

        var bitStr = bits.ToString();
        float leftMargin = drawDigits ? bounds.Width * 0.08f : 0f;
        float barAreaW = Math.Max(20f, bounds.Width - leftMargin);
        float moduleW = barAreaW / bitStr.Length;
        float digitH = drawDigits ? Math.Min(18f, bounds.Height * 0.22f) : 0f;
        float shortBarH = Math.Max(12f, bounds.Height - digitH);
        float guardBarH = Math.Max(14f, bounds.Height - digitH * 0.45f);

        for (int i = 0; i < bitStr.Length; i++)
        {
            if (bitStr[i] != '1') continue;
            bool isGuard = i < 3 || (i >= 45 && i < 50) || i >= 92;
            float x = bounds.X + leftMargin + i * moduleW;
            g.FillRectangle(Brushes.Black, x, bounds.Y, Math.Max(1f, moduleW), isGuard ? guardBarH : shortBarH);
        }

        if (drawDigits && digitH >= 8f)
        {
            using var digitFont = new Font("Consolas", Math.Clamp(digitH * 0.72f, 7f, 14f), FontStyle.Bold);
            float y = bounds.Y + shortBarH + 1f;
            g.DrawString(clean[..1], digitFont, Brushes.Black, bounds.X, y);
            g.DrawString(clean.Substring(1, 6), digitFont, Brushes.Black, bounds.X + leftMargin + moduleW * 4, y);
            g.DrawString(clean.Substring(7, 6), digitFont, Brushes.Black, bounds.X + leftMargin + moduleW * 50, y);
        }
    }

    public static void DrawCode128B(Graphics g, string? rawCode, RectangleF bounds)
    {
        var clean = new string((rawCode ?? "0000").Trim().Where(c => c >= 32 && c <= 126).ToArray());
        if (string.IsNullOrEmpty(clean)) clean = "0000";

        var codes = new List<int> { 104 }; // Start Code B
        int checksum = 104;
        for (int i = 0; i < clean.Length; i++)
        {
            int val = clean[i] - 32;
            codes.Add(val);
            checksum += val * (i + 1);
        }
        codes.Add(checksum % 103);
        codes.Add(106); // Stop

        int totalModules = codes.Sum(c => Code128Patterns[c].Sum(ch => ch - '0'));
        if (totalModules <= 0 || bounds.Width <= 0 || bounds.Height <= 0) return;

        float unitW = bounds.Width / totalModules;
        float x = bounds.X;
        foreach (var code in codes)
        {
            var pat = Code128Patterns[code];
            for (int i = 0; i < pat.Length; i++)
            {
                float w = (pat[i] - '0') * unitW;
                if (i % 2 == 0)
                    g.FillRectangle(Brushes.Black, x, bounds.Y, Math.Max(1f, w), bounds.Height);
                x += w;
            }
        }
    }

    public static void DrawCode39(Graphics g, string? rawCode, RectangleF bounds)
    {
        var clean = new string((rawCode ?? "0000")
            .Trim()
            .ToUpperInvariant()
            .Select(ch => Code39Patterns.ContainsKey(ch) && ch != '*' ? ch : '-')
            .ToArray());
        if (string.IsNullOrEmpty(clean)) clean = "0000";

        var encoded = $"*{clean}*";
        var totalUnits = 0;
        foreach (var ch in encoded)
        {
            var pat = Code39Patterns[ch];
            foreach (var p in pat) totalUnits += p == 'w' ? 3 : 1;
            totalUnits += 1;
        }

        if (totalUnits <= 0 || bounds.Width <= 0 || bounds.Height <= 0) return;

        var narrowWidth = bounds.Width / totalUnits;
        var wideWidth = narrowWidth * 3f;
        var x = bounds.X;

        foreach (var ch in encoded)
        {
            var pat = Code39Patterns[ch];
            for (var i = 0; i < pat.Length; i++)
            {
                var w = pat[i] == 'w' ? wideWidth : narrowWidth;
                if (i % 2 == 0)
                    g.FillRectangle(Brushes.Black, x, bounds.Y, Math.Max(1f, w), bounds.Height);
                x += w;
            }
            x += narrowWidth;
        }
    }

    public static Bitmap RenderTicketBitmap(
        string title,
        string barcode,
        decimal price,
        TicketSize size,
        float fontSize = 9f,
        bool bold = true,
        StringAlignment hAlign = StringAlignment.Center,
        string? composition = null,
        string? fabExp = null,
        BarcodeSymbology symbology = BarcodeSymbology.Auto,
        float compositionFontSize = 8f)
    {
        var px = GetTicketPixelSize(size);
        var bmp = new Bitmap(px.Width, px.Height);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.White);
        g.SmoothingMode = SmoothingMode.HighQuality;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

        using var borderPen = new Pen(Color.FromArgb(200, 210, 220), 1f);
        g.DrawRectangle(borderPen, 2, 2, px.Width - 5, px.Height - 5);

        var style = bold ? FontStyle.Bold : FontStyle.Regular;
        using var titleFont = new Font("Arial", Math.Clamp(fontSize * 1.35f, 8f, 22f), style);
        using var compFont = new Font("Arial", Math.Clamp(compositionFontSize * 1.05f, 7f, 15f), FontStyle.Regular);
        using var priceFont = new Font("Arial", Math.Clamp(fontSize * 1.45f, 9f, 24f), FontStyle.Bold);
        using var codeFont = new Font("Consolas", Math.Clamp(fontSize * 1.05f, 8f, 16f), FontStyle.Regular);
        using var fmt = new StringFormat { Alignment = hAlign, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };

        bool hasComp = size != TicketSize.Small4x2 && !string.IsNullOrWhiteSpace(composition);
        bool hasFab = size != TicketSize.Small4x2 && !string.IsNullOrWhiteSpace(fabExp);

        float headerH = px.Height * 0.21f;
        float compH = hasComp ? px.Height * 0.14f : 0f;
        float barcodeTop = 6f + headerH + compH + 2f;
        float footerH = px.Height * 0.19f;
        float fabH = hasFab ? px.Height * 0.08f : 0f;
        float barcodeH = Math.Max(40f, px.Height - barcodeTop - footerH - fabH - 6f);
        float footerTop = barcodeTop + barcodeH + fabH + 2f;

        g.DrawString(string.IsNullOrWhiteSpace(title) ? "PRODUIT" : title.Trim(),
            titleFont, Brushes.Black, new RectangleF(10, 6, px.Width - 20, headerH), fmt);

        if (hasComp)
        {
            g.DrawString(composition!.Trim(), compFont, Brushes.DimGray,
                new RectangleF(12, 6 + headerH, px.Width - 24, compH), fmt);
        }

        var codeStr = string.IsNullOrWhiteSpace(barcode) ? "0000" : barcode.Trim();
        var resolved = ResolveSymbology(codeStr, symbology);
        bool isEan13 = resolved == BarcodeSymbology.Ean13;
        DrawBarcode(g, codeStr, new RectangleF(px.Width * 0.08f, barcodeTop, px.Width * 0.84f, barcodeH), resolved, drawHumanReadable: isEan13);

        if (hasFab)
        {
            g.DrawString(fabExp!.Trim(), compFont, Brushes.DimGray,
                new RectangleF(14, barcodeTop + barcodeH + 1f, px.Width - 28, fabH), fmt);
        }

        using var leftFmt = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
        using var rightFmt = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        if (!isEan13)
            g.DrawString(codeStr, codeFont, Brushes.DimGray, new RectangleF(14, footerTop, px.Width * 0.55f, footerH), leftFmt);
        g.DrawString($"{price:0.00} DA", priceFont, Brushes.Black, new RectangleF(px.Width * 0.42f, footerTop, px.Width * 0.55f - 12f, footerH), rightFmt);

        return bmp;
    }
}
