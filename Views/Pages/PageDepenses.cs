using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Views.Forms;

namespace GStockSW4.Views.Pages;

public partial class PageDepenses : UserControl
{
    private readonly StatisticsRepository _repo = new();
    private PeriodFinancialSummary _lastSummary = new();
    private DateTime _from = DateTime.Today;
    private DateTime _to = DateTime.Today;

    public PageDepenses()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        DatePicker11.Value = DateTime.Today;
        DatePicker12.Value = DateTime.Today;

        Load += async (_, _) => await RefreshAsync();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode) await RefreshAsync();
        };

        AdvGlowButton109.Click += async (_, _) => { _from = DateTime.Today; _to = DateTime.Today; await RefreshAsync(); };
        AdvGlowButton28.Click += async (_, _) => { _from = DateTime.Today.AddDays(-1); _to = DateTime.Today.AddDays(-1); await RefreshAsync(); };
        AdvGlowButton51.Click += async (_, _) => { _from = DateTime.Today.AddDays(-7); _to = DateTime.Today; await RefreshAsync(); };
        AdvGlowButton111.Click += async (_, _) => { _from = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); _to = DateTime.Today; await RefreshAsync(); };
        AdvGlowButton86.Click += async (_, _) => { _from = DatePicker11.Value.Date; _to = DatePicker12.Value.Date; await RefreshAsync(); };
        AdvGlowButton15.Click += async (_, _) => { _from = DatePicker11.Value.Date; _to = DatePicker12.Value.Date; await RefreshAsync(); };

        AdvMetroButton71.Click += (_, _) =>
        {
            using var dlg = new TotalReceiptDetailForm();
            dlg.LoadSummary(_lastSummary);
            dlg.ShowDialog(FindForm());
        };
        AdvMetroButton72.Click += (_, _) =>
        {
            using var dlg = new TotalDiscountDetailForm();
            dlg.LoadSummary(_lastSummary);
            dlg.ShowDialog(FindForm());
        };
        AdvMetroButton74.Click += async (_, _) =>
        {
            using var dlg = new ExpensesForm();
            dlg.ShowDialog(FindForm());
            await RefreshAsync();
        };
        AdvMetroButton73.Click += async (_, _) =>
        {
            using var dlg = new FixedExpensesRecupForm();
            dlg.ShowDialog(FindForm());
            await RefreshAsync();
        };
    }

    private async Task RefreshAsync()
    {
        try
        {
            var s = await _repo.GetFinancialSummaryAsync(_from, _to);
            _lastSummary = s;

            AdvLUEdit48.Text = s.TotalVente.ToString("0.00", CultureInfo.InvariantCulture);
            AdvLUEdit69.Text = s.RecetteNet.ToString("0.00", CultureInfo.InvariantCulture);
            AdvLUEdit71.Text = s.NetMoinsDepenses.ToString("0.00", CultureInfo.InvariantCulture);
            AdvLUEdit111.Text = s.FraisDepenses.ToString("0.00", CultureInfo.InvariantCulture);
            AdvLUEdit113.Text = s.ChargesFixe.ToString("0.00", CultureInfo.InvariantCulture);
            AdvLUEdit175.Text = s.RemiseTotal.ToString("0.00", CultureInfo.InvariantCulture);
            AdvLUEdit67.Text = s.CreditsEntrants.ToString("0.00", CultureInfo.InvariantCulture);
            AdvLUEdit174.Text = s.CreditsSortants.ToString("0.00", CultureInfo.InvariantCulture);
            AdvLUEdit182.Text = s.TvaVente.ToString("0.00", CultureInfo.InvariantCulture);
            AdvLUEdit183.Text = s.TvaAchat.ToString("0.00", CultureInfo.InvariantCulture);
            AdvLUEdit198.Text = s.AvoirTotal.ToString("0.00", CultureInfo.InvariantCulture);
            AdvLUEdit116.Text = s.Benefice.ToString("0.00", CultureInfo.InvariantCulture);
            AdvLUEdit119.Text = s.BeneficeNet.ToString("0.00", CultureInfo.InvariantCulture);
        }
        catch { }
    }
}
