using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;

namespace GStockSW4.Views.Forms;

public partial class BarcodeTicketPrintAltForm : Form
{
    private readonly ProductRepository _prodRepo = new();
    private Product? _product;

    public BarcodeTicketPrintAltForm()
    {
        InitializeComponent();
        WireEvents();
    }

    public void LoadProduct(Product product)
    {
        _product = product;
        Label1.Text = $"    Ticket : {product.Desi}    ";
        RefreshPreviews();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        Load += async (_, _) =>
        {
            if (_product == null)
            {
                try
                {
                    var all = await _prodRepo.GetAllAsync();
                    if (all.Count > 0) _product = all[0];
                }
                catch { }
            }
            RefreshPreviews();
        };

        AdvGlowButton1.Click += async (_, _) => await PrintTicketAsync(TicketSize.Small4x2, directPrint: false);
        btn6.Click += async (_, _) => await PrintTicketAsync(TicketSize.Small4x2, directPrint: true);
        AdvGlowButton2.Click += async (_, _) => await PrintTicketAsync(TicketSize.Medium5x3, directPrint: false);
        btn4.Click += async (_, _) => await PrintTicketAsync(TicketSize.Medium5x3, directPrint: true);
        AdvGlowButton3.Click += async (_, _) => await PrintTicketAsync(TicketSize.Large58x43, directPrint: false);
        btn5.Click += async (_, _) => await PrintTicketAsync(TicketSize.Large58x43, directPrint: true);
        AdvShapeButton4.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private void RefreshPreviews()
    {
        var title = _product?.Desi ?? "PRODUIT EXEMPLE";
        var code = !string.IsNullOrWhiteSpace(_product?.Barcod)
            ? _product.Barcod
            : (!string.IsNullOrWhiteSpace(_product?.Idref) ? _product.Idref : "6130001122334");
        var price = _product != null ? (_product.Pch > 0 ? _product.Pch : _product.Pu) : 150m;

        frxPreview1.PreviewImage = BarcodeRenderer.RenderTicketBitmap(title, code, price, TicketSize.Small4x2);
        frxPreview2.PreviewImage = BarcodeRenderer.RenderTicketBitmap(title, code, price, TicketSize.Medium5x3);
        frxPreview3.PreviewImage = BarcodeRenderer.RenderTicketBitmap(title, code, price, TicketSize.Large58x43);
        frxPreview4.PreviewImage = BarcodeRenderer.RenderTicketBitmap(title, code, price, TicketSize.Small4x2);
        frxPreview5.PreviewImage = BarcodeRenderer.RenderTicketBitmap(title, code, price, TicketSize.Medium5x3);
        frxPreview6.PreviewImage = BarcodeRenderer.RenderTicketBitmap(title, code, price, TicketSize.Large58x43);
    }

    private async Task PrintTicketAsync(TicketSize size, bool directPrint)
    {
        if (_product == null)
        {
            var all = await _prodRepo.GetAllAsync();
            _product = all.FirstOrDefault();
            if (_product == null)
            {
                using var dlg = new ProductListForm();
                if (dlg.ShowDialog(this) != DialogResult.OK || dlg.SelectedProduct == null) return;
                _product = dlg.SelectedProduct;
            }
        }

        PrintService.PrintBarcodeTicket(_product, size, owner: this, directPrint: directPrint);
    }
}
