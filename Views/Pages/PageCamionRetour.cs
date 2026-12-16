using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;
using GStockSW4.Views.Forms;

namespace GStockSW4.Views.Pages;

public partial class PageCamionRetour : UserControl
{
    private readonly TruckLoadingRepository _loadingRepo = new();
    private readonly TruckRepository _truckRepo = new();
    private readonly BindingList<TruckSoldLine> _soldLines = [];
    private readonly BindingList<TruckReturnLine> _returnLines = [];

    private TruckLoadingDocument? _current;

    public PageCamionRetour()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        DBGrid7.AutoGenerateColumns = false;
        DBGrid17.AutoGenerateColumns = false;
        DBAdvGrid5.AutoGenerateColumns = false;
        DBAdvGrid6.AutoGenerateColumns = false;
        DBGrid7.DataSource = _soldLines;
        DBGrid17.DataSource = _returnLines;

        AdvGlowButton11.Click += async (_, _) => await PickLoadingSlipAsync(returnedOnly: false);
        AdvGlowButton10.Click += async (_, _) => await PickLoadingSlipAsync(returnedOnly: true);

        DBGrid7.SelectionChanged += (_, _) => LoadSelectedSoldLine();
        DBGrid17.SelectionChanged += (_, _) => LoadSelectedReturnLine();

        BitBtn36.Click += (_, _) => MoveSelectedSoldToReturn();
        AdvGlowButton108.Click += (_, _) => UpdateSelectedReturnLine();
        BitBtn37.Click += (_, _) => RestoreSelectedReturnToSold();

        ToggleSwitch13.CheckedChanged += (_, _) => { if (ToggleSwitch13.Checked) Edit124.Text = Edit103.Text; };
        ToggleSwitch17.CheckedChanged += (_, _) => { if (ToggleSwitch17.Checked) Edit124.Text = Edit103.Text; };

        btn3.Click += async (_, _) => await PostTruckPaymentAsync();
        btn5.Click += async (_, _) => await PostTruckCreditAsync();

