using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;

namespace GStockSW4.Views.Forms;

public partial class BarcodeTicketPrintForm : Form
{
    private readonly ProductRepository _prodRepo = new();
    private Product? _product;
    private bool _boldTitle = true;
    private StringAlignment _align = StringAlignment.Center;

    public BarcodeTicketPrintForm()
    {
        InitializeComponent();
        WireEvents();
    }

    public void LoadProduct(Product product)
    {
        _product = product;
        GradientLabel224.Text = $"Tickets : {product.Desi}";
        Memo3.Text = product.Desi;
        if (product.Datexp.HasValue)
            Memo2.Text = $"EXP: {product.Datexp:dd/MM/yyyy}";
        RefreshLivePreviews();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        foreach (var size in new[] { "8", "9", "10", "11", "12", "14", "16" })
        {
            LUCombo1.Items.Add(size);
            Edit1.Items.Add(size);
        }
        LUCombo1.Text = "10";
        Edit1.Text = "9";

        Load += async (_, _) => await EnsureProductLoadedAndPreviewAsync();

        AdvMetroButton12.Click += (_, _) => { _boldTitle = true; RefreshLivePreviews(); };
        AdvMetroButton13.Click += (_, _) => { _boldTitle = false; RefreshLivePreviews(); };

        AdvMetroButton8.Click += (_, _) => { _align = StringAlignment.Near; RefreshLivePreviews(); };
        AdvMetroButton6.Click += (_, _) => { _align = StringAlignment.Center; RefreshLivePreviews(); };
        AdvMetroButton7.Click += (_, _) => { _align = StringAlignment.Far; RefreshLivePreviews(); };

        Memo3.TextChanged += (_, _) => RefreshLivePreviews();
        Memo1.TextChanged += (_, _) => RefreshLivePreviews();
        Memo2.TextChanged += (_, _) => RefreshLivePreviews();
        LUCombo1.TextChanged += (_, _) => RefreshLivePreviews();
        Edit1.TextChanged += (_, _) => RefreshLivePreviews();

        AdvGlowButton1.Click += (_, _) => PickProduct();
        // Eye buttons -> PrintPreviewDialog; Printer buttons -> Direct print
        btn1.Click += async (_, _) => await PrintTicketAsync(TicketSize.Small4x2, directPrint: false);
        btn4.Click += async (_, _) => await PrintTicketAsync(TicketSize.Small4x2, directPrint: true);
        btn2.Click += async (_, _) => await PrintTicketAsync(TicketSize.Medium5x3, directPrint: false);
        btn5.Click += async (_, _) => await PrintTicketAsync(TicketSize.Medium5x3, directPrint: true);
        btn3.Click += async (_, _) => await PrintTicketAsync(TicketSize.Large58x43, directPrint: false);
        btn6.Click += async (_, _) => await PrintTicketAsync(TicketSize.Large58x43, directPrint: true);

        BitBtn5.Click += (_, _) =>
        {
            LUCombo1.Text = "10";
            Edit1.Text = "9";
            Memo1.Text = string.Empty;
            Memo2.Text = string.Empty;
            Memo3.Text = _product?.Desi ?? string.Empty;
            _boldTitle = true;
            _align = StringAlignment.Center;
            RefreshLivePreviews();
        };
        Image29.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task EnsureProductLoadedAndPreviewAsync()
    {
        if (_product == null)
        {
            try
            {
                var all = await _prodRepo.GetAllAsync();
                if (all.Count > 0)
                    LoadProduct(all[0]);
                else
                    RefreshLivePreviews();
            }
            catch
            {
                RefreshLivePreviews();
            }
        }
        else
        {
            RefreshLivePreviews();
        }
    }

    private void RefreshLivePreviews()
    {
        var title = !string.IsNullOrWhiteSpace(Memo3.Text)
            ? Memo3.Text
            : (_product?.Desi ?? "PRODUIT EXEMPLE");
        var code = !string.IsNullOrWhiteSpace(_product?.Barcod)
            ? _product.Barcod
            : (!string.IsNullOrWhiteSpace(_product?.Idref) ? _product.Idref : "6130001122334");
        var price = _product != null ? (_product.Pch > 0 ? _product.Pch : _product.Pu) : 150m;
        float fontSize = float.TryParse(LUCombo1.Text, out var f) ? f : 10f;
        float compSize = float.TryParse(Edit1.Text, out var cf) ? cf : 9f;

        frxPreview1.PreviewImage = BarcodeRenderer.RenderTicketBitmap(
            title, code, price, TicketSize.Small4x2, fontSize, _boldTitle, _align, Memo1.Text, Memo2.Text, BarcodeSymbology.Auto, compSize);
        frxPreview2.PreviewImage = BarcodeRenderer.RenderTicketBitmap(
            title, code, price, TicketSize.Medium5x3, fontSize, _boldTitle, _align, Memo1.Text, Memo2.Text, BarcodeSymbology.Auto, compSize);
        frxPreview3.PreviewImage = BarcodeRenderer.RenderTicketBitmap(
            title, code, price, TicketSize.Large58x43, fontSize, _boldTitle, _align, Memo1.Text, Memo2.Text, BarcodeSymbology.Auto, compSize);
    }

    private void PickProduct()
    {
        using var dlg = new ProductListForm();
        if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SelectedProduct != null)
        {
            LoadProduct(dlg.SelectedProduct);
        }
    }

    private async Task PrintTicketAsync(TicketSize size, bool directPrint)
    {
        if (_product == null)
        {
            var all = await _prodRepo.GetAllAsync();
            _product = all.FirstOrDefault();
            if (_product == null)
            {
                PickProduct();
                if (_product == null) return;
            }
        }

        var fontSize = float.TryParse(LUCombo1.Text, out var f) ? f : 10f;
        var compSize = float.TryParse(Edit1.Text, out var cf) ? cf : 9f;
        var title = !string.IsNullOrWhiteSpace(Memo3.Text) ? Memo3.Text : _product.Desi;
        PrintService.PrintBarcodeTicket(
            _product, size, title, fontSize, _boldTitle, _align, this,
            Memo1.Text, Memo2.Text, BarcodeSymbology.Auto, compSize, directPrint);
    }
}
