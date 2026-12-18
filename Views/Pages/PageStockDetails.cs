using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Views.Forms;

namespace GStockSW4.Views.Pages;

public partial class PageStockDetails : UserControl
{
    private readonly ProductRepository _prodRepo = new();
    private readonly ProductHistoryRepository _histRepo = new();
    private IReadOnlyList<Product> _allProducts = [];

    public PageStockDetails()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        DBAdvGrid3.AutoGenerateColumns = false;
        foreach (DataGridViewColumn col in DBAdvGrid3.Columns)
            if (string.IsNullOrWhiteSpace(col.HeaderText)) col.Visible = false;

        LUCombo4.Items.Clear();
        LUCombo4.Items.AddRange(["Désignation", "Référence", "Qté croissante", "Qté décroissante"]);
        LUCombo4.Text = "Désignation";

        Load += async (_, _) => await RefreshAsync();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode) await RefreshAsync();
        };

        AdvLUEdit154.TextChanged += (_, _) => ApplyFilterAndSort();
        AdvLUEdit155.TextChanged += (_, _) => ApplyFilterAndSort();
        Edit5.TextChanged += (_, _) => ApplyFilterAndSort();
        Edit24.TextChanged += (_, _) => ApplyFilterAndSort();
        LUCombo4.SelectedIndexChanged += (_, _) => ApplyFilterAndSort();

        DBAdvGrid3.SelectionChanged += async (_, _) => await LoadSelectedAuditAsync();
        AdvGlowButton123.Click += (_, _) => OpenSelectedHistory();
        AdvGlowButton120.Click += (_, _) =>
        {
            using var dlg = new PrintOperationSelectorForm();
            dlg.ShowDialog(FindForm());
        };
    }

    private async Task RefreshAsync()
    {
        try
        {
            _allProducts = await _prodRepo.GetAllAsync();
            UpdateCategorySummary();
            ApplyFilterAndSort();
        }
        catch { }
    }

    private void ApplyFilterAndSort()
    {
        var query = (!string.IsNullOrWhiteSpace(AdvLUEdit154.Text) ? AdvLUEdit154.Text
                   : !string.IsNullOrWhiteSpace(AdvLUEdit155.Text) ? AdvLUEdit155.Text
                   : !string.IsNullOrWhiteSpace(Edit5.Text) ? Edit5.Text
                   : Edit24.Text).Trim();

        IEnumerable<Product> filtered = _allProducts;
        if (!string.IsNullOrEmpty(query))
        {
            filtered = filtered.Where(p =>
                p.Desi.Contains(query, StringComparison.OrdinalIgnoreCase)
                || p.Idref.Contains(query, StringComparison.OrdinalIgnoreCase)
                || p.Barcod.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        filtered = LUCombo4.Text switch
        {
            "Référence" => filtered.OrderBy(p => p.Idref, StringComparer.OrdinalIgnoreCase),
            "Qté croissante" => filtered.OrderBy(p => p.Qt).ThenBy(p => p.U),
            "Qté décroissante" => filtered.OrderByDescending(p => p.Qt).ThenByDescending(p => p.U),
            _ => filtered.OrderBy(p => p.Desi, StringComparer.OrdinalIgnoreCase)
        };

        DBAdvGrid3.DataSource = filtered.ToList();
    }

    private void UpdateCategorySummary()
    {
        static decimal ValueOf(IEnumerable<Product> items) =>
            items.Sum(p => p.Pa * StockHelper.EffectiveQty(p.Qt, p.U, p.Qu));

        var all = _allProducts;
        var alert = all.Where(p => p.Qt <= p.Alert).ToList();
        var exp = all.Where(p => p.Exp is "1" or "O" or "OUI").ToList();
        var nonDisp = all.Where(p => p.Disp is "0" or "N" or "NON").ToList();
        var rev = all.Where(p => p.Rev is "1" or "O" or "OUI").ToList();

        GradientLabel649.Text = all.Count.ToString(CultureInfo.InvariantCulture);
        GradientLabel651.Text = ValueOf(all).ToString("0.00", CultureInfo.InvariantCulture);

        GradientLabel648.Text = alert.Count.ToString(CultureInfo.InvariantCulture);
        GradientLabel652.Text = ValueOf(alert).ToString("0.00", CultureInfo.InvariantCulture);

        GradientLabel647.Text = nonDisp.Count.ToString(CultureInfo.InvariantCulture);
        GradientLabel653.Text = ValueOf(nonDisp).ToString("0.00", CultureInfo.InvariantCulture);

        GradientLabel646.Text = exp.Count.ToString(CultureInfo.InvariantCulture);
        GradientLabel654.Text = ValueOf(exp).ToString("0.00", CultureInfo.InvariantCulture);

        GradientLabel650.Text = rev.Count.ToString(CultureInfo.InvariantCulture);
        GradientLabel655.Text = ValueOf(rev).ToString("0.00", CultureInfo.InvariantCulture);
    }

    private async Task LoadSelectedAuditAsync()
    {
        if (DBAdvGrid3.CurrentRow?.DataBoundItem is not Product p) return;
        try
        {
            var audits = await _histRepo.GetAuditHistoryAsync(p.Idref);
            if (audits.Count == 0)
            {
                GradientLabel319.Text = "-";
                GradientLabel321.Text = "-";
                GradientLabel577.Text = "-";
                GradientLabel617.Text = "-";
                return;
            }

            var a = audits[0];
            GradientLabel319.Text = a.Dayin?.ToString("dd/MM/yyyy") ?? "-";
            GradientLabel321.Text = string.IsNullOrWhiteSpace(a.Nomin) ? "-" : a.Nomin;
            GradientLabel577.Text = a.DayE?.ToString("dd/MM/yyyy") ?? "-";
            GradientLabel617.Text = string.IsNullOrWhiteSpace(a.NomE) ? "-" : a.NomE;
        }
        catch { }
    }

    private void OpenSelectedHistory()
    {
        if (DBAdvGrid3.CurrentRow?.DataBoundItem is not Product p) return;
        using var dlg = new ProductPriceHistoryForm();
        dlg.LoadProduct(p);
        dlg.ShowDialog(FindForm());
    }
}
