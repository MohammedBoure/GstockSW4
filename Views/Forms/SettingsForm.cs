using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class SettingsForm : Form
{
    private readonly SettingsRepository _repo = new();
    private AppSettings _settings = new();

    public SettingsForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        Load += async (_, _) => await LoadSettingsAsync();
        BitBtn27.Click += async (_, _) => await SaveSettingsAsync();
        AdvMetroButton1.Click += (_, _) => Close();
        BTNNON.Click += (_, _) =>
            MessageBox.Show("Action protégée : utilisez l'outil d'administration SQL pour réinitialiser la base.", "Sécurité", MessageBoxButtons.OK, MessageBoxIcon.Information);
        AdvGlowButton1.Click += (_, _) =>
            MessageBox.Show("Action protégée : utilisez l'outil d'administration SQL pour réinitialiser la base.", "Sécurité", MessageBoxButtons.OK, MessageBoxIcon.Information);

        var btnHwMcp = new Button
        {
            Text = "Matériel POS & MCP...",
            Location = new Point(14, 10),
            Size = new Size(168, 28),
            BackColor = Color.FromArgb(30, 92, 148),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnHwMcp.FlatAppearance.BorderSize = 0;
        btnHwMcp.Click += (_, _) =>
        {
            using var dlg = new HardwareAndMcpSettingsForm();
            dlg.ShowDialog(this);
        };
        Controls.Add(btnHwMcp);
        btnHwMcp.BringToFront();

        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task LoadSettingsAsync()
    {
        try
        {
            _settings = await _repo.GetSettingsAsync() ?? new AppSettings { Id = 1 };
            etva.Text = _settings.Tva.ToString(CultureInfo.InvariantCulture);
            eremise.Text = _settings.Remise.ToString(CultureInfo.InvariantCulture);
            etmbn.Text = _settings.Tmb.ToString(CultureInfo.InvariantCulture);
            DBAdvLUEdit1.Text = _settings.Refcode;
            DBAdvLUEdit2.Text = _settings.Cbcode;
            DBAdvLUEdit3.Text = _settings.Refachat;

            tsver.Checked = _settings.Ver == "1";
            tdest.Checked = _settings.Dest == "1";
            tminus.Checked = _settings.Minus == "1";
            tsave.Checked = _settings.Sav == "1";
            tsref.Checked = !string.IsNullOrEmpty(_settings.Refcode);
            tscb.Checked = !string.IsNullOrEmpty(_settings.Cbcode);
            tsrefa.Checked = !string.IsNullOrEmpty(_settings.Refachat);

            ARSW.Checked = _settings.Arfr;
            FRSW.Checked = !_settings.Arfr;
        }
        catch { }
    }

    private async Task SaveSettingsAsync()
    {
        _settings.Tva = int.TryParse(etva.Text, out var tva) ? Math.Clamp(tva, 0, 100) : 19;
        _settings.Remise = int.TryParse(eremise.Text, out var rem) ? Math.Clamp(rem, 0, 100) : 0;
        _settings.Tmb = int.TryParse(etmbn.Text, out var tmb) ? Math.Max(0, tmb) : 0;
        _settings.Refcode = DBAdvLUEdit1.Text.Trim();
        _settings.Cbcode = DBAdvLUEdit2.Text.Trim();
        _settings.Refachat = DBAdvLUEdit3.Text.Trim();
        _settings.Ver = tsver.Checked ? "1" : "0";
        _settings.Dest = tdest.Checked ? "1" : "0";
        _settings.Minus = tminus.Checked ? "1" : "0";
        _settings.Sav = tsave.Checked ? "1" : "0";
        _settings.Arfr = ARSW.Checked;

        await _repo.SaveSettingsAsync(_settings);
        await SessionService.Instance.ReloadSettingsAsync();
        SuccessMessageForm.ShowMessage("Paramètres enregistrés avec succès.", this);
    }
}
