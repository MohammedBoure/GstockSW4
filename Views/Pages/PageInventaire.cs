using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;

namespace GStockSW4.Views.Pages;

public partial class PageInventaire : UserControl
{
    private readonly StatisticsRepository _repo = new();
    private DateTime _from = DateTime.Today;
    private DateTime _to = DateTime.Today;

    public PageInventaire()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        DatePicker1.Value = DateTime.Today;
        DatePicker2.Value = DateTime.Today;

        Load += async (_, _) => await RefreshAsync();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode) await RefreshAsync();
        };

        AdvGlowButton96.Click += async (_, _) => await SetRangeAsync(DateTime.Today, DateTime.Today);
        AdvGlowButton130.Click += async (_, _) => await SetRangeAsync(DateTime.Today.AddDays(-1), DateTime.Today.AddDays(-1));
        AdvGlowButton107.Click += async (_, _) => await SetRangeAsync(DateTime.Today.AddDays(-7), DateTime.Today);
        AdvGlowButton95.Click += async (_, _) => await SetRangeAsync(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), DateTime.Today);
        AdvGlowButton98.Click += async (_, _) => await SetRangeAsync(new DateTime(DateTime.Today.Year, 1, 1), DateTime.Today);
        AdvGlowButton97.Click += async (_, _) => await SetRangeAsync(DatePicker1.Value.Date, DatePicker2.Value.Date);

        var monthButtons = new[] { M1, M2, M3, M4, M5, M6, M7, M8, M9, M10, M11, M12 };
        for (var m = 0; m < monthButtons.Length; m++)
        {
            var monthNumber = m + 1;
            monthButtons[m].Click += async (_, _) =>
            {
                var start = new DateTime(DateTime.Today.Year, monthNumber, 1);
                var end = start.AddMonths(1).AddDays(-1);
                await SetRangeAsync(start, end);
            };
        }

        var dayButtons = new (GStockSW4.Controls.GlowButton Btn, DayOfWeek Dow)[]
        {
            (D1, DayOfWeek.Sunday), (D2, DayOfWeek.Monday), (D3, DayOfWeek.Tuesday),
            (D4, DayOfWeek.Wednesday), (D5, DayOfWeek.Thursday), (D6, DayOfWeek.Friday), (D7, DayOfWeek.Saturday)
        };
        foreach (var (btn, dow) in dayButtons)
        {
            btn.Click += async (_, _) =>
            {
                var d = DateTime.Today;
                while (d.DayOfWeek != dow) d = d.AddDays(-1);
                await SetRangeAsync(d, d);
            };
        }
    }

    private async Task SetRangeAsync(DateTime from, DateTime to)
    {
        _from = from;
        _to = to;
        DatePicker1.Value = from;
        DatePicker2.Value = to;
        await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        try
        {
            var s = await _repo.GetFinancialSummaryAsync(_from, _to);
            Edit62.Text = s.TotalVente.ToString("0.00", CultureInfo.InvariantCulture);
            Edit43.Text = s.TotalAchat.ToString("0.00", CultureInfo.InvariantCulture);
            Edit41.Text = s.Difference.ToString("0.00", CultureInfo.InvariantCulture);
            AdvLUEdit50.Text = s.ChargesFixe.ToString("0.00", CultureInfo.InvariantCulture);
            AdvLUEdit61.Text = s.FraisDepenses.ToString("0.00", CultureInfo.InvariantCulture);
            Edit141.Text = s.PerteProcas.ToString("0.00", CultureInfo.InvariantCulture);
            Edit46.Text = s.Benefice.ToString("0.00", CultureInfo.InvariantCulture);
            Edit142.Text = s.BeneficeNet.ToString("0.00", CultureInfo.InvariantCulture);
        }
        catch { }
    }
}
