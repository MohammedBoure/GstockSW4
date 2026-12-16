using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;

namespace GStockSW4.Views.Pages;

public partial class PageFournisseurs : UserControl
{
    private readonly StatisticsRepository _statsRepo = new();
    private string _mode = "Clients";

    public PageFournisseurs()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        dbgrd1.AutoGenerateColumns = false;
        Load += async (_, _) => await RefreshAsync();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode) await RefreshAsync();
        };

        search.TextChanged += async (_, _) => await RefreshAsync();
        AdvLUEdit195.TextChanged += async (_, _) => await RefreshAsync();
        AdvMetroButton70.Click += async (_, _) => await RefreshAsync();

        G1.Click += async (_, _) => { _mode = "Clients"; await RefreshAsync(); };
        AdvShapeButton62.Click += async (_, _) => { _mode = "Clients"; await RefreshAsync(); };
        G2.Click += async (_, _) => { _mode = "Fournisseurs"; await RefreshAsync(); };
        AdvShapeButton63.Click += async (_, _) => { _mode = "Fournisseurs"; await RefreshAsync(); };
        G3.Click += async (_, _) => { _mode = "Camions"; await RefreshAsync(); };
        AdvShapeButton65.Click += async (_, _) => { _mode = "Camions"; await RefreshAsync(); };

        dbgrd1.SelectionChanged += (_, _) => PreviewSelected();

        AdvGlowButton131.Click += (_, _) => NavigationService.Instance.ShowModalForm("ClientManagementForm", FindForm(), true);
        AdvGlowButton132.Click += (_, _) => NavigationService.Instance.ShowModalForm("SupplierManagementForm", FindForm(), true);
        AdvGlowButton133.Click += (_, _) => NavigationService.Instance.ShowModalForm("TruckManagementForm", FindForm(), true);
    }

    private async Task RefreshAsync()
    {
        try
        {
            var q = !string.IsNullOrWhiteSpace(search.Text) ? search.Text : AdvLUEdit195.Text;
            var rows = await _statsRepo.GetCreditOverviewAsync(_mode, q);
            dbgrd1.DataSource = rows.ToList();

            var withCredit = rows.Where(r => r.Cred > 0).ToList();
            edt2.Text = rows.Sum(r => r.Cred).ToString("0.00", CultureInfo.InvariantCulture);
            edt3.Text = withCredit.Count.ToString(CultureInfo.InvariantCulture);
        }
        catch { }
    }

    private void PreviewSelected()
    {
        if (dbgrd1.CurrentRow?.DataBoundItem is not CreditOverviewRow row) return;
        AdvLUEdit196.Text = row.Mon.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit197.Text = row.Ver.ToString("0.00", CultureInfo.InvariantCulture);
    }
}
