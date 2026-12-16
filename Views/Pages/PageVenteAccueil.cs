using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Services;

namespace GStockSW4.Views.Pages;

public partial class PageVenteAccueil : UserControl
{
    public PageVenteAccueil()
    {
        InitializeComponent();
        WireNavigation();
    }

    private void WireNavigation()
    {
        AdvGlowButton26.Click += (_, _) => NavigationService.Instance.NavigateToPage("AjouteruneCommande");
        AdvGlowButton30.Click += (_, _) => NavigationService.Instance.NavigateToPage("AjouteruneCommande");
        AdvGlowButton31.Click += (_, _) => NavigationService.Instance.NavigateToPage("AjouteruneCommande");
        AdvGlowButton32.Click += (_, _) => NavigationService.Instance.NavigateToPage("AjouteruneCommande");
        AdvGlowButton27.Click += (_, _) => NavigationService.Instance.NavigateToPage("ModifieruneCommande");
        AdvGlowButton29.Click += (_, _) => NavigationService.Instance.ShowModalForm("ClientManagementForm", FindForm(), true);
        AdvGlowButton33.Click += (_, _) => NavigationService.Instance.NavigateToPage("Achat");
        AdvGlowButton34.Click += (_, _) => NavigationService.Instance.NavigateToPage("Ajouterunproduit");
    }

}
