using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using GStockSW4.Models;

namespace GStockSW4.Services;

public sealed class PrintOptions
{
    public string PaperSize { get; set; } = "A4";
    public bool ShowUnitColumn { get; set; } = true;
    public bool ShowLogo { get; set; } = true;
    public bool ArabicMode { get; set; }
    public string DocumentTitle { get; set; } = string.Empty;

    public static PrintOptions FromSettings(AppSettings? s) => new()
    {
        PaperSize = string.IsNullOrWhiteSpace(s?.Paper) ? "A4" : s.Paper,
        ShowUnitColumn = !string.Equals(s?.Uni, "No Unité", StringComparison.OrdinalIgnoreCase),
        ShowLogo = !string.Equals(s?.Logo, "Non", StringComparison.OrdinalIgnoreCase),
        ArabicMode = s?.Arfr ?? false
    };
}

/// <summary>
/// Unified GDI+ document printing and preview engine matching GStock reports, invoices, POS receipts, catalogs, and barcode tickets.
/// </summary>
public static class PrintService
{
    public sealed record PrintableLine(int Index, string Ref, string Designation, decimal Price, double Qty, double Units, decimal Total);

    public static void PrintSaleDocument(SaleDocument doc, IReadOnlyList<SaleLine> lines, PrintOptions? options = null, IWin32Window? owner = null)
    {
        var opts = options ?? PrintOptions.FromSettings(SessionService.Instance.Settings);
        opts.DocumentTitle = string.IsNullOrWhiteSpace(opts.DocumentTitle) ? doc.Typ.ToUpperInvariant() : opts.DocumentTitle;
        var items = lines.Select(l => new PrintableLine(l.Nbr, l.Idref, l.Nomp, l.Pv, l.Qv, l.Uv, l.Mont)).ToList();

        ShowDocumentPreview(
            $"{opts.DocumentTitle} N° {doc.Ref}",
            opts,
            (g, bounds) => DrawTabularDocument(
                g, bounds, opts,
                opts.DocumentTitle, doc.Ref, doc.DateF,
                opts.ArabicMode ? "الزبون" : "Client", doc.Raison,
                items,
                doc.Mont, doc.Rms, doc.Tva, doc.Ttc, doc.Vers, doc.Rest),
            owner);
    }

    public static void PrintPurchaseDocument(PurchaseDocument doc, IReadOnlyList<PurchaseLine> lines, PrintOptions? options = null, IWin32Window? owner = null)
    {
        var opts = options ?? PrintOptions.FromSettings(SessionService.Instance.Settings);
        opts.DocumentTitle = string.IsNullOrWhiteSpace(opts.DocumentTitle) ? $"ACHAT {doc.Typ.ToUpperInvariant()}" : opts.DocumentTitle;
        var items = lines.Select(l => new PrintableLine(l.Nbr, l.Idref, l.Nomp, l.Pe, l.Qe, l.Ue, l.Mont)).ToList();

        ShowDocumentPreview(
            $"{opts.DocumentTitle} N° {doc.Ref}",
            opts,
            (g, bounds) => DrawTabularDocument(
                g, bounds, opts,
                opts.DocumentTitle, doc.Ref, doc.DateR,
                opts.ArabicMode ? "المورد" : "Fournisseur", doc.Raison,
                items,
                doc.Mont, doc.Rms, doc.Tva, doc.Ttc, doc.Vers, doc.Rest),
            owner);
    }

    public static void PrintTruckSlip(
        TruckLoadingDocument doc,
        IReadOnlyList<TruckChargeLine> charges,
        IReadOnlyList<TruckReturnLine>? returns = null,
        bool isReturnSlip = false,
        IWin32Window? owner = null)
    {
        var opts = PrintOptions.FromSettings(SessionService.Instance.Settings);
        var title = isReturnSlip ? "FICHE DE RETOUR CAMION" : "BON DE CHARGEMENT CAMION";
        var items = isReturnSlip && returns != null
            ? returns.Select(r => new PrintableLine(r.Nbrr, r.Idref, r.Nompr, r.Pr, r.Qr, r.Ur, r.Montr)).ToList()
            : charges.Select(c => new PrintableLine(c.Nbrc, c.Idref, c.Nompc, c.Pc, c.Qc, c.Uc, c.Montc)).ToList();
        var total = items.Sum(x => x.Total);

        ShowDocumentPreview(
            $"{title} N° {doc.Ref}",
            opts,
            (g, bounds) => DrawTabularDocument(
                g, bounds, opts,
                title, doc.Ref, isReturnSlip ? (doc.DateFr ?? doc.DateFc) : doc.DateFc,
                "Chauffeur / Camion", $"{doc.Driver} ({doc.Matricule})",
                items,
                total, 0m, 0m, total, doc.Vers, doc.Rest),
            owner);
    }

