using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Services;

namespace GStockSW4.Views.Pages;

public partial class PageAchatAccueil : UserControl
{
    public PageAchatAccueil()
    {
        InitializeComponent();
        WireNavigation();
    }

    private void WireNavigation()
    {
        AdvGlowButton50.Click += (_, _) => NavigationService.Instance.NavigateToPage("Achat");
        AdvGlowButton46.Click += (_, _) => NavigationService.Instance.NavigateToPage("Achat");
        AdvGlowButton49.Click += (_, _) => NavigationService.Instance.NavigateToPage("Modifierachat");
        AdvGlowButton47.Click += (_, _) => NavigationService.Instance.ShowModalForm("SupplierManagementForm", FindForm(), true);
        AdvGlowButton43.Click += (_, _) => NavigationService.Instance.NavigateToPage("Ajouterunproduit");
        AdvGlowButton44.Click += (_, _) => NavigationService.Instance.NavigateToPage("AjouteruneCommande");
    }

}
