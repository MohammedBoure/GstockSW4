using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Services;

namespace GStockSW4.Views.Pages;

public partial class PageCamionAccueil : UserControl
{
    public PageCamionAccueil()
    {
        InitializeComponent();
        WireNavigation();
    }

    private void WireNavigation()
    {
        AdvGlowButton59.Click += (_, _) => NavigationService.Instance.NavigateToPage("camionges");
        AdvGlowButton58.Click += (_, _) => NavigationService.Instance.NavigateToPage("AdvOfficePage5");
        AdvGlowButton57.Click += (_, _) => NavigationService.Instance.NavigateToPage("AdvOfficePage15");
        AdvGlowButton56.Click += (_, _) => NavigationService.Instance.ShowModalForm("TruckManagementForm", FindForm(), true);
        AdvGlowButton53.Click += (_, _) => NavigationService.Instance.NavigateToPage("AjouteruneCommande");
        AdvGlowButton52.Click += (_, _) => NavigationService.Instance.NavigateToPage("Ajouterunproduit");
    }

}
