using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class TruckManagementForm : Form
{
    private readonly TruckRepository _repo = new();
    private Truck? _current;

    public TruckManagementForm()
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
            var first = list.FirstOrDefault();
            if (first != null) await SelectTruckAsync(first);
        };

        AdvMetroButton5.Click += async (_, _) =>
        {
            using var dlg = new TruckListForm();
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SelectedTruck != null)
                await SelectTruckAsync(dlg.SelectedTruck);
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
            using var dlg = new TruckEditorForm();
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SavedTruck != null)
                await SelectTruckAsync(dlg.SavedTruck);
        };

        AdvGlowButton13.Click += async (_, _) =>
        {
            if (_current == null) return;
            using var dlg = new TruckEditorForm();
            dlg.LoadForEdit(_current);
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SavedTruck != null)
                await SelectTruckAsync(dlg.SavedTruck);
        };

        btn1.Click += async (_, _) => await DeleteCurrentTruckAsync();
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

    private async Task SelectTruckAsync(Truck t)
    {
        _current = t;
        Edit3.Text = t.Idca;
        Lbl7.Text = string.IsNullOrWhiteSpace(t.Driver) ? t.Matricule : $"{t.Driver} ({t.Matricule})";
        await RefreshBalanceAndLedgerAsync();
    }

    private async Task RefreshBalanceAndLedgerAsync()
    {
        if (_current == null) return;
        try
        {
            var bal = await _repo.GetBalanceSummaryAsync(_current.Idca);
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
                var rows = await _repo.GetCreditsAsync(_current.Idca, onlyPayments: true);
                DBGrid1.DataSource = rows.ToList();
            }
            else
            {
                var rows = await _repo.GetCreditsAsync(_current.Idca, onlyManualCredits: true);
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

        await _repo.AddPaymentAsync(_current.Idca, amount, RzComboBox1.Text, Edit1.Text, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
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

        await _repo.AddManualCreditAsync(_current.Idca, amount, RzComboBox1.Text, Edit1.Text, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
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

        await _repo.DeleteCreditMovementAsync(mv.Idcr, _current.Idca);
        await RefreshBalanceAndLedgerAsync();
    }

    private async Task DeleteCurrentTruckAsync()
    {
        if (_current == null) return;
        if (QuestionMessageForm.Ask($"Voulez-vous supprimer le camion '{_current.Driver}' ?", this) != DialogResult.Yes)
            return;

        await _repo.DeleteAsync(_current.Idca, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        var list = await _repo.GetAllAsync();
        var next = list.FirstOrDefault();
        if (next != null) await SelectTruckAsync(next);
        else
        {
            _current = null;
            Edit3.Text = "0000";
            Lbl7.Text = "------";
        }
    }
}
