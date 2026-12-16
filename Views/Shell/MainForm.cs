using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Services;

namespace GStockSW4.Views.Shell;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        InitializeHostedPages();
    }

    private void InitializeHostedPages()
    {
        RegisterHostedPage("Accueil", "Accueil", new GStockSW4.Views.Pages.PageAccueil());
        RegisterHostedPage("AjouteruneCommande", "AF", new GStockSW4.Views.Pages.PageAjouterCommande());
        RegisterHostedPage("Ajouterunproduit", "AP", new GStockSW4.Views.Pages.PageAjouterProduit());
        RegisterHostedPage("ModifieruneCommande", "MF", new GStockSW4.Views.Pages.PageModifierCommande());
        RegisterHostedPage("ModifierunProduit", "MP", new GStockSW4.Views.Pages.PageModifierProduit());
        RegisterHostedPage("inventaire", "Inv", new GStockSW4.Views.Pages.PageInventaire());
        RegisterHostedPage("AdvOfficePage4", "PC", new GStockSW4.Views.Pages.PagePrixCasse());
        RegisterHostedPage("Achat", "AA", new GStockSW4.Views.Pages.PageAchat());
        RegisterHostedPage("Modifierachat", "MA", new GStockSW4.Views.Pages.PageModifierAchat());
        RegisterHostedPage("camionges", "Cha", new GStockSW4.Views.Pages.PageCamionChargement());
        RegisterHostedPage("AdvOfficePage5", "Ret", new GStockSW4.Views.Pages.PageCamionRetour());
        RegisterHostedPage("AdvOfficePage9", "AD", new GStockSW4.Views.Pages.PageAdministration());
        RegisterHostedPage("AdvOfficePage11", "V", new GStockSW4.Views.Pages.PageVenteAccueil());
        RegisterHostedPage("AdvOfficePage12", "P", new GStockSW4.Views.Pages.PageProduitAccueil());
        RegisterHostedPage("AdvOfficePage13", "A", new GStockSW4.Views.Pages.PageAchatAccueil());
        RegisterHostedPage("AdvOfficePage14", "GC", new GStockSW4.Views.Pages.PageCamionAccueil());
        RegisterHostedPage("AdvOfficePage15", "MChar", new GStockSW4.Views.Pages.PageModifierChargement());
        RegisterHostedPage("AdvOfficePage16", "S", new GStockSW4.Views.Pages.PageStatistiquesAccueil());
        RegisterHostedPage("AdvOfficePage17", "RP", new GStockSW4.Views.Pages.PageRecup());
        RegisterHostedPage("AdvOfficePage18", "SP", new GStockSW4.Views.Pages.PageStatsProduits());
        RegisterHostedPage("AdvOfficePage19", "CS", new GStockSW4.Views.Pages.PageStatsClients());
        RegisterHostedPage("AdvOfficePage20", "ST", new GStockSW4.Views.Pages.PageStockDetails());
        RegisterHostedPage("AdvOfficePage21", "MG", new GStockSW4.Views.Pages.PageMagasin());
        RegisterHostedPage("AdvOfficePage22", "DP", new GStockSW4.Views.Pages.PageDepenses());
        RegisterHostedPage("AdvOfficePage23", "PR", new GStockSW4.Views.Pages.PageFournisseurs());
        RegisterHostedPage("Home", "Home", new GStockSW4.Views.Pages.PageHome());
        RegisterHostedPage("AdvOfficePage24", "LOG", new GStockSW4.Views.Pages.PageLogs());
        AdvOfficePager2.SelectPage("Home");
        NavigationService.Instance.RegisterPageSwitcher(key => AdvOfficePager2.SelectPage(key));
        this.KeyPreview = true;
        this.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.F12)
            {
                using var explorer = new GStockSW4.Views.Dialogs.ScreenExplorerForm();
                explorer.ShowDialog(this);
            }
        };
        
        // Ribbon button wiring (UI navigation ready; backend actions to be added later)
        AdvShapeButton1.Click += (_, _) => AdvOfficePager2.SelectPage("Home");
        AdvShapeButton22.Click += (_, _) => AdvOfficePager2.SelectPage("AjouteruneCommande");
        AdvShapeButton23.Click += (_, _) => AdvOfficePager2.SelectPage("Ajouterunproduit");
        AdvShapeButton24.Click += (_, _) => AdvOfficePager2.SelectPage("Achat");
        AdvShapeButton36.Click += (_, _) => AdvOfficePager2.SelectPage("Accueil");
        AdvShapeButton3.Click += (_, _) => AdvOfficePager2.SelectPage("AjouteruneCommande");
        AdvShapeButton2.Click += (_, _) => AdvOfficePager2.SelectPage("ModifieruneCommande");
        AdvShapeButton9.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage11");
        AdvShapeButton25.Click += (_, _) => NavigationService.Instance.ShowModalForm("ClientManagementForm", this, true);
        AdvShapeButton52.Click += (_, _) => NavigationService.Instance.ShowModalForm("PosCounterForm", this, false);
        AdvShapeButton6.Click += (_, _) => AdvOfficePager2.SelectPage("Ajouterunproduit");
        AdvShapeButton4.Click += (_, _) => AdvOfficePager2.SelectPage("ModifierunProduit");
        AdvShapeButton29.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage12");
        AdvShapeButton53.Click += (_, _) => NavigationService.Instance.ShowModalForm("ProductListForm", this, true);
        AdvShapeButton10.Click += (_, _) => AdvOfficePager2.SelectPage("Achat");
        AdvShapeButton11.Click += (_, _) => AdvOfficePager2.SelectPage("Modifierachat");
        AdvMetroButton12.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage13");
        AdvShapeButton30.Click += (_, _) => NavigationService.Instance.ShowModalForm("SupplierManagementForm", this, true);
        AdvShapeButton7.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage4");
        AdvShapeButton32.Click += (_, _) => AdvOfficePager2.SelectPage("inventaire");
        AdvShapeButton55.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage16");
        AdvShapeButton12.Click += (_, _) => AdvOfficePager2.SelectPage("camionges");
        AdvShapeButton13.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage5");
        AdvShapeButton33.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage14");
        AdvShapeButton56.Click += (_, _) => NavigationService.Instance.ShowModalForm("TruckManagementForm", this, true);
        AdvShapeButton8.Click += (_, _) => AdvOfficePager2.SelectPage("inventaire");
        AdvShapeButton14.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage20");
        AdvShapeButton15.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage21");
        AdvShapeButton19.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage9");
        AdvShapeButton20.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage24");
        AdvShapeButton21.Click += (_, _) => NavigationService.Instance.ShowModalForm("SettingsForm", this, true);
        AdvShapeButton16.Click += (_, _) => NavigationService.Instance.ShowModalForm("UserPermissionsForm", this, true);
        AdvShapeButton35.Click += (_, _) => NavigationService.Instance.ShowModalForm("LoginForm", this, true);
    
    }

    private void RegisterHostedPage(string pageKey, string title, UserControl content)
    {
        var pg = new OfficePage
        {
            Name = "Host_" + pageKey,
            PageKey = pageKey,
            PageTitle = title
        };
        content.Dock = DockStyle.Fill;
        pg.Controls.Add(content);
        AdvOfficePager2.AddPage(pg);
    }
    
}
