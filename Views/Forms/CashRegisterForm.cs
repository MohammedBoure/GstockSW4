using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class CashRegisterForm : Form
{
    private readonly CashRegisterRepository _repo = new();
    private DateTime? _from = DateTime.Today;
    private DateTime? _to = DateTime.Today;

    public CashRegisterForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        DBGrid1.AutoGenerateColumns = false;

        ComboBox4.Items.Clear();
        ComboBox4.Items.AddRange(["Tous", "Entrée", "Sortie"]);
        ComboBox4.Text = "Tous";

        Load += async (_, _) => await InitializeAsync();
        ComboBox4.SelectedIndexChanged += async (_, _) => await RefreshGridAsync();
        ComboBox1.SelectedIndexChanged += async (_, _) => await RefreshGridAsync();
        Edit38.TextChanged += async (_, _) => await RefreshGridAsync();
        AdvLUEdit9.TextChanged += async (_, _) => await RefreshGridAsync();

        AdvGlowButton109.Click += async (_, _) => { _from = DateTime.Today; _to = DateTime.Today; await RefreshGridAsync(); };
        AdvGlowButton4.Click += async (_, _) => { _from = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); _to = DateTime.Today; await RefreshGridAsync(); };
        AdvGlowButton86.Click += async (_, _) => { _from = DatePicker11.Value.Date; _to = DatePicker12.Value.Date; await RefreshGridAsync(); };

        AdvGlowButton1.Click += (_, _) =>
        {
            Panel5.Visible = true;
            Panel6.Visible = false;
            Panel5.BringToFront();
        };
        AdvGlowButton2.Click += (_, _) =>
        {
            Panel6.Visible = true;
            Panel5.Visible = false;
            Panel6.BringToFront();
        };

        BitBtn1.Click += async (_, _) => await AddEntryAsync(isOutflow: false);
        BitBtn4.Click += async (_, _) => await AddEntryAsync(isOutflow: true);
        BitBtn2.Click += async (_, _) => await DeleteSelectedAsync();

        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task InitializeAsync()
    {
        DatePicker11.Value = DateTime.Today;
        DatePicker12.Value = DateTime.Today;

        try
        {
            var types = await _repo.GetTypesAsync();
            ComboBox1.Items.Clear();
            ComboBox1.Items.Add("Tous");
            foreach (var t in types) ComboBox1.Items.Add(t);
            ComboBox1.Text = "Tous";

            ComboBox2.Items.Clear();
            ComboBox3.Items.Clear();
            foreach (var t in types)
            {
                ComboBox2.Items.Add(t);
                ComboBox3.Items.Add(t);
            }
            ComboBox2.Text = "Apport";
            ComboBox3.Text = "Retrait";
        }
        catch { }

        await RefreshGridAsync();
    }

    private async Task RefreshGridAsync()
    {
        try
        {
            var q = !string.IsNullOrWhiteSpace(Edit38.Text) ? Edit38.Text : AdvLUEdit9.Text;
            var entries = await _repo.GetEntriesAsync(_from, _to, ComboBox4.Text, ComboBox1.Text, q);
            DBGrid1.DataSource = entries.ToList();
            GradientLabel18.Text = $"Total : {entries.Sum(x => x.Mon):0.00} DA";
        }
        catch { }
    }

    private async Task AddEntryAsync(bool isOutflow)
    {
        var rawAmt = isOutflow ? ParseDec(AdvLUEdit2.Text) : ParseDec(Edit3.Text);
        if (rawAmt <= 0m) return;

        var typ = isOutflow
            ? (string.IsNullOrWhiteSpace(ComboBox3.Text) ? "Sortie" : ComboBox3.Text.Trim())
            : (string.IsNullOrWhiteSpace(ComboBox2.Text) ? "Entrée" : ComboBox2.Text.Trim());
        var tex = isOutflow ? AdvLUEdit1.Text.Trim() : Edit2.Text.Trim();

        await _repo.AddEntryAsync(new CashEntry
        {
            Nm = SessionService.Instance.CurrentUser?.Nom ?? "ADMIN",
            Typ = typ,
            Mon = isOutflow ? -rawAmt : rawAmt,
            Tex = tex,
            Dat = DateTime.Today
        }, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");

        if (isOutflow)
        {
            AdvLUEdit2.Text = "0.00";
            AdvLUEdit1.Text = string.Empty;
        }
        else
        {
            Edit3.Text = "0.00";
            Edit2.Text = string.Empty;
        }

        await RefreshGridAsync();
    }

    private async Task DeleteSelectedAsync()
    {
        if (DBGrid1.CurrentRow?.DataBoundItem is not CashEntry entry) return;
        if (QuestionMessageForm.Ask($"Supprimer l'opération caisse '{entry.Tex}' ({entry.Mon:0.00} DA) ?", this) != DialogResult.Yes)
            return;

        await _repo.DeleteEntryAsync(entry.Id, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        await RefreshGridAsync();
    }

    private static decimal ParseDec(string s) =>
        decimal.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;
}
