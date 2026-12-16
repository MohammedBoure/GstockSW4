using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;

namespace GStockSW4.Views.Pages;

public partial class PageStatsClients : UserControl
{
    private readonly StatisticsRepository _statsRepo = new();

    public PageStatsClients()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        DBAdvGrid1.AutoGenerateColumns = false;
        Load += async (_, _) => await RefreshClientsAsync();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode) await RefreshClientsAsync();
        };

        AdvLUEdit64.TextChanged += async (_, _) => await RefreshClientsAsync();
        DBAdvGrid1.SelectionChanged += (_, _) => ShowSelectedClientStats();

        AdvGlowButton99.Click += async (_, _) => await RefreshClientsAsync();
        AdvGlowButton101.Click += async (_, _) =>
        {
            try
            {
                DBAdvGrid1.DataSource = (await _statsRepo.GetTopClientsAsync(5)).ToList();
            }
            catch { }
        };
    }

    private async Task RefreshClientsAsync()
    {
        try
        {
            var rows = await _statsRepo.GetCreditOverviewAsync("Clients", AdvLUEdit64.Text);
            DBAdvGrid1.DataSource = rows.ToList();
        }
        catch { }
    }

    private void ShowSelectedClientStats()
    {
        if (DBAdvGrid1.CurrentRow?.DataBoundItem is not CreditOverviewRow c) return;
        AdvLUEdit65.Text = c.Mon.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit66.Text = c.Ver.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit68.Text = c.Cred.ToString("0.00", CultureInfo.InvariantCulture);
    }
}