    public static void PrintPosReceipt(PosDocument doc, IReadOnlyList<PosLine> lines, IWin32Window? owner = null)
    {
        var pageHeight = Math.Max(420, 260 + lines.Count * 24);
        using var printDoc = new PrintDocument();
        printDoc.DocumentName = $"Ticket {doc.Ref}";
        printDoc.DefaultPageSettings.PaperSize = new PaperSize("Ticket80mm", 315, pageHeight);
        printDoc.DefaultPageSettings.Margins = new Margins(8, 8, 8, 8);
        printDoc.PrintPage += (_, e) =>
        {
            if (e.Graphics != null)
                DrawPosTicket(e.Graphics, new Rectangle(8, 8, 299, pageHeight - 16), doc, lines);
        };
        ShowPreviewDialog(printDoc, owner);
    }

    public static void PrintProductCatalog(
        IReadOnlyList<Product> products,
        string title,
        bool showWholesale,
        bool showDetail,
        bool showStock,
        IWin32Window? owner = null)
    {
        var opts = PrintOptions.FromSettings(SessionService.Instance.Settings);
        ShowDocumentPreview(
            title,
            opts,
            (g, bounds) =>
            {
                using var titleFont = new Font("Arial", 14f, FontStyle.Bold);
                using var hdrFont = new Font("Arial", 9f, FontStyle.Bold);
                using var rowFont = new Font("Arial", 8.5f, FontStyle.Regular);
                using var pen = new Pen(Color.LightGray);

                float y = bounds.Top;
                g.DrawString(title, titleFont, Brushes.Black, bounds.Left, y);
                y += 30f;
                g.DrawString($"Date: {DateTime.Now:dd/MM/yyyy HH:mm}   Articles: {products.Count}", rowFont, Brushes.DimGray, bounds.Left, y);
                y += 22f;

                g.FillRectangle(Brushes.SteelBlue, bounds.Left, y, bounds.Width, 24);
                g.DrawString("Réf.", hdrFont, Brushes.White, bounds.Left + 6, y + 5);
                g.DrawString("Désignation", hdrFont, Brushes.White, bounds.Left + 85, y + 5);
                if (showWholesale) g.DrawString("Gros", hdrFont, Brushes.White, bounds.Left + bounds.Width * 0.58f, y + 5);
                if (showDetail) g.DrawString("Détail", hdrFont, Brushes.White, bounds.Left + bounds.Width * 0.72f, y + 5);
                if (showStock) g.DrawString("Qté", hdrFont, Brushes.White, bounds.Left + bounds.Width * 0.88f, y + 5);
                y += 26f;

                foreach (var p in products.Take(38))
                {
                    g.DrawString(p.Idref, rowFont, Brushes.Black, bounds.Left + 6, y + 3);
                    g.DrawString(p.Desi, rowFont, Brushes.Black, new RectangleF(bounds.Left + 85, y + 3, bounds.Width * 0.44f, 18));
                    if (showWholesale) g.DrawString($"{p.Pu:0.00}", rowFont, Brushes.Black, bounds.Left + bounds.Width * 0.58f, y + 3);
                    if (showDetail) g.DrawString($"{p.Pch:0.00}", rowFont, Brushes.Black, bounds.Left + bounds.Width * 0.72f, y + 3);
                    if (showStock) g.DrawString($"{p.Qt:0.##}", rowFont, Brushes.Black, bounds.Left + bounds.Width * 0.88f, y + 3);
                    y += 20f;
                    g.DrawLine(pen, bounds.Left, y, bounds.Right, y);
                }
            },
            owner);
    }

