using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class ProductPriceQtyEditForm : Form
{
    private readonly ProductRepository _repo = new();
    private Product? _product;

    public ProductPriceQtyEditForm()
    {
        InitializeComponent();
        WireEvents();
    }

    public void LoadProduct(Product product)
    {
        _product = product;
        GradientLabel21.Text = $"    {product.Desi}    ";
        Edit14.Text = product.Pa.ToString("0.00", CultureInfo.InvariantCulture);
        Edit135.Text = product.Pch.ToString("0.00", CultureInfo.InvariantCulture);
        Edit16.Text = product.Qt.ToString("0.##", CultureInfo.InvariantCulture);
        Edit143.Text = product.U.ToString("0.##", CultureInfo.InvariantCulture);
    }

    private void WireEvents()
    {
        KeyPreview = true;
        BitBtn2.Click += async (_, _) => await SaveAsync();
        BitBtn26.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };
        KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.F1)
            {
                await SaveAsync();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        };
    }

    private async Task SaveAsync()
    {
        if (_product == null) return;
        _product.Pa = ParseDec(Edit14.Text);
        _product.Pch = ParseDec(Edit135.Text);
        _product.Qt = ParseDbl(Edit16.Text);
        _product.U = ParseDbl(Edit143.Text);

        await _repo.UpdateAsync(_product, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        SuccessMessageForm.ShowMessage("Produit mis à jour.", this);
        DialogResult = DialogResult.OK;
        Close();
    }

    private static decimal ParseDec(string s) =>
        decimal.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;

    private static double ParseDbl(string s) =>
        double.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0;
}
