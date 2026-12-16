using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Services;

namespace GStockSW4.Views.Pages;

public partial class PageProduitAccueil : UserControl
{
    public PageProduitAccueil()
    {
        InitializeComponent();
        WireNavigation();
    }

    private void WireNavigation()
    {
        AdvGlowButton35.Click += (_, _) => NavigationService.Instance.NavigateToPage("Ajouterunproduit");
        AdvGlowButton36.Click += (_, _) => NavigationService.Instance.NavigateToPage("ModifierunProduit");
        AdvGlowButton37.Click += (_, _) => NavigationService.Instance.NavigateToPage("AdvOfficePage4");
        AdvGlowButton38.Click += (_, _) => NavigationService.Instance.ShowModalForm("StockValuationForm", FindForm(), true);
        AdvGlowButton39.Click += (_, _) => NavigationService.Instance.NavigateToPage("AdvOfficePage20");
        AdvGlowButton40.Click += (_, _) => NavigationService.Instance.ShowModalForm("BarcodeTicketPrintForm", FindForm(), true);
        AdvGlowButton41.Click += (_, _) => NavigationService.Instance.NavigateToPage("Achat");
        AdvGlowButton42.Click += (_, _) => NavigationService.Instance.NavigateToPage("AjouteruneCommande");
    }

}
