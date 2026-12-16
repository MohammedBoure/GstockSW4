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
    }

    private void WireEvents()
    {
        KeyPreview = true;
        AdvGlowButton1.Click += async (_, _) => await PrintTicketAsync(TicketSize.Small4x2);
        btn6.Click += async (_, _) => await PrintTicketAsync(TicketSize.Small4x2);
        AdvGlowButton2.Click += async (_, _) => await PrintTicketAsync(TicketSize.Medium5x3);
        btn4.Click += async (_, _) => await PrintTicketAsync(TicketSize.Medium5x3);
        AdvGlowButton3.Click += async (_, _) => await PrintTicketAsync(TicketSize.Large58x43);
        btn5.Click += async (_, _) => await PrintTicketAsync(TicketSize.Large58x43);
        AdvShapeButton4.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task PrintTicketAsync(TicketSize size)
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

        PrintService.PrintBarcodeTicket(_product, size, owner: this);
    }
}
