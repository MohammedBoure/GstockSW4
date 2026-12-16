using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Services;

namespace GStockSW4.Views.Pages;

public partial class PageHome : UserControl
{
    private readonly DashboardRepository _dashboardRepo = new();

    public PageHome()
    {
        InitializeComponent();
        WireNavigation();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode && SessionService.Instance.IsConnected)
                await RefreshMetricsAsync();
        };
    }

    private void WireNavigation()
    {
        AdvShapeButton41.Click += (_, _) => NavigationService.Instance.NavigateToPage("AjouteruneCommande");
        AdvShapeButton42.Click += (_, _) => NavigationService.Instance.NavigateToPage("AdvOfficePage11");
        AdvShapeButton44.Click += (_, _) => NavigationService.Instance.NavigateToPage("AdvOfficePage12");
        AdvShapeButton45.Click += (_, _) => NavigationService.Instance.NavigateToPage("AdvOfficePage13");
        AdvShapeButton50.Click += (_, _) => NavigationService.Instance.NavigateToPage("AjouteruneCommande");
        AdvShapeButton51.Click += (_, _) => NavigationService.Instance.NavigateToPage("Achat");
        AdvShapeButton48.Click += (_, _) => NavigationService.Instance.NavigateToPage("Ajouterunproduit");
        AdvShapeButton49.Click += (_, _) => NavigationService.Instance.ShowModalForm("CashRegisterForm", FindForm(), true);
    }

    public async Task RefreshMetricsAsync()
    {
        try
        {
            var m = await _dashboardRepo.GetMetricsAsync();
            lb1.Text = m.FactureCount.ToString();
            lb2.Text = m.VenteCount.ToString();
            lb3.Text = m.ProductCount.ToString();
            lb4.Text = m.AchatCount.ToString();

            pr1.Value = m.FactureCount == 0 ? 0 : Math.Clamp(m.FactureCount * 5, 15, 100);
            pr2.Value = m.VenteCount == 0 ? 0 : Math.Clamp(m.VenteCount * 5, 15, 100);
            pr3.Value = m.ProductCount == 0 ? 0 : Math.Clamp(m.ProductCount * 2, 15, 100);
            pr4.Value = m.AchatCount == 0 ? 0 : Math.Clamp(m.AchatCount * 5, 15, 100);
        }
        catch
        {
            // Keep existing display values if database query fails
        }
    }
}