        BitBtn38.Click += async (_, _) => await CompleteReturnAsync();
        BitBtn39.Click += async (_, _) => await CompleteReturnAsync();
        AdvGlowButton62.Click += (_, _) => ResetForm();
    }

    private async Task PickLoadingSlipAsync(bool returnedOnly)
    {
        string? nmrFc = null;
        if (returnedOnly)
        {
            using var dlg = new ReturnSlipListForm();
            if (dlg.ShowDialog(FindForm()) == DialogResult.OK)
                nmrFc = dlg.SelectedLoading?.NmrFc;
        }
        else
        {
            using var dlg = new LoadingSlipListForm();
            if (dlg.ShowDialog(FindForm()) == DialogResult.OK)
                nmrFc = dlg.SelectedLoading?.NmrFc;
        }

        if (!string.IsNullOrEmpty(nmrFc))
        {
            await LoadLoadingForReturnAsync(nmrFc);
        }
    }

    private async Task LoadLoadingForReturnAsync(string nmrFc)
    {
        _current = await _loadingRepo.GetLoadingByNumberAsync(nmrFc);
        if (_current == null) return;

        var sold = await _loadingRepo.GetSoldLinesAsync(nmrFc);
        var ret = await _loadingRepo.GetReturnLinesAsync(nmrFc);
        var exp = await _loadingRepo.GetExpensesAsync(nmrFc);

        _soldLines.Clear();
        foreach (var s in sold) _soldLines.Add(s);

        _returnLines.Clear();
        foreach (var r in ret) _returnLines.Add(r);

        Edit107.Text = _current.Idca;
        Edit105.Text = _current.Driver;
        Edit109.Text = _current.Matricule;
        Edit102.Text = _current.Ref;
        DateTimePicker5.Value = _current.DateFc == default ? DateTime.Today : _current.DateFc;

        Edit121.Text = (exp?.Remise ?? 0m).ToString("0.00", CultureInfo.InvariantCulture);
        Edit120.Text = (exp?.Gaz ?? 0m).ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit135.Text = (exp?.Repas ?? 0m).ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit136.Text = (exp?.Piece ?? 0m).ToString("0.00", CultureInfo.InvariantCulture);
        Edit122.Text = (exp?.Pane ?? 0m).ToString("0.00", CultureInfo.InvariantCulture);
        Edit123.Text = (exp?.Divers ?? 0m).ToString("0.00", CultureInfo.InvariantCulture);
        Edit124.Text = _current.Vers.ToString("0.00", CultureInfo.InvariantCulture);

        RecalculateTotals();
        await RefreshTruckLedgerAsync();
    }

    private async Task RefreshTruckLedgerAsync()
    {
        if (_current == null || string.IsNullOrWhiteSpace(_current.Idca)) return;
        try
        {
            var movements = await _truckRepo.GetCreditsAsync(_current.Idca);
            DBAdvGrid5.DataSource = movements.Where(m => m.Ver > 0).ToList();
            DBAdvGrid6.DataSource = movements.Where(m => m.Res > 0 || m.Mon > 0).ToList();
        }
        catch { }
    }

    private void LoadSelectedSoldLine()
    {
        if (DBGrid7.CurrentRow?.DataBoundItem is not TruckSoldLine s) return;
        GradientLabel141.Text = s.Nompt;
        Edit50.Text = s.Idref;
        Edit61.Text = s.Qt.ToString("0.##", CultureInfo.InvariantCulture);
        Edit127.Text = s.Ut.ToString(CultureInfo.InvariantCulture);
        Edit63.Text = s.Pt.ToString("0.00", CultureInfo.InvariantCulture);
    }

    private void LoadSelectedReturnLine()
    {
        if (DBGrid17.CurrentRow?.DataBoundItem is not TruckReturnLine r) return;
        GradientLabel307.Text = r.Nompr;
        Edit64.Text = r.Idref;
        Edit100.Text = r.Qr.ToString("0.##", CultureInfo.InvariantCulture);
        Edit128.Text = r.Ur.ToString("0.##", CultureInfo.InvariantCulture);
        AdvLUEdit10.Text = r.Pr.ToString("0.00", CultureInfo.InvariantCulture);
    }

    private void MoveSelectedSoldToReturn()
    {
        if (_current == null || DBGrid7.CurrentRow?.DataBoundItem is not TruckSoldLine s) return;
        var qr = Math.Clamp(ParseDbl(Edit61.Text, s.Qt), 0, s.Qt);
        if (qr <= 0) return;

        var pr = ParseDec(Edit63.Text);
        if (pr <= 0) pr = s.Pt;

        _returnLines.Add(new TruckReturnLine
        {
            Nbrr = _returnLines.Count + 1,
            NmrFc = _current.NmrFc,
            Idref = s.Idref,
            Nompr = s.Nompt,
            Pr = pr,
            Pa = s.Pa,
            Qr = qr,
            Ur = ParseDbl(Edit127.Text),
            Montr = Math.Round(pr * (decimal)qr, 2)
        });

        s.Qt = Math.Max(0, s.Qt - qr);
        if (s.Qt == 0)
            _soldLines.Remove(s);
        else
            s.Montt = Math.Round(s.Pt * (decimal)s.Qt, 2);

        DBGrid7.Refresh();
        RecalculateTotals();
    }

    private void UpdateSelectedReturnLine()
    {
        if (DBGrid17.CurrentRow?.DataBoundItem is not TruckReturnLine r) return;
        r.Qr = ParseDbl(Edit100.Text, r.Qr);
        r.Ur = ParseDbl(Edit128.Text);
        r.Pr = ParseDec(AdvLUEdit10.Text);
        r.Montr = Math.Round(r.Pr * (decimal)(r.Qr + r.Ur), 2);
        DBGrid17.Refresh();
        RecalculateTotals();
    }

    private void RestoreSelectedReturnToSold()
    {
        if (_current == null || DBGrid17.CurrentRow?.DataBoundItem is not TruckReturnLine r) return;
        var sold = _soldLines.FirstOrDefault(s => string.Equals(s.Idref, r.Idref, StringComparison.OrdinalIgnoreCase));
        if (sold != null)
        {
            sold.Qt += r.Qr;
            sold.Montt = Math.Round(sold.Pt * (decimal)sold.Qt, 2);
        }
        else
        {
            _soldLines.Add(new TruckSoldLine
            {
                Nbrt = _soldLines.Count + 1,
                NmrFc = _current.NmrFc,
                Idref = r.Idref,
                Nompt = r.Nompr,
                Pt = r.Pr,
                Pa = r.Pa,
                Qt = r.Qr,
                Ut = (int)r.Ur,
                Montt = Math.Round(r.Pr * (decimal)r.Qr, 2)
            });
        }

        _returnLines.Remove(r);
        DBGrid7.Refresh();
        RecalculateTotals();
    }

    private TruckExpense ReadExpenseInputs() => new()
    {
        Remise = ParseDec(Edit121.Text),
        Gaz = ParseDec(Edit120.Text),
        Repas = ParseDec(AdvLUEdit135.Text),
        Piece = ParseDec(AdvLUEdit136.Text),
        Pane = ParseDec(Edit122.Text),
        Divers = ParseDec(Edit123.Text)
    };

    private void RecalculateTotals()
    {
        var soldTotal = _soldLines.Sum(s => s.Montt);
        var exp = ReadExpenseInputs();
        var net = Math.Max(0m, soldTotal - exp.TotalFrais);
        Edit103.Text = net.ToString("0.00", CultureInfo.InvariantCulture);
        if (ToggleSwitch13.Checked || ToggleSwitch17.Checked)
            Edit124.Text = Edit103.Text;
    }

    private async Task PostTruckPaymentAsync()
    {
        if (_current == null) return;
        var amt = ParseDec(AdvLUEdit21.Text);
        if (amt <= 0) return;
        await _truckRepo.AddPaymentAsync(_current.Idca, amt, "Espèce", AdvLUEdit26.Text, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        AdvLUEdit21.Text = "0.00";
        AdvLUEdit26.Text = string.Empty;
        await RefreshTruckLedgerAsync();
    }

    private async Task PostTruckCreditAsync()
    {
        if (_current == null) return;
        var amt = ParseDec(AdvLUEdit22.Text);
        if (amt <= 0) return;
        await _truckRepo.AddManualCreditAsync(_current.Idca, amt, "Camion", AdvLUEdit143.Text, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        AdvLUEdit22.Text = "0.00";
        AdvLUEdit143.Text = string.Empty;
        await RefreshTruckLedgerAsync();
    }

    private async Task CompleteReturnAsync()
    {
        if (_current == null)
        {
            MessageBox.Show("Veuillez sélectionner un bon de chargement.", "Retour Camion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var exp = ReadExpenseInputs();
        var vers = ParseDec(Edit124.Text);
        await _loadingRepo.CompleteReturnAsync(
            _current.NmrFc,
            _soldLines.ToList(),
            _returnLines.ToList(),
            exp,
            vers,
            SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");

        SuccessMessageForm.ShowMessage($"Retour du bon {_current.Ref} validé.", FindForm());
        await LoadLoadingForReturnAsync(_current.NmrFc);
    }

    private void ResetForm()
    {
        _current = null;
        _soldLines.Clear();
        _returnLines.Clear();
        Edit103.Text = "0.00";
        Edit124.Text = "0.00";
    }

    private static decimal ParseDec(string s) =>
        decimal.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;

    private static double ParseDbl(string s, double fallback = 0) =>
        double.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : fallback;
}
