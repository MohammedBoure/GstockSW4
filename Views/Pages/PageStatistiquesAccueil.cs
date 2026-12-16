using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Services;

namespace GStockSW4.Views.Pages;

public partial class PageStatistiquesAccueil : UserControl
{
    public PageStatistiquesAccueil()
    {
        InitializeComponent();
        WireNavigation();
    }

    private void WireNavigation()
    {
        AdvGlowButton72.Click += (_, _) => NavigationService.Instance.NavigateToPage("AdvOfficePage19");
        AdvGlowButton73.Click += (_, _) => NavigationService.Instance.NavigateToPage("AdvOfficePage18");
        AdvGlowButton70.Click += (_, _) => NavigationService.Instance.NavigateToPage("AdvOfficePage24");
        AdvGlowButton75.Click += (_, _) => NavigationService.Instance.ShowModalForm("DeliveryNoteListForm", FindForm(), true);
        AdvGlowButton76.Click += (_, _) => NavigationService.Instance.ShowModalForm("CashRegisterForm", FindForm(), true);
    }

}
