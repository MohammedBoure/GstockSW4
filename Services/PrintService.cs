using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using GStockSW4.Models;
using GStockSW4.Services.Hardware;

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
/// Unified GDI+ multi-page document printing and preview engine matching GStock invoices,
/// POS thermal receipts (80mm/58mm + ESC/POS), catalogs, delivery bordereaux, and barcode tickets.
/// </summary>
public static class PrintService
{
    public sealed record PrintableLine(int Index, string Ref, string Designation, decimal Price, double Qty, double Units, decimal Total);

    public static void PrintSaleDocument(
        SaleDocument doc,
        IReadOnlyList<SaleLine> lines,
        PrintOptions? options = null,
        IWin32Window? owner = null,
        bool directPrint = false)
    {
        var opts = options ?? PrintOptions.FromSettings(SessionService.Instance.Settings);
        opts.DocumentTitle = string.IsNullOrWhiteSpace(opts.DocumentTitle) ? doc.Typ.ToUpperInvariant() : opts.DocumentTitle;
        var items = lines.Select(l => new PrintableLine(l.Nbr, l.Idref, l.Nomp, l.Pv, l.Qv, l.Uv, l.Mont)).ToList();
        var hw = HardwareSettings.Load();

        ShowPaginatedDocument(
            $"{opts.DocumentTitle} N° {doc.Ref}",
            opts,
            hw.DocumentPrinterName,
            opts.DocumentTitle,
            doc.Ref,
            doc.DateF,
            opts.ArabicMode ? "الزبون" : "Client",
            doc.Raison,
            items,
            doc.Mont,
            doc.Rms,
            doc.Tva,
            doc.Ttc,
            doc.Vers,
            doc.Rest,
            owner,
            directPrint);
    }

    public static void PrintPurchaseDocument(
        PurchaseDocument doc,
        IReadOnlyList<PurchaseLine> lines,
        PrintOptions? options = null,
        IWin32Window? owner = null,
        bool directPrint = false)
    {
        var opts = options ?? PrintOptions.FromSettings(SessionService.Instance.Settings);
        opts.DocumentTitle = string.IsNullOrWhiteSpace(opts.DocumentTitle) ? $"ACHAT {doc.Typ.ToUpperInvariant()}" : opts.DocumentTitle;
        var items = lines.Select(l => new PrintableLine(l.Nbr, l.Idref, l.Nomp, l.Pe, l.Qe, l.Ue, l.Mont)).ToList();
        var hw = HardwareSettings.Load();

        ShowPaginatedDocument(
            $"{opts.DocumentTitle} N° {doc.Ref}",
            opts,
            hw.DocumentPrinterName,
            opts.DocumentTitle,
            doc.Ref,
            doc.DateR,
            opts.ArabicMode ? "المورد" : "Fournisseur",
            doc.Raison,
            items,
            doc.Mont,
            doc.Rms,
            doc.Tva,
            doc.Ttc,
            doc.Vers,
            doc.Rest,
            owner,
            directPrint);
    }

    public static void PrintTruckSlip(
        TruckLoadingDocument doc,
        IReadOnlyList<TruckChargeLine> charges,
        IReadOnlyList<TruckReturnLine>? returns = null,
        bool isReturnSlip = false,
        IWin32Window? owner = null,
        bool directPrint = false)
    {
        var opts = PrintOptions.FromSettings(SessionService.Instance.Settings);
        var title = isReturnSlip ? "FICHE DE RETOUR CAMION" : "BON DE CHARGEMENT CAMION";
        var items = isReturnSlip && returns != null
            ? returns.Select(r => new PrintableLine(r.Nbrr, r.Idref, r.Nompr, r.Pr, r.Qr, r.Ur, r.Montr)).ToList()
            : charges.Select(c => new PrintableLine(c.Nbrc, c.Idref, c.Nompc, c.Pc, c.Qc, c.Uc, c.Montc)).ToList();
        var total = items.Sum(x => x.Total);
        var hw = HardwareSettings.Load();

        ShowPaginatedDocument(
            $"{title} N° {doc.Ref}",
            opts,
            hw.DocumentPrinterName,
            title,
            doc.Ref,
            isReturnSlip ? (doc.DateFr ?? doc.DateFc) : doc.DateFc,
            "Chauffeur / Camion",
            $"{doc.Driver} ({doc.Matricule})",
            items,
            total,
            0m,
            0m,
            total,
            doc.Vers,
            doc.Rest,
            owner,
            directPrint);
    }