    public static void PrintDeliveryBordereau(IReadOnlyList<SaleDocument> docs, IWin32Window? owner = null)
    {
        var opts = PrintOptions.FromSettings(SessionService.Instance.Settings);
        ShowDocumentPreview(
            "Bordereau d'envoi",
            opts,
            (g, bounds) =>
            {
                using var titleFont = new Font("Arial", 14f, FontStyle.Bold);
                using var hdrFont = new Font("Arial", 9f, FontStyle.Bold);
                using var rowFont = new Font("Arial", 8.5f, FontStyle.Regular);
                using var pen = new Pen(Color.LightGray);

                float y = bounds.Top;
                g.DrawString("BORDEREAU D'ENVOI", titleFont, Brushes.Black, bounds.Left, y);
                y += 28f;
                g.DrawString($"Date: {DateTime.Today:dd/MM/yyyy}   Documents: {docs.Count}", rowFont, Brushes.DimGray, bounds.Left, y);
                y += 24f;

                g.FillRectangle(Brushes.SteelBlue, bounds.Left, y, bounds.Width, 24);
                g.DrawString("Réf.", hdrFont, Brushes.White, bounds.Left + 6, y + 5);
                g.DrawString("Client", hdrFont, Brushes.White, bounds.Left + 110, y + 5);
                g.DrawString("Articles", hdrFont, Brushes.White, bounds.Left + bounds.Width * 0.65f, y + 5);
                g.DrawString("Montant", hdrFont, Brushes.White, bounds.Left + bounds.Width * 0.80f, y + 5);
                y += 26f;

                foreach (var d in docs.Take(35))
                {
                    g.DrawString(d.Ref, rowFont, Brushes.Black, bounds.Left + 6, y + 3);
                    g.DrawString(d.Raison, rowFont, Brushes.Black, bounds.Left + 110, y + 3);
                    g.DrawString(d.Nbr.ToString(), rowFont, Brushes.Black, bounds.Left + bounds.Width * 0.65f, y + 3);
                    g.DrawString($"{d.Ttc:0.00}", rowFont, Brushes.Black, bounds.Left + bounds.Width * 0.80f, y + 3);
                    y += 20f;
                    g.DrawLine(pen, bounds.Left, y, bounds.Right, y);
                }

                y += 12f;
                g.DrawString($"TOTAL GÉNÉRAL : {docs.Sum(x => x.Ttc):0.00} DA", hdrFont, Brushes.Black, bounds.Left + bounds.Width * 0.58f, y);
            },
            owner);
    }

    public static void PrintBarcodeTicket(
        Product product,
        TicketSize size,
        string? customTitle = null,
        float fontSize = 9f,
        bool bold = true,
        StringAlignment align = StringAlignment.Center,
        IWin32Window? owner = null,
        string? composition = null,
        string? fabExp = null,
        BarcodeSymbology symbology = BarcodeSymbology.Auto,
        float compositionFontSize = 8f,
        bool directPrint = false)
    {
        var price = product.Pch > 0 ? product.Pch : product.Pu;
        using var bmp = BarcodeRenderer.RenderTicketBitmap(
            string.IsNullOrWhiteSpace(customTitle) ? product.Desi : customTitle,
            string.IsNullOrWhiteSpace(product.Barcod) ? product.Idref : product.Barcod,
            price, size, fontSize, bold, align, composition, fabExp, symbology, compositionFontSize);

        using var printDoc = new PrintDocument();
        printDoc.DocumentName = $"Ticket {product.Idref}";
        printDoc.DefaultPageSettings.PaperSize = new PaperSize("BarcodeTicket", Math.Max(160, bmp.Width / 2), Math.Max(90, bmp.Height / 2));
        printDoc.DefaultPageSettings.Margins = new Margins(4, 4, 4, 4);
        printDoc.PrintPage += (_, e) =>
        {
            if (e.Graphics == null) return;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.DrawImage(bmp, e.MarginBounds);
        };
        if (directPrint)
        {
            printDoc.Print();
            return;
        }
        ShowPreviewDialog(printDoc, owner);
    }

