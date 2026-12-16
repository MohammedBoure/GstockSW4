using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class ExpensesForm : Form
{
    private readonly ExpenseRepository _repo = new();

    public ExpensesForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        DBGrid5.AutoGenerateColumns = false;
        DateTimePicker1.Value = DateTime.Today;

        Load += async (_, _) => await RefreshAsync();
        Edit38.TextChanged += async (_, _) => await RefreshAsync();
        AdvLUEdit110.TextChanged += async (_, _) => await RefreshAsync();
        AdvMetroButton22.Click += async (_, _) => await RefreshAsync();

        AdvLUEdit1.TextChanged += (_, _) => UpdateAmount();
        AdvLUEdit2.TextChanged += (_, _) => UpdateAmount();

        AdvGlowButton85.Click += async (_, _) => await AddAsync();
        AdvGlowButton86.Click += async (_, _) => await DeleteSelectedAsync();
        BitBtn11.Click += (_, _) => ResetInputs();

        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task RefreshAsync()
    {
        try
        {
            var q = !string.IsNullOrWhiteSpace(Edit38.Text) ? Edit38.Text : AdvLUEdit110.Text;
            var rows = await _repo.GetExpensesAsync(null, null, q);
            DBGrid5.DataSource = rows.ToList();
            lb.Text = rows.Count.ToString(CultureInfo.InvariantCulture);
            tot.Text = $"{rows.Sum(x => x.Mon):0.00} DA";
        }
        catch { }
    }

    private void UpdateAmount()
    {
        var qte = ParseDbl(AdvLUEdit1.Text, 1);
        var prix = ParseDec(AdvLUEdit2.Text);
        AdvLUEdit49.Text = Math.Round((decimal)qte * prix, 2).ToString("0.00", CultureInfo.InvariantCulture);
    }

    private async Task AddAsync()
    {
        var desi = AdvLUEdit48.Text.Trim();
        var qte = ParseDbl(AdvLUEdit1.Text, 1);
        var prix = ParseDec(AdvLUEdit2.Text);
        if (string.IsNullOrEmpty(desi) || prix <= 0m) return;

        await _repo.AddExpenseAsync(new ExpenseEntry
        {
            Desi = desi,
            Typ = "Dépense",
            Dat = DateTimePicker1.Value.Date,
            Qte = qte,
            Prix = prix
        }, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");

        ResetInputs();
        await RefreshAsync();
    }

    private async Task DeleteSelectedAsync()
    {
        if (DBGrid5.CurrentRow?.DataBoundItem is not ExpenseEntry item) return;
        if (QuestionMessageForm.Ask($"Supprimer la dépense '{item.Desi}' ?", this) != DialogResult.Yes)
            return;

        await _repo.DeleteExpenseAsync(item.Id, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        await RefreshAsync();
    }

    private void ResetInputs()
    {
        AdvLUEdit48.Text = string.Empty;
        AdvLUEdit1.Text = "1";
        AdvLUEdit2.Text = "0.00";
        AdvLUEdit49.Text = "0.00";
    }

    private static decimal ParseDec(string s) =>
        decimal.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;

    private static double ParseDbl(string s, double fallback = 0) =>
        double.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : fallback;
}