    public static void PrintPosReceipt(PosDocument doc, IReadOnlyList<PosLine> lines, IWin32Window? owner = null, bool directPrint = false)
    {
        var hw = HardwareSettings.Load();
        if (directPrint && hw.PosUseRawEscPos)
        {
            var prn = RawPrinterService.ResolvePrinterName(hw.PosPrinterName);
            if (!string.IsNullOrWhiteSpace(prn))
            {
                var escBytes = RawPrinterService.BuildEscPosReceiptBytes(
                    doc, lines, SessionService.Instance.Company, hw.PosPaperWidthMm,
                    openDrawer: hw.CashDrawerEnabled && hw.CashDrawerAutoOpenOnPosSale);
                RawPrinterService.SendRawBytes(prn, escBytes, $"Ticket {doc.Ref}");
                return;
            }
        }

        int paperW = hw.PosPaperWidthMm == 58 ? 226 : 315;
        var pageHeight = Math.Max(460, 330 + lines.Count * (hw.PosPaperWidthMm == 58 ? 32 : 24));
        using var printDoc = new PrintDocument();
        printDoc.DocumentName = $"Ticket {doc.Ref}";
        if (!string.IsNullOrWhiteSpace(hw.PosPrinterName))
            printDoc.PrinterSettings.PrinterName = hw.PosPrinterName;
        printDoc.DefaultPageSettings.PaperSize = new PaperSize($"Ticket{hw.PosPaperWidthMm}mm", paperW, pageHeight);
        printDoc.DefaultPageSettings.Margins = new Margins(6, 6, 8, 8);
        printDoc.PrintPage += (_, e) =>
        {
            if (e.Graphics != null)
                DrawPosTicket(e.Graphics, new Rectangle(6, 8, paperW - 12, pageHeight - 16), doc, lines);
        };
        if (directPrint)
        {
            printDoc.Print();
            return;
        }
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
        var hw = HardwareSettings.Load();
        int lineIdx = 0;
        int pageNum = 0;

        using var printDoc = BuildPrintDocument(title, opts, hw.DocumentPrinterName);
        printDoc.PrintPage += (_, e) =>
        {
            if (e.Graphics == null) return;
            pageNum++;
            var g = e.Graphics;
            var bounds = (RectangleF)e.MarginBounds;
            using var titleFont = new Font("Arial", 13f, FontStyle.Bold);
            using var hdrFont = new Font("Arial", 9f, FontStyle.Bold);
            using var rowFont = new Font("Arial", 8.5f, FontStyle.Regular);
            using var pen = new Pen(Color.LightGray);

            float y = bounds.Top;
            g.DrawString(title, titleFont, Brushes.Black, bounds.Left, y);
            y += 26f;
            g.DrawString($"Date: {DateTime.Now:dd/MM/yyyy HH:mm}   Articles: {products.Count}   Page {pageNum}", rowFont, Brushes.DimGray, bounds.Left, y);
            y += 22f;

            g.FillRectangle(Brushes.SteelBlue, bounds.Left, y, bounds.Width, 24);
            g.DrawString("Réf.", hdrFont, Brushes.White, bounds.Left + 6, y + 5);
            g.DrawString("Désignation", hdrFont, Brushes.White, bounds.Left + 105, y + 5);
            if (showWholesale) g.DrawString("Gros", hdrFont, Brushes.White, bounds.Left + bounds.Width * 0.58f, y + 5);
            if (showDetail) g.DrawString("Détail", hdrFont, Brushes.White, bounds.Left + bounds.Width * 0.72f, y + 5);
            if (showStock) g.DrawString("Qté", hdrFont, Brushes.White, bounds.Left + bounds.Width * 0.88f, y + 5);
            y += 26f;

            while (lineIdx < products.Count && y + 22f <= bounds.Bottom - 16f)
            {
                var p = products[lineIdx++];
                g.DrawString(p.Idref, rowFont, Brushes.Black, new RectangleF(bounds.Left + 6, y + 3, 94, 18));
                g.DrawString(p.Desi, rowFont, Brushes.Black, new RectangleF(bounds.Left + 105, y + 3, bounds.Width * 0.41f, 18));
                if (showWholesale) g.DrawString($"{p.Pu:0.00}", rowFont, Brushes.Black, bounds.Left + bounds.Width * 0.58f, y + 3);
                if (showDetail) g.DrawString($"{p.Pch:0.00}", rowFont, Brushes.Black, bounds.Left + bounds.Width * 0.72f, y + 3);
                if (showStock) g.DrawString($"{p.Qt:0.##}", rowFont, Brushes.Black, bounds.Left + bounds.Width * 0.88f, y + 3);
                y += 20f;
                g.DrawLine(pen, bounds.Left, y, bounds.Right, y);
            }

            e.HasMorePages = lineIdx < products.Count;
            if (!e.HasMorePages) { lineIdx = 0; pageNum = 0; }
        };

        ShowPreviewDialog(printDoc, owner);
    }