    public static Bitmap RenderSalePreviewBitmap(SaleDocument doc, IReadOnlyList<SaleLine> lines, PrintOptions? options = null)
    {
        var opts = options ?? new PrintOptions();
        opts.DocumentTitle = string.IsNullOrWhiteSpace(opts.DocumentTitle) ? doc.Typ.ToUpperInvariant() : opts.DocumentTitle;
        var items = lines.Select(l => new PrintableLine(l.Nbr, l.Idref, l.Nomp, l.Pv, l.Qv, l.Uv, l.Mont)).ToList();

        var bmp = new Bitmap(800, 1100);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.White);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        DrawTabularDocument(
            g, new RectangleF(40, 40, 720, 1020), opts,
            opts.DocumentTitle, doc.Ref, doc.DateF,
            opts.ArabicMode ? "الزبون" : "Client", doc.Raison,
            items, doc.Mont, doc.Rms, doc.Tva, doc.Ttc, doc.Vers, doc.Rest);
        return bmp;
    }

    public static Bitmap RenderPosTicketBitmap(PosDocument doc, IReadOnlyList<PosLine> lines)
    {
        var h = Math.Max(380, 240 + lines.Count * 22);
        var bmp = new Bitmap(320, h);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.White);
        DrawPosTicket(g, new RectangleF(10, 10, 300, h - 20), doc, lines);
        return bmp;
    }

    private static void DrawTabularDocument(
        Graphics g,
        RectangleF bounds,
        PrintOptions opts,
        string docTitle,
        string docRef,
        DateTime docDate,
        string partyLabel,
        string partyName,
        IReadOnlyList<PrintableLine> lines,
        decimal ht,
        decimal rms,
        decimal tva,
        decimal ttc,
        decimal vers,
        decimal rest)
    {
        var company = SessionService.Instance.Company;
        using var h1Font = new Font("Arial", 14f, FontStyle.Bold);
        using var h2Font = new Font("Arial", 11f, FontStyle.Bold);
        using var bodyFont = new Font("Arial", 9f, FontStyle.Regular);
        using var boldFont = new Font("Arial", 9f, FontStyle.Bold);
        using var pen = new Pen(Color.FromArgb(200, 210, 220), 1f);

        float y = bounds.Top;
        if (opts.ShowLogo && company?.Photo != null && company.Photo.Length > 0)
        {
            try
            {
                using var ms = new MemoryStream(company.Photo);
                using var logo = Image.FromStream(ms);
                g.DrawImage(logo, bounds.Left, y, 64, 64);
            }
            catch { }
        }

        var textX = opts.ShowLogo ? bounds.Left + 74 : bounds.Left;
        g.DrawString(string.IsNullOrWhiteSpace(company?.Nom) ? "GStock Entreprise" : company.Nom, h1Font, Brushes.Black, textX, y);
        g.DrawString(company?.Adr ?? string.Empty, bodyFont, Brushes.DimGray, textX, y + 24);
        g.DrawString($"Tél: {company?.Tel ?? "-"}   RC: {company?.Rc ?? "-"}", bodyFont, Brushes.DimGray, textX, y + 40);

        var titleRect = new RectangleF(bounds.Right - 240, y, 240, 62);
        g.DrawRectangle(pen, titleRect.X, titleRect.Y, titleRect.Width, titleRect.Height);
        g.DrawString(docTitle, h2Font, Brushes.Navy, titleRect.X + 8, titleRect.Y + 6);
        g.DrawString($"N° : {docRef}", boldFont, Brushes.Black, titleRect.X + 8, titleRect.Y + 26);
        g.DrawString($"Date : {docDate:dd/MM/yyyy}", bodyFont, Brushes.Black, titleRect.X + 8, titleRect.Y + 42);

        y += 78f;
        g.DrawLine(pen, bounds.Left, y, bounds.Right, y);
        y += 8f;
        g.DrawString($"{partyLabel} : {partyName}", boldFont, Brushes.Black, bounds.Left, y);
        y += 26f;

        g.FillRectangle(Brushes.SteelBlue, bounds.Left, y, bounds.Width, 24);
        g.DrawString("N°", boldFont, Brushes.White, bounds.Left + 5, y + 5);
        g.DrawString(opts.ArabicMode ? "التعيين" : "Désignation", boldFont, Brushes.White, bounds.Left + 38, y + 5);
        g.DrawString(opts.ArabicMode ? "الكمية" : "Qté", boldFont, Brushes.White, bounds.Left + bounds.Width * 0.56f, y + 5);
        if (opts.ShowUnitColumn)
            g.DrawString("U", boldFont, Brushes.White, bounds.Left + bounds.Width * 0.65f, y + 5);
        g.DrawString(opts.ArabicMode ? "السعر" : "P.U", boldFont, Brushes.White, bounds.Left + bounds.Width * 0.74f, y + 5);
        g.DrawString(opts.ArabicMode ? "المبلغ" : "Montant", boldFont, Brushes.White, bounds.Left + bounds.Width * 0.87f, y + 5);
        y += 26f;

        foreach (var l in lines.Take(28))
        {
            g.DrawString(l.Index.ToString(), bodyFont, Brushes.Black, bounds.Left + 5, y + 3);
            g.DrawString(l.Designation, bodyFont, Brushes.Black, new RectangleF(bounds.Left + 38, y + 3, bounds.Width * 0.48f, 18));
            g.DrawString($"{l.Qty:0.##}", bodyFont, Brushes.Black, bounds.Left + bounds.Width * 0.56f, y + 3);
            if (opts.ShowUnitColumn)
                g.DrawString($"{l.Units:0.##}", bodyFont, Brushes.Black, bounds.Left + bounds.Width * 0.65f, y + 3);
            g.DrawString($"{l.Price:0.00}", bodyFont, Brushes.Black, bounds.Left + bounds.Width * 0.74f, y + 3);
            g.DrawString($"{l.Total:0.00}", bodyFont, Brushes.Black, bounds.Left + bounds.Width * 0.87f, y + 3);
            y += 20f;
            g.DrawLine(pen, bounds.Left, y, bounds.Right, y);
        }

        y += 14f;
        var sumX = bounds.Right - 230;
        g.DrawString($"Montant HT  : {ht:0.00} DA", bodyFont, Brushes.Black, sumX, y); y += 18f;
        if (rms > 0) { g.DrawString($"Remise      : {rms:0.00} DA", bodyFont, Brushes.Black, sumX, y); y += 18f; }
        if (tva > 0) { g.DrawString($"TVA         : {tva:0.00} DA", bodyFont, Brushes.Black, sumX, y); y += 18f; }
        g.DrawString($"Net à Payer : {ttc:0.00} DA", h2Font, Brushes.Navy, sumX, y); y += 22f;
        g.DrawString($"Versé / Rest: {vers:0.00} / {rest:0.00} DA", boldFont, Brushes.DimGray, sumX, y);
    }

    private static void DrawPosTicket(Graphics g, RectangleF bounds, PosDocument doc, IReadOnlyList<PosLine> lines)
    {
        var company = SessionService.Instance.Company;
        using var titleFont = new Font("Arial", 10.5f, FontStyle.Bold);
        using var subFont = new Font("Consolas", 8f, FontStyle.Regular);
        using var boldSub = new Font("Consolas", 8.5f, FontStyle.Bold);
        using var center = new StringFormat { Alignment = StringAlignment.Center };
        using var pen = new Pen(Color.Black, 1f) { DashStyle = DashStyle.Dash };

        float y = bounds.Top;
        g.DrawString(string.IsNullOrWhiteSpace(company?.Nom) ? "GSTOCK COMPTOIR" : company.Nom, titleFont, Brushes.Black, new RectangleF(bounds.Left, y, bounds.Width, 20), center);
        y += 20f;
        g.DrawString($"Bon N° {doc.Ref}   {doc.DateF:dd/MM/yyyy} {doc.Tim}", subFont, Brushes.Black, new RectangleF(bounds.Left, y, bounds.Width, 16), center);
        y += 18f;
        g.DrawString($"Client: {doc.Raison}", subFont, Brushes.Black, bounds.Left, y);
        y += 16f;
        g.DrawLine(pen, bounds.Left, y, bounds.Right, y);
        y += 6f;

        foreach (var l in lines)
        {
            g.DrawString($"{l.Nomp} ({l.Qv:0.##} x {l.Pv:0.00})", subFont, Brushes.Black, bounds.Left, y);
            g.DrawString($"{l.Mont:0.00}", boldSub, Brushes.Black, bounds.Right - 65, y);
            y += 18f;
        }

        y += 4f;
        g.DrawLine(pen, bounds.Left, y, bounds.Right, y);
        y += 8f;
        g.DrawString($"TOTAL  : {doc.Mont:0.00} DA", titleFont, Brushes.Black, bounds.Left, y); y += 20f;
        if (doc.Rms > 0) { g.DrawString($"Remise : {doc.Rms:0.00} DA", subFont, Brushes.Black, bounds.Left, y); y += 16f; }
        g.DrawString($"Versé  : {doc.Vers:0.00} DA   Reste: {doc.Rest:0.00} DA", subFont, Brushes.Black, bounds.Left, y);
    }

    private static void ShowDocumentPreview(string docName, PrintOptions opts, Action<Graphics, RectangleF> drawPage, IWin32Window? owner)
    {
        using var printDoc = new PrintDocument { DocumentName = docName };
        var kind = string.Equals(opts.PaperSize, "A5", StringComparison.OrdinalIgnoreCase) ? PaperKind.A5 : PaperKind.A4;
        foreach (PaperSize ps in printDoc.PrinterSettings.PaperSizes)
        {
            if (ps.Kind == kind)
            {
                printDoc.DefaultPageSettings.PaperSize = ps;
                break;
            }
        }

        printDoc.DefaultPageSettings.Margins = new Margins(36, 36, 36, 36);
        printDoc.PrintPage += (_, e) =>
        {
            if (e.Graphics != null)
                drawPage(e.Graphics, e.MarginBounds);
        };
        ShowPreviewDialog(printDoc, owner);
    }

    private static void ShowPreviewDialog(PrintDocument doc, IWin32Window? owner)
    {
        using var preview = new PrintPreviewDialog
        {
            Document = doc,
            Width = 900,
            Height = 700,
            StartPosition = FormStartPosition.CenterParent
        };
        preview.ShowDialog(owner);
    }
}
