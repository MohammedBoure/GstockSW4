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

        AdvMetroButton12.Click += (_, _) => _boldTitle = true;
        AdvMetroButton13.Click += (_, _) => _boldTitle = false;

        AdvMetroButton8.Click += (_, _) => _align = StringAlignment.Near;
        AdvMetroButton6.Click += (_, _) => _align = StringAlignment.Center;
        AdvMetroButton7.Click += (_, _) => _align = StringAlignment.Far;

        AdvGlowButton1.Click += (_, _) => PickProduct();
        btn1.Click += async (_, _) => await PrintTicketAsync(TicketSize.Small4x2);
        btn4.Click += async (_, _) => await PrintTicketAsync(TicketSize.Small4x2);
        btn2.Click += async (_, _) => await PrintTicketAsync(TicketSize.Medium5x3);
        btn5.Click += async (_, _) => await PrintTicketAsync(TicketSize.Medium5x3);
        btn3.Click += async (_, _) => await PrintTicketAsync(TicketSize.Large58x43);
        btn6.Click += async (_, _) => await PrintTicketAsync(TicketSize.Large58x43);

        BitBtn5.Click += (_, _) =>
        {
            LUCombo1.Text = "10";
            Edit1.Text = "9";
            _boldTitle = true;
            _align = StringAlignment.Center;
        };
        Image29.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private void PickProduct()
    {
        using var dlg = new ProductListForm();
        if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SelectedProduct != null)
        {
            LoadProduct(dlg.SelectedProduct);
        }
    }

    private async Task PrintTicketAsync(TicketSize size)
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
        PrintService.PrintBarcodeTicket(_product, size, _product.Desi, fontSize, _boldTitle, _align, this);
    }
}
