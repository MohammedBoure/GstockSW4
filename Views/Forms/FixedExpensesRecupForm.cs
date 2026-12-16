using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class FixedExpensesRecupForm : Form
{
    private readonly ExpenseRepository _repo = new();

    public FixedExpensesRecupForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        DBGrid20.AutoGenerateColumns = false;
        ComboBox1.Items.Clear();
        ComboBox1.Items.AddRange(["Mensuel", "Annuel", "Hebdomadaire", "Journalier"]);
        ComboBox1.Text = "Mensuel";
        AdvLUEdit1.Text = "30";

        Load += async (_, _) => await RefreshAsync();
        Edit38.TextChanged += async (_, _) => await RefreshAsync();
        AdvLUEdit110.TextChanged += async (_, _) => await RefreshAsync();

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
            var rows = await _repo.GetFixedExpensesAsync(q);
            DBGrid20.DataSource = rows.ToList();
            lb.Text = rows.Count.ToString(CultureInfo.InvariantCulture);
            tot.Text = $"{rows.Sum(x => x.Mon):0.00} DA";
        }
        catch { }
    }

    private async Task AddAsync()
    {
        var desi = AdvLUEdit48.Text.Trim();
        var mon = ParseDec(AdvLUEdit49.Text);
        if (string.IsNullOrEmpty(desi) || mon <= 0m) return;

        await _repo.AddFixedExpenseAsync(new FixedExpenseEntry
        {
            Desi = desi,
            Typ = string.IsNullOrWhiteSpace(AdvLUEdit2.Text) ? "Charge fixe" : AdvLUEdit2.Text.Trim(),
            Mon = mon,
            Pernom = string.IsNullOrWhiteSpace(ComboBox1.Text) ? "Mensuel" : ComboBox1.Text.Trim(),
            Jrso = string.IsNullOrWhiteSpace(AdvLUEdit1.Text) ? "30" : AdvLUEdit1.Text.Trim(),
            Dat = DateTime.Today
        }, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");

        ResetInputs();
        await RefreshAsync();
    }

    private async Task DeleteSelectedAsync()
    {
        if (DBGrid20.CurrentRow?.DataBoundItem is not FixedExpenseEntry item) return;
        if (QuestionMessageForm.Ask($"Supprimer la charge '{item.Desi}' ?", this) != DialogResult.Yes)
            return;

        await _repo.DeleteFixedExpenseAsync(item.Id, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        await RefreshAsync();
    }

    private void ResetInputs()
    {
        AdvLUEdit48.Text = string.Empty;
        AdvLUEdit2.Text = string.Empty;
        AdvLUEdit49.Text = "0.00";
    }

    private static decimal ParseDec(string s) =>
        decimal.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;
}
