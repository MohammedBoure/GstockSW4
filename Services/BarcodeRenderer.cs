using System.Drawing;
using System.Drawing.Drawing2D;

namespace GStockSW4.Services;

public enum TicketSize
{
    Small4x2,
    Medium5x3,
    Large58x43
}

/// <summary>
/// Pure GDI+ Code-39 barcode renderer and label ticket bitmap generator.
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

    public static Size GetTicketPixelSize(TicketSize size) => size switch
    {
        TicketSize.Small4x2 => new Size(472, 236),
        TicketSize.Medium5x3 => new Size(590, 354),
        _ => new Size(685, 508)
    };

    public static void DrawBarcode(Graphics g, string? rawCode, RectangleF bounds)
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
            totalUnits += 1; // inter-character narrow space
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
                {
                    g.FillRectangle(Brushes.Black, x, bounds.Y, Math.Max(1f, w), bounds.Height);
                }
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
        StringAlignment hAlign = StringAlignment.Center)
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
        using var titleFont = new Font("Arial", Math.Clamp(fontSize * 1.4f, 8f, 24f), style);
        using var priceFont = new Font("Arial", Math.Clamp(fontSize * 1.5f, 9f, 26f), FontStyle.Bold);
        using var codeFont = new Font("Consolas", Math.Clamp(fontSize * 1.1f, 8f, 18f), FontStyle.Regular);
        using var fmt = new StringFormat { Alignment = hAlign, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };

        var headerH = px.Height * 0.24f;
        var barcodeTop = headerH + 4f;
        var barcodeH = px.Height * 0.44f;
        var footerTop = barcodeTop + barcodeH + 2f;
        var footerH = px.Height - footerTop - 6f;

        g.DrawString(string.IsNullOrWhiteSpace(title) ? "PRODUIT" : title.Trim(),
            titleFont, Brushes.Black, new RectangleF(10, 6, px.Width - 20, headerH), fmt);

        var codeStr = string.IsNullOrWhiteSpace(barcode) ? "0000" : barcode.Trim();
        DrawBarcode(g, codeStr, new RectangleF(px.Width * 0.08f, barcodeTop, px.Width * 0.84f, barcodeH));

        using var leftFmt = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
        using var rightFmt = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        g.DrawString(codeStr, codeFont, Brushes.DimGray, new RectangleF(14, footerTop, px.Width * 0.55f, footerH), leftFmt);
        g.DrawString($"{price:0.00} DA", priceFont, Brushes.Black, new RectangleF(px.Width * 0.45f, footerTop, px.Width * 0.52f - 12f, footerH), rightFmt);

        return bmp;
    }
}
