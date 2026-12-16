using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Pages;

public partial class PagePrixCasse : UserControl
{
    private readonly ProductRepository _prodRepo = new();
    private readonly PromoCasseRepository _procasRepo = new();

    private Product? _selectedProduct;
    private DateTime? _from = DateTime.Today;
    private DateTime? _to = DateTime.Today;

    public PagePrixCasse()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        DBGrid19.AutoGenerateColumns = false;
        DBGrid8.AutoGenerateColumns = false;

        LUCombo3.Items.Clear();
        LUCombo3.Items.AddRange(["Casse", "Promo"]);
        LUCombo3.Text = "Casse";

        LUCombo2.Items.Clear();
        LUCombo2.Items.AddRange(["Tous", "Casse", "Promo"]);
        LUCombo2.Text = "Tous";

        Load += async (_, _) => await RefreshAllAsync();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode) await RefreshAllAsync();
        };

        AdvLUEdit27.TextChanged += async (_, _) => await RefreshProductsAsync();
        AdvLUEdit39.TextChanged += async (_, _) => await RefreshProductsAsync();
        AdvLUEdit193.TextChanged += async (_, _) => await RefreshProductsAsync();
        AdvLUEdit194.TextChanged += async (_, _) => await RefreshProductsAsync();

        DBGrid19.SelectionChanged += (_, _) => LoadSelectedProduct();
        LUCombo2.SelectedIndexChanged += async (_, _) => await RefreshEntriesAsync();

        AdvGlowButton77.Click += async (_, _) =>
        {
            _from = DateTime.Today;
            _to = DateTime.Today;
            await RefreshEntriesAsync();
        };
        AdvGlowButton78.Click += async (_, _) =>
        {
            _from = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            _to = DateTime.Today;
            await RefreshEntriesAsync();
        };
        AdvGlowButton93.Click += async (_, _) =>
        {
            _from = DP1.Value.Date;
            _to = DP2.Value.Date;
            await RefreshEntriesAsync();
        };

        BitBtn15.Click += async (_, _) => await ApplyEntryAsync();
        BitBtn35.Click += async (_, _) => await CancelOrDeleteEntryAsync();
    }

    private async Task RefreshAllAsync()
    {
        DP1.Value = DateTime.Today;
        DP2.Value = DateTime.Today;
        await RefreshProductsAsync();
        await RefreshEntriesAsync();
    }

    private async Task RefreshProductsAsync()
    {
        try
        {
            var query = !string.IsNullOrWhiteSpace(AdvLUEdit27.Text) ? AdvLUEdit27.Text
                      : !string.IsNullOrWhiteSpace(AdvLUEdit39.Text) ? AdvLUEdit39.Text
                      : !string.IsNullOrWhiteSpace(AdvLUEdit193.Text) ? AdvLUEdit193.Text
                      : AdvLUEdit194.Text;
            var rows = await _prodRepo.GetAllAsync(query);
            DBGrid19.DataSource = rows.ToList();
        }
        catch { }
    }

    private async Task RefreshEntriesAsync()
    {
        try
        {
            var entries = await _procasRepo.GetAllAsync(_from, _to, LUCombo2.Text);
            DBGrid8.DataSource = entries.ToList();
            GradientLabel163.Text = $"{entries.Sum(x => x.Los):0.00} DA";
        }
        catch { }
    }

    private void LoadSelectedProduct()
    {
        if (DBGrid19.CurrentRow?.DataBoundItem is not Product p) return;
        _selectedProduct = p;
        GradientLabel153.Text = p.Desi;
        Edit51.Text = p.Idref;
        Edit57.Text = "1";
        Edit56.Text = "0";
        AdvLUEdit29.Text = p.Pa.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit28.Text = LUCombo3.Text == "Promo"
            ? p.Pu.ToString("0.00", CultureInfo.InvariantCulture)
            : "0.00";
    }

    private async Task ApplyEntryAsync()
    {
        if (_selectedProduct == null)
        {
            MessageBox.Show("Veuillez sélectionner un produit.", "Promo & Casse", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var qpc = Math.Max(0, (int)ParseDbl(Edit57.Text, 1));
        var upc = Math.Max(0, (int)ParseDbl(Edit56.Text, 0));
        if (qpc == 0 && upc == 0)
        {
            MessageBox.Show("Veuillez saisir une quantité.", "Promo & Casse", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var entry = new PromoCasseEntry
        {
            Typ = string.IsNullOrWhiteSpace(LUCombo3.Text) ? "Casse" : LUCombo3.Text.Trim(),
            Idref = _selectedProduct.Idref,
            Nomp = _selectedProduct.Desi,
            DatePc = DateTime.Today,
            Qpc = qpc,
            Upc = upc,
            Pa = ParseDec(AdvLUEdit29.Text),
            Ppc = ParseDec(AdvLUEdit28.Text)
        };

        await _procasRepo.AddAsync(entry, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        SuccessMessageForm.ShowMessage($"{entry.Typ} enregistré avec succès.", FindForm());
        await RefreshProductsAsync();
        await RefreshEntriesAsync();
    }

    private async Task CancelOrDeleteEntryAsync()
    {
        if (DBGrid8.CurrentRow?.DataBoundItem is PromoCasseEntry entry &&
            QuestionMessageForm.Ask($"Annuler l'enregistrement '{entry.Nomp}' et restaurer le stock ?", FindForm()) == DialogResult.Yes)
        {
            await _procasRepo.DeleteAsync(entry.Idpc, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
            await RefreshProductsAsync();
            await RefreshEntriesAsync();
            return;
        }

        Edit57.Text = "0";
        Edit56.Text = "0";
        AdvLUEdit28.Text = "0.00";
    }

    private static decimal ParseDec(string s) =>
        decimal.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;

    private static double ParseDbl(string s, double fallback = 0) =>
        double.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : fallback;
}
