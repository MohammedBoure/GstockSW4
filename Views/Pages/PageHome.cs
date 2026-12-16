using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Services;

namespace GStockSW4.Views.Pages;

public partial class PageHome : UserControl
{
    public PageHome()
    {
        InitializeComponent();
        WireNavigation();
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

}
