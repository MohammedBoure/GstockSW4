using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class SupplierManagementForm : Form
{
    private readonly SupplierRepository _repo = new();
    private Supplier? _current;

    public SupplierManagementForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        DBGrid1.AutoGenerateColumns = false;
        DBGrid2.AutoGenerateColumns = false;

        Load += async (_, _) =>
        {
            SwitchToPaymentsView();
            var list = await _repo.GetAllAsync();
            var first = list.FirstOrDefault(s => s.Nfour == "0001") ?? list.FirstOrDefault();
            if (first != null) await SelectSupplierAsync(first);
        };

        AdvMetroButton5.Click += async (_, _) =>
        {
            using var dlg = new SupplierListForm();
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SelectedSupplier != null)
                await SelectSupplierAsync(dlg.SelectedSupplier);
        };

        verb.Click += async (_, _) =>
        {
            SwitchToPaymentsView();
            await RefreshLedgerAsync();
        };
        creb.Click += async (_, _) =>
        {
            SwitchToCreditsView();
            await RefreshLedgerAsync();
        };

        btn3.Click += async (_, _) => await AddPaymentAsync();
        btn5.Click += async (_, _) => await AddManualCreditAsync();
        BitBtn1.Click += async (_, _) => await DeleteSelectedMovementAsync();

        AdvGlowButton18.Click += async (_, _) => { DP1.Value = DateTime.Today; DP2.Value = DateTime.Today; await RefreshLedgerAsync(); };
        AdvGlowButton19.Click += async (_, _) => { DP1.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); DP2.Value = DateTime.Today; await RefreshLedgerAsync(); };
        AdvGlowButton20.Click += async (_, _) => { DP1.Value = new DateTime(DateTime.Today.Year, 1, 1); DP2.Value = DateTime.Today; await RefreshLedgerAsync(); };
        AdvGlowButton21.Click += async (_, _) => await RefreshLedgerAsync();

        AdvGlowButton1.Click += async (_, _) =>
        {
            using var dlg = new SupplierEditorForm();
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SavedSupplier != null)
                await SelectSupplierAsync(dlg.SavedSupplier);
        };

        AdvGlowButton13.Click += async (_, _) =>
        {
            if (_current == null) return;
            using var dlg = new SupplierEditorForm();
            dlg.LoadForEdit(_current);
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SavedSupplier != null)
                await SelectSupplierAsync(dlg.SavedSupplier);
        };

        btn1.Click += async (_, _) => await DeleteCurrentSupplierAsync();
        AdvGlowButton5.Click += (_, _) => Close();
    }

    private void SwitchToPaymentsView()
    {
        DBGrid1.Visible = true;
        DBGrid2.Visible = false;
        DBGrid1.BringToFront();
        edt5.Visible = true;
        btn3.Visible = true;
        edt5.BringToFront();
        btn3.BringToFront();
        edt6.Visible = false;
        btn5.Visible = false;
    }

    private void SwitchToCreditsView()
    {
        DBGrid2.Visible = true;
        DBGrid1.Visible = false;
        DBGrid2.BringToFront();
        edt6.Visible = true;
        btn5.Visible = true;
        edt6.BringToFront();
        btn5.BringToFront();
        edt5.Visible = false;
        btn3.Visible = false;
    }

    private async Task SelectSupplierAsync(Supplier s)
    {
        _current = s;
        Edit3.Text = s.Nfour;
        Lbl7.Text = s.Raison;
        await RefreshBalanceAndLedgerAsync();
    }

    private async Task RefreshBalanceAndLedgerAsync()
    {
        if (_current == null) return;
        try
        {
            var bal = await _repo.GetBalanceSummaryAsync(_current.Nfour);
            edt2.Text = (bal.Montant + bal.ManualCredit).ToString("0.00", CultureInfo.InvariantCulture);
            edt3.Text = bal.Verse.ToString("0.00", CultureInfo.InvariantCulture);
            edt4.Text = bal.Credit.ToString("0.00", CultureInfo.InvariantCulture);
            await RefreshLedgerAsync();
        }
        catch { }
    }

    private async Task RefreshLedgerAsync()
    {
        if (_current == null) return;
        try
        {
            if (DBGrid1.Visible)
            {
                var rows = await _repo.GetCreditsAsync(_current.Nfour, onlyPayments: true);
                DBGrid1.DataSource = rows.ToList();
            }
            else
            {
                var rows = await _repo.GetCreditsAsync(_current.Nfour, onlyManualCredits: true);
                DBGrid2.DataSource = rows.ToList();
            }
        }
        catch { }
    }

    private async Task AddPaymentAsync()
    {
        if (_current == null) return;
        if (!decimal.TryParse(edt5.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var amount) || amount <= 0)
            return;

        await _repo.AddPaymentAsync(_current.Nfour, amount, RzComboBox1.Text, Edit1.Text, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        edt5.Text = "0.00";
        Edit1.Text = string.Empty;
        await RefreshBalanceAndLedgerAsync();
        SuccessMessageForm.ShowMessage("Versement enregistré.", this);
    }

    private async Task AddManualCreditAsync()
    {
        if (_current == null) return;
        if (!decimal.TryParse(edt6.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var amount) || amount <= 0)
            return;

        await _repo.AddManualCreditAsync(_current.Nfour, amount, RzComboBox1.Text, Edit1.Text, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        edt6.Text = "0.00";
        Edit1.Text = string.Empty;
        await RefreshBalanceAndLedgerAsync();
        SuccessMessageForm.ShowMessage("Crédit enregistré.", this);
    }

    private async Task DeleteSelectedMovementAsync()
    {
        if (_current == null) return;
        var grid = DBGrid1.Visible ? DBGrid1 : DBGrid2;
        if (grid.CurrentRow?.DataBoundItem is not CreditMovement mv) return;
        if (QuestionMessageForm.Ask("Supprimer ce mouvement ?", this) != DialogResult.Yes) return;

        await _repo.DeleteCreditMovementAsync(mv.Idcr, _current.Nfour);
        await RefreshBalanceAndLedgerAsync();
    }

    private async Task DeleteCurrentSupplierAsync()
    {
        if (_current == null) return;
        if (_current.Nfour == "0001")
        {
            MessageBox.Show("Ce fournisseur système est protégé.", "Fournisseur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (QuestionMessageForm.Ask($"Voulez-vous supprimer le fournisseur '{_current.Raison}' ?", this) != DialogResult.Yes)
            return;

        await _repo.DeleteAsync(_current.Nfour, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        var list = await _repo.GetAllAsync();
        var next = list.FirstOrDefault();
        if (next != null) await SelectSupplierAsync(next);
    }
}
