using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;

namespace GStockSW4.Views.Pages;

public partial class PageStatsProduits : UserControl
{
    private readonly ProductRepository _prodRepo = new();
    private readonly StatisticsRepository _statsRepo = new();

    public PageStatsProduits()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        DBGrid9.AutoGenerateColumns = false;
        Load += async (_, _) => await RefreshAsync();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode) await RefreshAsync();
        };

        AdvLUEdit2.TextChanged += async (_, _) => await RefreshProductsAsync();
        AdvMetroButton23.Click += async (_, _) => await RefreshAsync();
        DBGrid9.SelectionChanged += async (_, _) => await LoadSelectedStatsAsync();
        AdvGlowButton91.Click += async (_, _) => await LoadSelectedStatsAsync();
        AdvGlowButton90.Click += async (_, _) => await LoadSelectedStatsAsync();
    }

    private async Task RefreshAsync()
    {
        await RefreshProductsAsync();
        await LoadTopProductsAsync();
    }

    private async Task RefreshProductsAsync()
    {
        try
        {
            var rows = await _prodRepo.GetAllAsync(AdvLUEdit2.Text);
            DBGrid9.DataSource = rows.ToList();
        }
        catch { }
    }

    private async Task LoadTopProductsAsync()
    {
        try
        {
            var topSold = await _statsRepo.GetTopSoldProductAsync();
            if (topSold != null)
            {
                AdvLUEdit14.Text = topSold.Desi;
                AdvLUEdit15.Text = topSold.SoldQty.ToString("0.##", CultureInfo.InvariantCulture);
            }

            var topBought = await _statsRepo.GetTopBoughtProductAsync();
            if (topBought != null)
            {
                AdvLUEdit17.Text = topBought.Desi;
                AdvLUEdit16.Text = topBought.BoughtQty.ToString("0.##", CultureInfo.InvariantCulture);
            }
        }
        catch { }
    }

    private async Task LoadSelectedStatsAsync()
    {
        if (DBGrid9.CurrentRow?.DataBoundItem is not Product p) return;
        try
        {
            var stats = await _statsRepo.GetProductStatsAsync(p.Idref);
            Edit88.Text = stats.SoldQty.ToString("0.##", CultureInfo.InvariantCulture);
            Edit70.Text = stats.SoldAmount.ToString("0.00", CultureInfo.InvariantCulture);
            Edit133.Text = stats.BoughtQty.ToString("0.##", CultureInfo.InvariantCulture);
            Edit132.Text = stats.BoughtAmount.ToString("0.00", CultureInfo.InvariantCulture);
        }
        catch { }
    }
}
