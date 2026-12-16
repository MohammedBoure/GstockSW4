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
                OpenScreenExplorer();
            }
        };
        
        // Populate clean status labels in Panel6 and wire F12 screen explorer shortcut button
        Label8.Text = "Admin";
        Label10.Text = "Administrateur";
        Label66.Text = "SQL: gstock";
        Label67.Text = "Connecté";
        AdvShapeButton73.Click += (_, _) => NavigationService.Instance.ShowModalForm("PosCounterForm", this, false);

        var btnExplorer = new Button
        {
            Text = "Écrans (F12)",
            Font = UiFontStore.GetFont("Segoe UI", 7.5f, FontStyle.Bold),
            Size = new Size(76, 22),
            Location = new Point(242, 4),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(230, 238, 248),
            Cursor = Cursors.Hand
        };
        btnExplorer.FlatAppearance.BorderColor = Color.FromArgb(170, 195, 225);
        btnExplorer.Click += (_, _) => OpenScreenExplorer();
        Panel6.Controls.Add(btnExplorer);
        btnExplorer.BringToFront();

        // Sync Ribbon tab click with matching landing page
        ctrl_Menu.SelectedIndexChanged += (_, _) =>
        {
            var tabKey = ctrl_Menu.SelectedPage?.PageKey ?? string.Empty;
            var target = tabKey switch
            {
                "AdvOfficePager11" => "Home",
                "facp" => "AdvOfficePage11",
                "AdvOfficePage1" => "AdvOfficePage12",
                "AdvOfficePage2" => "AdvOfficePage13",
                "AdvOfficePage3" => "AdvOfficePage4",
                "AdvOfficePage7" => "AdvOfficePage16",
                "AdvOfficePage6" => "AdvOfficePage14",
                "AdvOfficePage8" => "AdvOfficePage20",
                "AdvOfficePage10" => "AdvOfficePage9",
                _ => "Home"
            };
            AdvOfficePager2.SelectPage(target);
        };

        // Ribbon button wiring (UI navigation ready; backend actions to be added later)
        AdvShapeButton1.Click += (_, _) => AdvOfficePager2.SelectPage("Home");
        AdvShapeButton22.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage11");
        AdvShapeButton23.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage13");
        AdvShapeButton24.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage12");
        AdvShapeButton36.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage14");

        AdvShapeButton3.Click += (_, _) => AdvOfficePager2.SelectPage("AjouteruneCommande");
        AdvShapeButton2.Click += (_, _) => AdvOfficePager2.SelectPage("ModifieruneCommande");
        AdvShapeButton9.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage11");
        AdvShapeButton25.Click += (_, _) => NavigationService.Instance.ShowModalForm("ClientManagementForm", this, true);
        AdvShapeButton52.Click += (_, _) => NavigationService.Instance.ShowModalForm("PosCounterForm", this, false);

        AdvShapeButton6.Click += (_, _) => AdvOfficePager2.SelectPage("Ajouterunproduit");
        AdvShapeButton4.Click += (_, _) => AdvOfficePager2.SelectPage("ModifierunProduit");
        AdvShapeButton38.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage20");
        AdvShapeButton29.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage12");
        AdvShapeButton53.Click += (_, _) => NavigationService.Instance.ShowModalForm("ProductListForm", this, true);

        AdvShapeButton10.Click += (_, _) => AdvOfficePager2.SelectPage("Achat");
        AdvShapeButton11.Click += (_, _) => AdvOfficePager2.SelectPage("Modifierachat");
        AdvMetroButton12.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage13");
        AdvShapeButton30.Click += (_, _) => NavigationService.Instance.ShowModalForm("SupplierManagementForm", this, true);
        AdvShapeButton54.Click += (_, _) => NavigationService.Instance.ShowModalForm("SupplierListForm", this, true);

        AdvShapeButton7.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage4");
        AdvShapeButton31.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage17");

        AdvShapeButton26.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage18");
        AdvShapeButton32.Click += (_, _) => AdvOfficePager2.SelectPage("inventaire");
        AdvShapeButton55.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage16");

        AdvShapeButton12.Click += (_, _) => AdvOfficePager2.SelectPage("camionges");
        AdvShapeButton39.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage15");
        AdvShapeButton13.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage5");
        AdvShapeButton37.Click += (_, _) => NavigationService.Instance.ShowModalForm("TruckManagementForm", this, true);
        AdvShapeButton33.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage14");
        AdvShapeButton56.Click += (_, _) => NavigationService.Instance.ShowModalForm("TruckListForm", this, true);

        AdvShapeButton8.Click += (_, _) => AdvOfficePager2.SelectPage("inventaire");
        AdvShapeButton14.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage20");
        AdvShapeButton15.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage21");
        AdvShapeButton27.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage22");
        AdvShapeButton28.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage23");
        AdvShapeButton34.Click += (_, _) => NavigationService.Instance.ShowModalForm("StockValuationForm", this, true);

        AdvShapeButton16.Click += (_, _) => NavigationService.Instance.ShowModalForm("UserPermissionsForm", this, true);
        AdvShapeButton5.Click += (_, _) => NavigationService.Instance.ShowModalForm("CashRegisterForm", this, true);
        AdvShapeButton19.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage9");
        AdvShapeButton35.Click += (_, _) => NavigationService.Instance.ShowModalForm("LoginForm", this, true);
        AdvShapeButton20.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage24");
        AdvShapeButton21.Click += (_, _) => NavigationService.Instance.ShowModalForm("SettingsForm", this, true);
    
    }

    public void SelectRibbonAndPage(int ribbonIndex, string pageKey)
    {
        if (ribbonIndex >= 0 && ribbonIndex < ctrl_Menu.Pages.Count)
            ctrl_Menu.SelectedIndex = ribbonIndex;
        AdvOfficePager2.SelectPage(pageKey);
    }

    private void OpenScreenExplorer()
    {
        using var explorer = new GStockSW4.Views.Dialogs.ScreenExplorerForm();
        explorer.ShowDialog(this);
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
