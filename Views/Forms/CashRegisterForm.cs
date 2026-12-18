using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Services.Hardware;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class CashRegisterForm : Form
{
    private readonly CashRegisterRepository _repo = new();
    private DateTime? _from = DateTime.Today;
    private DateTime? _to = DateTime.Today;
    private LookupComboBox _cmbStation = null!;
    private GradientLabel _lblStationSummary = null!;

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

        var lblStation = GStockDialogTheme.CreateFieldLabel("Caisse (Poste)", 298, 35, 108, 24);
        lblStation.Anchor = AnchorStyles.Top;
        _cmbStation = new LookupComboBox
        {
            Name = "cmbStation",
            Location = new Point(298, 65),
            Size = new Size(108, 23),
            Anchor = AnchorStyles.Top,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold),
            ForeColor = SystemColors.WindowText
        };
        _cmbStation.Items.AddRange(["Toutes", "Caisse 01", "Caisse 02", "Caisse 03", "Caisse 04"]);
        _cmbStation.SelectedIndex = 0;

        _lblStationSummary = new GradientLabel
        {
            Name = "lblStationSummary",
            Location = new Point(1, 124),
            Size = new Size(645, 24),
            Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right,
            ColorFrom = Color.FromArgb(228, 240, 250),
            ColorTo = Color.FromArgb(210, 230, 246),
            ForeColor = Color.FromArgb(21, 98, 163),
            Font = UiFontStore.GetFont("Arial", 8.8f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            GradientStyle = GradientLabelStyle.FullHorizontal,
            Text = "Soldes par poste : C01: 0.00 | C02: 0.00 | C03: 0.00 | C04: 0.00"
        };
        Panel4.Controls.AddRange([lblStation, _cmbStation, _lblStationSummary]);

        DBGrid1.Top = 150;
        DBGrid1.Height = Math.Max(150, DBGrid1.Height - 26);
        if (!DBGrid1.Columns.Cast<DataGridViewColumn>().Any(c => string.Equals(c.DataPropertyName, "Ncaisse", StringComparison.OrdinalIgnoreCase)))
        {
            DBGrid1.AddColumn("colNcaisse", "Caisse", "Ncaisse", 76, DataGridViewContentAlignment.MiddleCenter);
        }

        Load += async (_, _) => await InitializeAsync();
        ComboBox4.SelectedIndexChanged += async (_, _) => await RefreshGridAsync();
        ComboBox1.SelectedIndexChanged += async (_, _) => await RefreshGridAsync();
        _cmbStation.SelectedIndexChanged += async (_, _) => await RefreshGridAsync();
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

    private int? GetSelectedStationFilter()
    {
        if (_cmbStation.SelectedIndex <= 0) return null;
        var text = _cmbStation.Text;
        var digits = new string(text.Where(char.IsDigit).ToArray());
        return int.TryParse(digits, out var n) && n >= 1 ? n : null;
    }

    private async Task RefreshGridAsync()
    {
        try
        {
            var q = !string.IsNullOrWhiteSpace(Edit38.Text) ? Edit38.Text : AdvLUEdit9.Text;
            var stationFilter = GetSelectedStationFilter();
            var entries = await _repo.GetEntriesAsync(_from, _to, ComboBox4.Text, ComboBox1.Text, q, stationFilter);
            DBGrid1.DataSource = entries.ToList();
            GradientLabel18.Text = stationFilter.HasValue
                ? $"C{stationFilter.Value:D2} : {entries.Sum(x => x.Mon):0.00} DA"
                : $"Total : {entries.Sum(x => x.Mon):0.00} DA";

            var stationTotals = await _repo.GetStationBalancesAsync(_from, _to);
            var map = stationTotals.ToDictionary(s => (int)s.Ncaisse, s => s.Balance);
            var shownIds = Enumerable.Range(1, 4).Concat(map.Keys).Distinct().OrderBy(x => x).ToList();
            foreach (var sid in shownIds)
            {
                var label = $"Caisse {sid:D2}";
                if (!_cmbStation.Items.Contains(label))
                    _cmbStation.Items.Add(label);
            }
            _lblStationSummary.Text = "Soldes par poste : " +
                string.Join("  |  ", shownIds.Select(sid => $"C{sid:D2}: {(map.TryGetValue(sid, out var bal) ? bal : 0m):0.00}"));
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
        var station = (short)(GetSelectedStationFilter() ?? HardwareSettings.CurrentTerminalNumber);

        await _repo.AddEntryAsync(new CashEntry
        {
            Nm = SessionService.Instance.CurrentUser?.Nom ?? "ADMIN",
            Typ = typ,
            Mon = isOutflow ? -rawAmt : rawAmt,
            Tex = tex,
            Dat = DateTime.Today,
            Ncaisse = station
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
