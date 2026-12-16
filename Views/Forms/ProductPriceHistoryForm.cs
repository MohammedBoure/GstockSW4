using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;

namespace GStockSW4.Views.Forms;

public partial class ProductPriceHistoryForm : Form
{
    private readonly ProductHistoryRepository _repo = new();
    private Product? _product;

    public ProductPriceHistoryForm()
    {
        InitializeComponent();
        WireEvents();
    }

    public void LoadProduct(Product product)
    {
        _product = product;
        lab1.Text = product.Desi;
        lab2.Text = product.Pa.ToString("0.00");
        lab3.Text = $"{product.Qt:0.##} ({product.U:0.##})";
        lab4.Text = product.Idref;
    }

    private void WireEvents()
    {
        KeyPreview = true;
        DBGrid4.AutoGenerateColumns = false;
        DBAdvGrid1.AutoGenerateColumns = false;
        DBAdvGrid2.AutoGenerateColumns = false;

        Load += async (_, _) => await RefreshHistoryAsync(null, null);
        AdvGlowButton1.Click += (_, _) =>
        {
            DBGrid4.Visible = true;
            DBGrid4.BringToFront();
        };
        AdvGlowButton2.Click += (_, _) =>
        {
            DBAdvGrid1.Visible = true;
            DBAdvGrid2.Visible = true;
            DBAdvGrid1.BringToFront();
            DBAdvGrid2.BringToFront();
        };
        AdvGlowButton109.Click += async (_, _) =>
        {
            var start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            await RefreshHistoryAsync(start, DateTime.Today);
        };
        AdvGlowButton51.Click += async (_, _) =>
            await RefreshHistoryAsync(DatePicker11.Value.Date, DatePicker12.Value.Date);

        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape) Close();
        };
    }

    private async Task RefreshHistoryAsync(DateTime? from, DateTime? to)
    {
        if (_product == null) return;
        try
        {
            var prices = await _repo.GetPriceHistoryAsync(_product.Idref, from, to);
            DBGrid4.DataSource = prices.ToList();
            if (prices.Count > 0)
            {
                lab2.Text = prices[0].Oldp.ToString("0.00");
                lab4.Text = prices[0].DateR.ToString("dd/MM/yyyy");
            }

            var audits = await _repo.GetAuditHistoryAsync(_product.Idref);
            DBAdvGrid1.DataSource = audits.ToList();
            DBAdvGrid2.DataSource = audits.ToList();
        }
        catch { }
    }
}
