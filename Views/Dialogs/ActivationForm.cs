using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Models;
using GStockSW4.Services;

namespace GStockSW4.Views.Dialogs;

/// <summary>
/// Hardware-bound license activation dialog showing the Machine ID and verifying signed GS4- keys.
/// </summary>
public sealed class ActivationForm : Form
{
    private readonly Label _lblDetails = new();
    private LookupTextBox _txtMachineId = null!;
    private TextBox _txtLicenseKey = null!;
    private GlowButton _btnActivate = null!;

    public ActivationForm()
    {
        GStockDialogTheme.ApplyDialogChrome(this, "Activation & Licence — GStockSW4", 570, 368);
        BuildUi();
        Load += async (_, _) => await RefreshStatusAsync();
    }

    private void BuildUi()
    {
        var secStatus = GStockDialogTheme.CreateSectionHeader("Statut & Licence", 16, 46, 538);

        _lblDetails.Location = new Point(18, 74);
        _lblDetails.Size = new Size(534, 34);
        _lblDetails.BackColor = SystemColors.Control;
        _lblDetails.Font = UiFontStore.GetFont("Arial", 9.5f, FontStyle.Bold);
        _lblDetails.TextAlign = ContentAlignment.MiddleCenter;

        var lblMachine = GStockDialogTheme.CreateFieldLabel("Code Machine", 16, 118, 150, 26);
        _txtMachineId = GStockDialogTheme.CreateTextBox("txtMachineId", 174, 118, 268, 26, readOnly: true);
        _txtMachineId.TextAlign = HorizontalAlignment.Center;
        _txtMachineId.Font = UiFontStore.GetFont("Consolas", 10.5f, FontStyle.Bold);

        var btnCopyMachine = GStockDialogTheme.CreateButton("Copier", 450, 116, 104, 30, GStockButtonTone.Sky);
        btnCopyMachine.Click += (_, _) =>
        {
            if (!string.IsNullOrWhiteSpace(_txtMachineId.Text))
            {
                Clipboard.SetText(_txtMachineId.Text);
                SuccessMessageForm.ShowMessage("Code Machine copié dans le presse-papiers.", this);
            }
        };

        var secKey = GStockDialogTheme.CreateSectionHeader("Clé d'activation (GS4-...)", 16, 158, 538);

        var (keyBorder, keyBox) = GStockDialogTheme.CreateMultilineBox("txtLicenseKey", 16, 190, 426, 90, font: UiFontStore.GetFont("Consolas", 9.5f));
        _txtLicenseKey = keyBox;

        var btnPasteKey = GStockDialogTheme.CreateButton("Coller", 450, 190, 104, 36, GStockButtonTone.Sky);
        btnPasteKey.Click += (_, _) => { if (Clipboard.ContainsText()) _txtLicenseKey.Text = Clipboard.GetText().Trim(); };

        _btnActivate = GStockDialogTheme.CreateButton(
            "Activer maintenant | تفعيل",
            16, 300, 386, 48,
            GStockButtonTone.ConfirmGreen,
            null,
            "btnActivate");
        _btnActivate.Click += async (_, _) => await ActivateKeyAsync();

        var btnClose = GStockDialogTheme.CreateButton("Fermer (ESC)", 410, 300, 144, 48, GStockButtonTone.DangerRed);
        btnClose.Click += (_, _) => Close();

        Controls.AddRange([
            secStatus, _lblDetails, lblMachine, _txtMachineId, btnCopyMachine,
            secKey, keyBorder, btnPasteKey, _btnActivate, btnClose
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