    public static void PrintDeliveryBordereau(IReadOnlyList<SaleDocument> docs, IWin32Window? owner = null)
    {
        var opts = PrintOptions.FromSettings(SessionService.Instance.Settings);
        var hw = HardwareSettings.Load();
        using var printDoc = BuildPrintDocument("Bordereau d'envoi", opts, hw.DocumentPrinterName);
        printDoc.PrintPage += (_, e) =>
        {
            if (e.Graphics == null) return;
            var g = e.Graphics;
            var bounds = (RectangleF)e.MarginBounds;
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
        };
        ShowPreviewDialog(printDoc, owner);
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
        var hw = HardwareSettings.Load();
        if (symbology == BarcodeSymbology.Auto && Enum.TryParse<BarcodeSymbology>(hw.BarcodeDefaultSymbology, true, out var parsedSym))
            symbology = parsedSym;

        var price = product.Pch > 0 ? product.Pch : product.Pu;
        using var bmp = BarcodeRenderer.RenderTicketBitmap(
            string.IsNullOrWhiteSpace(customTitle) ? product.Desi : customTitle,
            string.IsNullOrWhiteSpace(product.Barcod) ? product.Idref : product.Barcod,
            price, size, fontSize, bold, align, composition, fabExp, symbology, compositionFontSize);

        using var printDoc = new PrintDocument();
        printDoc.DocumentName = $"Ticket {product.Idref}";
        if (!string.IsNullOrWhiteSpace(hw.BarcodePrinterName))
            printDoc.PrinterSettings.PrinterName = hw.BarcodePrinterName;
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
        DrawTabularDocumentPage(
            g, new RectangleF(40, 40, 720, 1020), opts,
            opts.DocumentTitle, doc.Ref, doc.DateF,
            opts.ArabicMode ? "الزبون" : "Client", doc.Raison,
            items, 0, doc.Mont, doc.Rms, doc.Tva, doc.Ttc, doc.Vers, doc.Rest, 1);
        return bmp;
    }

