using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Models;
using GStockSW4.Services;

namespace GStockSW4.Views.Dialogs;

/// <summary>
/// Hardware-bound license activation dialog showing the Machine ID and verifying signed GS4- keys.
/// </summary>
public sealed class ActivationForm : Form
{
    private readonly Label _lblBanner = new();
    private readonly Label _lblDetails = new();
    private readonly TextBox _txtMachineId = new();
    private readonly TextBox _txtLicenseKey = new();
    private readonly Button _btnActivate = new();

    public ActivationForm()
    {
        Text = "Activation de Licence — GStockSW4";
        ClientSize = new Size(560, 355);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.FromArgb(245, 248, 252);
        Font = new Font("Segoe UI", 9.5f);
        KeyPreview = true;

        BuildUi();
        Load += async (_, _) => await RefreshStatusAsync();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private void BuildUi()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.FromArgb(21, 98, 163), Padding = new Padding(16, 10, 16, 8) };
        _lblBanner.Dock = DockStyle.Fill;
        _lblBanner.ForeColor = Color.White;
        _lblBanner.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        _lblBanner.Text = "Activation & Licence — GStockSW4";
        _lblBanner.UseMnemonic = false;
        _lblBanner.TextAlign = ContentAlignment.MiddleLeft;
        header.Controls.Add(_lblBanner);

        _lblDetails.Location = new Point(18, 68);
        _lblDetails.Size = new Size(524, 38);
        _lblDetails.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

        var lblMachine = new Label { Text = "Code Machine (à envoyer au fournisseur) :", Location = new Point(18, 114), Size = new Size(340, 22), Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
        _txtMachineId.Name = "txtMachineId";
        _txtMachineId.Location = new Point(18, 138);
        _txtMachineId.Size = new Size(416, 28);
        _txtMachineId.ReadOnly = true;
        _txtMachineId.Font = new Font("Consolas", 11f, FontStyle.Bold);
        _txtMachineId.BackColor = Color.White;

        var btnCopyMachine = new Button
        {
            Text = "Copier",
            Location = new Point(442, 137),
            Size = new Size(100, 30),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(45, 152, 218),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnCopyMachine.Click += (_, _) =>
        {
            if (!string.IsNullOrWhiteSpace(_txtMachineId.Text))
            {
                Clipboard.SetText(_txtMachineId.Text);
                MessageBox.Show("Code Machine copié.", "Copie", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        };

        var lblKey = new Label { Text = "Clé d'activation (GS4-...) :", Location = new Point(18, 178), Size = new Size(300, 22), Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
        _txtLicenseKey.Name = "txtLicenseKey";
        _txtLicenseKey.Location = new Point(18, 202);
        _txtLicenseKey.Size = new Size(416, 68);
        _txtLicenseKey.Multiline = true;
        _txtLicenseKey.Font = new Font("Consolas", 9.5f);
        _txtLicenseKey.BackColor = Color.White;

        var btnPasteKey = new Button
        {
            Text = "Coller",
            Location = new Point(442, 202),
            Size = new Size(100, 32),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White
        };
        btnPasteKey.Click += (_, _) => { if (Clipboard.ContainsText()) _txtLicenseKey.Text = Clipboard.GetText().Trim(); };

        _btnActivate.Name = "btnActivate";
        _btnActivate.Text = "Activer maintenant | تفعيل";
        _btnActivate.Location = new Point(18, 290);
        _btnActivate.Size = new Size(360, 42);
        _btnActivate.FlatStyle = FlatStyle.Flat;
        _btnActivate.BackColor = Color.FromArgb(39, 174, 96);
        _btnActivate.ForeColor = Color.White;
        _btnActivate.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        _btnActivate.Cursor = Cursors.Hand;
        _btnActivate.Click += async (_, _) => await ActivateKeyAsync();

        var btnClose = new Button
        {
            Text = "Fermer (ESC)",
            Location = new Point(388, 290),
            Size = new Size(154, 42),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(225, 232, 240),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };
        btnClose.Click += (_, _) => Close();

        Controls.AddRange([
            btnClose, _btnActivate, btnPasteKey, _txtLicenseKey, lblKey,
            btnCopyMachine, _txtMachineId, lblMachine, _lblDetails, header
        ]);
    }

    private async Task RefreshStatusAsync()
    {
        var st = await LicenseService.Instance.EvaluateAsync();
        _txtMachineId.Text = st.MachineId;
        if (!string.IsNullOrWhiteSpace(st.ActivationCode))
            _txtLicenseKey.Text = st.ActivationCode;

        _lblDetails.Text = st.Message;
        _lblDetails.ForeColor = st.State switch
        {
            LicenseState.Activated => Color.FromArgb(20, 120, 65),
            LicenseState.Trial => Color.FromArgb(21, 98, 163),
            _ => Color.Crimson
        };
    }

    private async Task ActivateKeyAsync()
    {
        var key = _txtLicenseKey.Text.Trim();
        if (string.IsNullOrEmpty(key))
        {
            MessageBox.Show("Veuillez saisir la clé d'activation.", "Licence", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var (ok, msg) = await LicenseService.Instance.ActivateAsync(key);
        if (!ok)
        {
            MessageBox.Show(msg, "Clé invalide", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        SuccessMessageForm.ShowMessage(msg, this);
        await RefreshStatusAsync();
        DialogResult = DialogResult.OK;
        Close();
    }
}