    public static Bitmap RenderPosTicketBitmap(PosDocument doc, IReadOnlyList<PosLine> lines)
    {
        var h = Math.Max(420, 290 + lines.Count * 22);
        var bmp = new Bitmap(320, h);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.White);
        DrawPosTicket(g, new RectangleF(10, 10, 300, h - 20), doc, lines);
        return bmp;
    }

    private static void ShowPaginatedDocument(
        string docName,
        PrintOptions opts,
        string? preferredPrinter,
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
        decimal rest,
        IWin32Window? owner,
        bool directPrint)
    {
        int startIndex = 0;
        int pageNum = 0;
        using var printDoc = BuildPrintDocument(docName, opts, preferredPrinter);
        printDoc.PrintPage += (_, e) =>
        {
            if (e.Graphics == null) return;
            pageNum++;
            int nextIndex = DrawTabularDocumentPage(
                e.Graphics, e.MarginBounds, opts,
                docTitle, docRef, docDate, partyLabel, partyName,
                lines, startIndex, ht, rms, tva, ttc, vers, rest, pageNum);
            e.HasMorePages = nextIndex < lines.Count;
            startIndex = e.HasMorePages ? nextIndex : 0;
            if (!e.HasMorePages) pageNum = 0;
        };

        if (directPrint)
        {
            printDoc.Print();
            return;
        }
        ShowPreviewDialog(printDoc, owner);
    }

    private static int DrawTabularDocumentPage(
        Graphics g,
        RectangleF bounds,
        PrintOptions opts,
        string docTitle,
        string docRef,
        DateTime docDate,
        string partyLabel,
        string partyName,
        IReadOnlyList<PrintableLine> lines,
        int startIndex,
        decimal ht,
        decimal rms,
        decimal tva,
        decimal ttc,
        decimal vers,
        decimal rest,
        int pageNum)
    {
        var company = SessionService.Instance.Company;
        using var h1Font = new Font("Arial", 13.5f, FontStyle.Bold);
        using var h2Font = new Font("Arial", 11f, FontStyle.Bold);
        using var bodyFont = new Font("Arial", 8.5f, FontStyle.Regular);
        using var boldFont = new Font("Arial", 8.5f, FontStyle.Bold);
        using var smallFont = new Font("Arial", 7.8f, FontStyle.Regular);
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

        var textX = opts.ShowLogo && company?.Photo?.Length > 0 ? bounds.Left + 74 : bounds.Left;
        g.DrawString(string.IsNullOrWhiteSpace(company?.Nom) ? "GStock Entreprise" : company.Nom, h1Font, Brushes.Black, textX, y);
        g.DrawString(company?.Adr ?? string.Empty, bodyFont, Brushes.DimGray, textX, y + 22);
        g.DrawString($"Tél: {company?.Tel ?? "-"}   RC: {company?.Rc ?? "-"}", smallFont, Brushes.DimGray, textX, y + 37);
        g.DrawString($"MF/NIF: {company?.Mf ?? "-"}   AI: {company?.Nart ?? "-"}   NIS: {company?.Nis ?? "-"}", smallFont, Brushes.DimGray, textX, y + 50);

        var titleRect = new RectangleF(bounds.Right - 255, y, 255, 64);
        g.DrawRectangle(pen, titleRect.X, titleRect.Y, titleRect.Width, titleRect.Height);
        using var docTitleFont = docTitle.Length > 16 ? new Font("Arial", 10.2f, FontStyle.Bold) : new Font("Arial", 12f, FontStyle.Bold);
        g.DrawString(docTitle, docTitleFont, Brushes.Navy, titleRect.X + 8, titleRect.Y + 6);
        g.DrawString($"N° : {docRef}", boldFont, Brushes.Black, titleRect.X + 8, titleRect.Y + 26);
        g.DrawString($"Date : {docDate:dd/MM/yyyy}", bodyFont, Brushes.Black, titleRect.X + 8, titleRect.Y + 43);

        y += 74f;
        g.DrawLine(pen, bounds.Left, y, bounds.Right, y);
        y += 6f;

        if (opts.ArabicMode)
        {
            using var rtlFmt = new StringFormat(StringFormatFlags.DirectionRightToLeft);
            g.DrawString($"{partyLabel} : {partyName}", boldFont, Brushes.Black, new RectangleF(bounds.Left, y, bounds.Width, 20), rtlFmt);
        }
        else
        {
            g.DrawString($"{partyLabel} : {partyName}", boldFont, Brushes.Black, bounds.Left, y);
        }
        y += 24f;

        g.FillRectangle(Brushes.SteelBlue, bounds.Left, y, bounds.Width, 24);
        g.DrawString("N°", boldFont, Brushes.White, bounds.Left + 5, y + 5);
        g.DrawString(opts.ArabicMode ? "التعيين" : "Désignation", boldFont, Brushes.White, bounds.Left + 38, y + 5);
        g.DrawString(opts.ArabicMode ? "الكمية" : "Qté", boldFont, Brushes.White, bounds.Left + bounds.Width * 0.56f, y + 5);
        if (opts.ShowUnitColumn)
            g.DrawString("U", boldFont, Brushes.White, bounds.Left + bounds.Width * 0.65f, y + 5);
        g.DrawString(opts.ArabicMode ? "السعر" : "P.U", boldFont, Brushes.White, bounds.Left + bounds.Width * 0.74f, y + 5);
        g.DrawString(opts.ArabicMode ? "المبلغ" : "Montant", boldFont, Brushes.White, bounds.Left + bounds.Width * 0.87f, y + 5);
        y += 26f;

        float footerReserve = 148f;
        int idx = startIndex;
        while (idx < lines.Count && y + 22f <= bounds.Bottom - footerReserve)
        {
            var l = lines[idx++];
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

        if (idx >= lines.Count)
        {
            y += 12f;
            if (opts.ArabicMode)
            {
                using var rtlFmt = new StringFormat(StringFormatFlags.DirectionRightToLeft);
                var arRect = new RectangleF(bounds.Left, y, 260, 18);
                g.DrawString($"المبلغ الإجمالي : {ht:0.00} دج", bodyFont, Brushes.Black, new RectangleF(bounds.Left, y, 260, 18), rtlFmt); y += 17f;
                if (rms > 0) { g.DrawString($"التخفيض : {rms:0.00} دج", bodyFont, Brushes.Black, new RectangleF(bounds.Left, y, 260, 18), rtlFmt); y += 17f; }
                if (tva > 0) { g.DrawString($"الرسم (TVA) : {tva:0.00} دج", bodyFont, Brushes.Black, new RectangleF(bounds.Left, y, 260, 18), rtlFmt); y += 17f; }
                g.DrawString($"الصافي للدفع : {ttc:0.00} دج", h2Font, Brushes.Navy, new RectangleF(bounds.Left, y, 260, 20), rtlFmt); y += 20f;
                g.DrawString($"المدفوع / الباقي : {vers:0.00} / {rest:0.00} دج", boldFont, Brushes.DimGray, new RectangleF(bounds.Left, y, 280, 18), rtlFmt); y += 22f;
                var words = AmountToWordsHelper.ToFrenchDinars(ttc);
                g.DrawString($"أُوقفت هذه الفاتورة عند مبلغ : {ttc:0.00} دج", boldFont, Brushes.Black,
                    new RectangleF(bounds.Left, y, bounds.Width, 20), rtlFmt);
                y += 18f;
                g.DrawString($"Arrêté à : {words}", smallFont, Brushes.DimGray,
                    new RectangleF(bounds.Left, y, bounds.Width, 26));
            }
            else
            {
                var sumX = bounds.Right - 235;
                g.DrawString($"Montant HT  : {ht:0.00} DA", bodyFont, Brushes.Black, sumX, y); y += 17f;
                if (rms > 0) { g.DrawString($"Remise      : {rms:0.00} DA", bodyFont, Brushes.Black, sumX, y); y += 17f; }
                if (tva > 0) { g.DrawString($"TVA         : {tva:0.00} DA", bodyFont, Brushes.Black, sumX, y); y += 17f; }
                g.DrawString($"Net à Payer : {ttc:0.00} DA", h2Font, Brushes.Navy, sumX, y); y += 20f;
                g.DrawString($"Versé / Rest: {vers:0.00} / {rest:0.00} DA", boldFont, Brushes.DimGray, sumX, y); y += 22f;

                var words = AmountToWordsHelper.ToFrenchDinars(ttc);
                g.DrawString($"Arrêté la présente pièce à la somme de : {words}", boldFont, Brushes.Black,
                    new RectangleF(bounds.Left, y, bounds.Width, 34));
            }
        }

        g.DrawString($"Page {pageNum}", smallFont, Brushes.Gray, bounds.Right - 60, bounds.Bottom - 14);
        return idx;
    }

    private static void DrawPosTicket(Graphics g, RectangleF bounds, PosDocument doc, IReadOnlyList<PosLine> lines)
    {
        var company = SessionService.Instance.Company;
        bool narrow = bounds.Width < 250;
        using var titleFont = new Font("Arial", narrow ? 9.5f : 10.5f, FontStyle.Bold);
        using var subFont = new Font("Consolas", narrow ? 7.2f : 8f, FontStyle.Regular);
        using var boldSub = new Font("Consolas", narrow ? 7.5f : 8.5f, FontStyle.Bold);
        using var center = new StringFormat { Alignment = StringAlignment.Center };
        using var right = new StringFormat { Alignment = StringAlignment.Far };
        using var pen = new Pen(Color.Black, 1f) { DashStyle = DashStyle.Dash };

        float y = bounds.Top;
        g.DrawString(string.IsNullOrWhiteSpace(company?.Nom) ? "GSTOCK COMPTOIR" : company.Nom, titleFont, Brushes.Black, new RectangleF(bounds.Left, y, bounds.Width, 20), center);
        y += 20f;
        if (!string.IsNullOrWhiteSpace(company?.Tel))
        {
            g.DrawString($"Tél: {company.Tel}", subFont, Brushes.Black, new RectangleF(bounds.Left, y, bounds.Width, 14), center);
            y += 15f;
        }
        var hdrLine = $"Bon N° {doc.Ref}  {doc.DateF:dd/MM/yyyy} {doc.Tim}";
        var hdrH = Math.Max(16f, g.MeasureString(hdrLine, subFont, (int)bounds.Width).Height + 2f);
        g.DrawString(hdrLine, subFont, Brushes.Black, new RectangleF(bounds.Left, y, bounds.Width, hdrH), center);
        y += hdrH + 2f;
        g.DrawString($"Client: {doc.Raison}", subFont, Brushes.Black, bounds.Left, y);
        y += 16f;
        g.DrawLine(pen, bounds.Left, y, bounds.Right, y);
        y += 6f;

        float amountColW = narrow ? 58f : 72f;
        float leftColW = Math.Max(80f, bounds.Width - amountColW);
        foreach (var l in lines)
        {
            var leftText = $"{l.Nomp} ({l.Qv:0.##}x{l.Pv:0.00})";
            var itemH = Math.Max(16f, g.MeasureString(leftText, subFont, (int)leftColW).Height + 2f);
            g.DrawString(leftText, subFont, Brushes.Black, new RectangleF(bounds.Left, y, leftColW, itemH));
            g.DrawString($"{l.Mont:0.00}", boldSub, Brushes.Black, new RectangleF(bounds.Right - amountColW, y, amountColW, 16), right);
            y += itemH + 2f;
        }

        y += 4f;
        g.DrawLine(pen, bounds.Left, y, bounds.Right, y);
        y += 8f;
        g.DrawString($"TOTAL  : {doc.Mont:0.00} DA", titleFont, Brushes.Black, bounds.Left, y); y += 20f;
        if (doc.Rms > 0) { g.DrawString($"Remise : {doc.Rms:0.00} DA", subFont, Brushes.Black, bounds.Left, y); y += 16f; }
        g.DrawString($"Versé  : {doc.Vers:0.00} DA   Reste: {doc.Rest:0.00} DA", subFont, Brushes.Black, bounds.Left, y);
        y += 22f;

        if (!string.IsNullOrWhiteSpace(doc.Ref))
        {
            BarcodeRenderer.DrawBarcode(g, doc.Ref, new RectangleF(bounds.Left + 18, y, bounds.Width - 36, 34), BarcodeSymbology.Code128);
            y += 38f;
        }
        g.DrawString("Merci de votre visite !", subFont, Brushes.DimGray, new RectangleF(bounds.Left, y, bounds.Width, 16), center);
    }

    private static PrintDocument BuildPrintDocument(string docName, PrintOptions opts, string? preferredPrinter)
    {
        var printDoc = new PrintDocument { DocumentName = docName };
        if (!string.IsNullOrWhiteSpace(preferredPrinter))
            printDoc.PrinterSettings.PrinterName = preferredPrinter;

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
        return printDoc;
    }

    /// <summary>When set, intercepts PrintService preview/print calls and exports directly to this PDF file via Microsoft Print to PDF.</summary>
    internal static string? PdfCapturePath { get; set; }

    private static void ShowPreviewDialog(PrintDocument doc, IWin32Window? owner)
    {
        if (!string.IsNullOrWhiteSpace(PdfCapturePath))
        {
            var dir = Path.GetDirectoryName(PdfCapturePath);
            if (!string.IsNullOrWhiteSpace(dir)) Directory.CreateDirectory(dir);
            doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
            doc.PrinterSettings.PrintToFile = true;
            doc.PrinterSettings.PrintFileName = PdfCapturePath;
            doc.PrintController = new StandardPrintController();
            doc.Print();
            return;
        }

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

internal static class AmountToWordsHelper
{
    private static readonly string[] Units =
        ["zéro", "un", "deux", "trois", "quatre", "cinq", "six", "sept", "huit", "neuf",
         "dix", "onze", "douze", "treize", "quatorze", "quinze", "seize", "dix-sept", "dix-huit", "dix-neuf"];

    private static readonly string[] Tens =
        ["", "dix", "vingt", "trente", "quarante", "cinquante", "soixante", "soixante", "quatre-vingt", "quatre-vingt"];

    public static string ToFrenchDinars(decimal amount)
    {
        long dinars = (long)Math.Truncate(Math.Abs(amount));
        int centimes = (int)Math.Round((Math.Abs(amount) - dinars) * 100m);
        var sb = new StringBuilder();
        sb.Append(NumberToFrench(dinars)).Append(dinars <= 1 ? " Dinar Algérien" : " Dinars Algériens");
        if (centimes > 0)
            sb.Append(" et ").Append(NumberToFrench(centimes)).Append(centimes == 1 ? " Centime" : " Centimes");
        return sb.ToString();
    }

    private static string NumberToFrench(long n)
    {
        if (n < 20) return Units[n];
        if (n < 100)
        {
            long t = n / 10, u = n % 10;
            if (t == 7 || t == 9) return $"{Tens[t]}-{(u == 1 && t == 7 ? "et-onze" : Units[10 + u])}";
            if (u == 0) return t == 8 ? "quatre-vingts" : Tens[t];
            if (u == 1 && t != 8) return $"{Tens[t]} et un";
            return $"{Tens[t]}-{Units[u]}";
        }
        if (n < 1000)
        {
            long h = n / 100, r = n % 100;
            var pfx = h == 1 ? "cent" : $"{Units[h]} cent" + (r == 0 ? "s" : "");
            return r == 0 ? pfx : $"{pfx} {NumberToFrench(r)}";
        }
        if (n < 1_000_000)
        {
            long k = n / 1000, r = n % 1000;
            var pfx = k == 1 ? "mille" : $"{NumberToFrench(k)} mille";
            return r == 0 ? pfx : $"{pfx} {NumberToFrench(r)}";
        }
        long m = n / 1_000_000, rem = n % 1_000_000;
        var mpfx = $"{NumberToFrench(m)} {(m == 1 ? "million" : "millions")}";
        return rem == 0 ? mpfx : $"{mpfx} {NumberToFrench(rem)}";
    }
}
