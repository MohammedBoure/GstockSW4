using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;
using GStockSW4.Views.Forms;
using GStockSW4.Views.Pages;

namespace GStockSW4.Views.Shell;

public partial class MainForm : Form
{
    public static bool IsHeadlessTestMode { get; set; }

    private PageHome? _pageHome;
    private readonly System.Windows.Forms.Timer _networkHealthTimer = new() { Interval = 30000 };

    public MainForm()
    {
        InitializeComponent();
        var appIcon = UiImageStore.GetAppIcon();
        if (appIcon != null)
            Icon = appIcon;
        InitializeHostedPages();
    }

    private void InitializeHostedPages()
    {
        _pageHome = new PageHome();

        RegisterHostedPage("Accueil", "Accueil", new PageAccueil());
        RegisterHostedPage("AjouteruneCommande", "AF", new PageAjouterCommande());
        RegisterHostedPage("Ajouterunproduit", "AP", new PageAjouterProduit());
        RegisterHostedPage("ModifieruneCommande", "MF", new PageModifierCommande());
        RegisterHostedPage("ModifierunProduit", "MP", new PageModifierProduit());
        RegisterHostedPage("inventaire", "Inv", new PageInventaire());
        RegisterHostedPage("AdvOfficePage4", "PC", new PagePrixCasse());
        RegisterHostedPage("Achat", "AA", new PageAchat());
        RegisterHostedPage("Modifierachat", "MA", new PageModifierAchat());
        RegisterHostedPage("camionges", "Cha", new PageCamionChargement());
        RegisterHostedPage("AdvOfficePage5", "Ret", new PageCamionRetour());
        RegisterHostedPage("AdvOfficePage9", "AD", new PageAdministration());
        RegisterHostedPage("AdvOfficePage11", "V", new PageVenteAccueil());
        RegisterHostedPage("AdvOfficePage12", "P", new PageProduitAccueil());
        RegisterHostedPage("AdvOfficePage13", "A", new PageAchatAccueil());
        RegisterHostedPage("AdvOfficePage14", "GC", new PageCamionAccueil());
        RegisterHostedPage("AdvOfficePage15", "MChar", new PageModifierChargement());
        RegisterHostedPage("AdvOfficePage16", "S", new PageStatistiquesAccueil());
        RegisterHostedPage("AdvOfficePage17", "RP", new PageRecup());
        RegisterHostedPage("AdvOfficePage18", "SP", new PageStatsProduits());
        RegisterHostedPage("AdvOfficePage19", "CS", new PageStatsClients());
        RegisterHostedPage("AdvOfficePage20", "ST", new PageStockDetails());
        RegisterHostedPage("AdvOfficePage21", "MG", new PageMagasin());
        RegisterHostedPage("AdvOfficePage22", "DP", new PageDepenses());
        RegisterHostedPage("AdvOfficePage23", "PR", new PageFournisseurs());
        RegisterHostedPage("Home", "Home", _pageHome);
        RegisterHostedPage("AdvOfficePage24", "LOG", new PageLogs());

        NavigationService.Instance.RegisterPageSwitcher(key => AdvOfficePager2.SelectPage(key));

        this.KeyPreview = true;
        this.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.F12)
            {
                OpenScreenExplorer();
            }
        };

        this.FormClosing += (_, e) =>
        {
            if (!IsHeadlessTestMode && e.CloseReason == CloseReason.UserClosing)
            {
                if (LoginForm.ShowExitConfirmation(this) != DialogResult.Yes)
                {
                    e.Cancel = true;
                }
            }
        };

        // Populate status labels in Panel6 and wire logout, network config & F12 screen explorer shortcut
        Label8.Text = "Non connecté";
        Label10.Text = "-";
        Label66.Location = new Point(122, 39);
        Label66.Size = new Size(174, 16);
        Label66.Font = UiFontStore.GetFont("Segoe UI", 8f, FontStyle.Bold);
        Label66.Text = $"[{FormatRoleTag(SessionService.Instance.CurrentNetworkConfig.Role)}] {SessionService.Instance.ServerName}";
        Label67.Location = new Point(122, 55);
        Label67.Size = new Size(174, 16);
        Label67.Font = UiFontStore.GetFont("Segoe UI", 8.2f, FontStyle.Bold);
        Label67.Text = "Hors ligne";
        Label66.Cursor = Cursors.Hand;
        Label67.Cursor = Cursors.Hand;
        var netTip = new ToolTip();
        netTip.SetToolTip(Label66, "Cliquer pour configurer le mode Réseau (Serveur / Client LAN)");
        netTip.SetToolTip(Label67, "Cliquer pour configurer le mode Réseau (Serveur / Client LAN)");
        Label66.Click += (_, _) => OpenNetworkConfigDialog();
        Label67.Click += (_, _) => OpenNetworkConfigDialog();
        AdvShapeButton73.Click += (_, _) => NavigationService.Instance.ShowModalForm("PosCounterForm", this, false);
        AdvMetroButton16.Click += async (_, _) =>
        {
            await SessionService.Instance.SignOutAsync();
            AdvOfficePager2.SelectPage("Accueil");
        };

        var btnExplorer = new Button
        {
            Text = "Écrans (F12)",
            Font = UiFontStore.GetFont("Segoe UI", 7.5f, FontStyle.Bold),
            Size = new Size(74, 20),
            Location = new Point(244, 3),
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
            if (!IsHeadlessTestMode && !SessionService.Instance.IsAuthenticated)
            {
                AdvOfficePager2.SelectPage("Accueil");
                return;
            }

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

        // Ribbon button wiring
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

        AdvShapeButton16.Click += (_, _) => NavigationService.Instance.ShowModalForm("CashRegisterForm", this, true);
        AdvShapeButton5.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage16");
        AdvShapeButton19.Click += (_, _) => AdvOfficePager2.SelectPage("AdvOfficePage9");
        AdvShapeButton35.Click += (_, _) => NavigationService.Instance.ShowModalForm("SettingsForm", this, true);
        AdvShapeButton20.Click += async (_, _) => await RunDatabaseBackupAsync();
        AdvShapeButton21.Click += async (_, _) => await RunDatabaseRestoreAsync();

        SessionService.Instance.SessionChanged += (_, _) => ApplySessionState();
        UserPermissionsService.PermissionsChanged += (_, _) => ApplySessionState();
        LicenseService.Instance.StatusChanged += (_, _) => ApplyLicenseState();
        AdvGlowButton9.Click += (_, _) => NavigationService.Instance.ShowModalForm("ActivationForm", this, true);
        Load += async (_, _) =>
        {
            if (!IsHeadlessTestMode)
            {
                AgentBridgeService.Instance.Start(this);

                var netCfg = DatabaseSettings.LoadConfig();
                if (netCfg.Role == NetworkRole.Server)
                    LanDiscoveryService.Instance.StartServerBeacon(netCfg);

                _networkHealthTimer.Tick += async (_, _) => await SessionService.Instance.CheckHealthAsync();
                _networkHealthTimer.Start();

                var st = await LicenseService.Instance.EvaluateAsync();
                if (!st.IsUsable)
                    NavigationService.Instance.ShowModalForm("ActivationForm", this, true);
            }
        };

        FormClosed += (_, _) =>
        {
            AgentBridgeService.Instance.Stop();
            _networkHealthTimer.Stop();
            _networkHealthTimer.Dispose();
            LanDiscoveryService.Instance.StopServerBeacon();
        };

        if (IsHeadlessTestMode)
        {
            AdvOfficePager2.SelectPage("Home");
        }
        else
        {
            AdvOfficePager2.SelectPage("Accueil");
            ApplySessionState();
        }
    }

    private void ApplySessionState()
    {
        if (InvokeRequired)
        {
            BeginInvoke(ApplySessionState);
            return;
        }

        var session = SessionService.Instance;
        Label66.Text = $"[{FormatRoleTag(session.CurrentNetworkConfig.Role)}] {session.ServerName}";
        Label67.Text = session.IsConnected ? "Connecté" : "Hors ligne";
        Label67.ForeColor = session.IsConnected ? Color.FromArgb(20, 125, 68) : Color.FromArgb(190, 50, 40);

        if (session.IsAuthenticated && session.CurrentUser != null)
        {
            Label8.Text = session.CurrentUser.Nom;
            Label10.Text = session.CurrentUser.Typ;
            var licensed = IsHeadlessTestMode || LicenseService.Instance.CurrentStatus.IsUsable;
            var perms = UserPermissionsService.Current;
            ctrl_Menu.Enabled = licensed;
            AdvShapeButton73.Enabled = licensed && perms.Comptoir;
            AdvOfficePage10.Enabled = licensed && session.IsAdmin;
            AdvOfficePage2.Enabled = licensed && perms.Fournisseurs;
            AdvOfficePage3.Enabled = licensed && perms.Casse;
            AdvOfficePage7.Enabled = licensed && perms.AllowViewProfitAndPurchaseCost;
            AdvOfficePage6.Enabled = licensed && perms.GestionCamion;
            AdvOfficePage8.Enabled = licensed && (perms.Produits || perms.Fournisseurs || perms.AllowViewProfitAndPurchaseCost);
            AdvShapeButton22.Enabled = perms.Bons || perms.Factures || perms.Proforma || perms.Avoire;
            AdvShapeButton23.Enabled = perms.Fournisseurs;
            AdvShapeButton24.Enabled = perms.Produits;
            AdvShapeButton36.Enabled = perms.GestionCamion;
            AdvShapeButton34.Enabled = perms.AllowViewProfitAndPurchaseCost;
            AdvShapeButton8.Enabled = perms.AllowViewProfitAndPurchaseCost;
            AdvShapeButton15.Enabled = perms.AllowViewProfitAndPurchaseCost;
            AdvShapeButton26.Enabled = perms.AllowViewProfitAndPurchaseCost;
            AdvShapeButton32.Enabled = perms.AllowViewProfitAndPurchaseCost;
            AdvShapeButton55.Enabled = perms.AllowViewProfitAndPurchaseCost;
            AdvShapeButton5.Enabled = perms.AllowViewProfitAndPurchaseCost;
            AdvShapeButton16.Enabled = perms.AllowViewProfitAndPurchaseCost;
            AdvShapeButton25.Enabled = perms.Clients;
            AdvShapeButton52.Enabled = perms.Comptoir;
            AdvShapeButton3.Enabled = perms.Bons || perms.Factures || perms.Proforma;
            AdvShapeButton2.Enabled = perms.Bons || perms.Factures || perms.Proforma || perms.Avoire;
            AdvShapeButton6.Enabled = perms.Produits;
            AdvShapeButton4.Enabled = perms.Produits;
            AdvShapeButton38.Enabled = perms.Produits;
            AdvShapeButton53.Enabled = perms.Produits;
            AdvShapeButton10.Enabled = perms.Fournisseurs;
            AdvShapeButton11.Enabled = perms.Fournisseurs;
            AdvShapeButton30.Enabled = perms.Fournisseurs;
            AdvShapeButton54.Enabled = perms.Fournisseurs;
            AdvShapeButton7.Enabled = perms.Casse;
            AdvShapeButton31.Enabled = perms.Casse;
            AdvShapeButton12.Enabled = perms.GestionCamion;
            AdvShapeButton39.Enabled = perms.GestionCamion;
            AdvShapeButton13.Enabled = perms.GestionCamion;
            AdvShapeButton37.Enabled = perms.GestionCamion;
            AdvShapeButton56.Enabled = perms.GestionCamion;
            AdvShapeButton19.Enabled = session.IsAdmin;
            AdvShapeButton35.Enabled = session.IsAdmin;
            AdvShapeButton20.Enabled = session.IsAdmin;
            AdvShapeButton21.Enabled = session.IsAdmin;
            ctrl_Menu.Invalidate();
            if (!string.IsNullOrWhiteSpace(session.Company?.Nom))
            {
                Text = $"Gestion de stock - {session.Company.Nom}";
            }
        }
        else
        {
            Label8.Text = "Non connecté";
            Label10.Text = "-";
            ctrl_Menu.Enabled = IsHeadlessTestMode;
            AdvShapeButton73.Enabled = IsHeadlessTestMode;
            if (!IsHeadlessTestMode)
            {
                AdvOfficePager2.SelectPage("Accueil");
            }
        }
    }

    private void ApplyLicenseState()
    {
        if (InvokeRequired)
        {
            BeginInvoke(ApplyLicenseState);
            return;
        }

        var st = LicenseService.Instance.CurrentStatus;
        if (st.State == LicenseState.Activated)
        {
            Panel126.Visible = false;
            ApplySessionState();
            return;
        }

        Panel126.Visible = true;
        Label1.Text = st.State == LicenseState.Trial
            ? $"Essai : {st.TrialDaysRemaining} j"
            : "Licence expirée";
        ApplySessionState();
    }

    public string CurrentPageKey => AdvOfficePager2.SelectedPage?.PageKey ?? string.Empty;
    public Control? CurrentPageContent => AdvOfficePager2.SelectedPage?.Controls.Cast<Control>().FirstOrDefault();
    public string CurrentRibbonKey => ctrl_Menu.SelectedPage?.PageKey ?? string.Empty;

    public void SelectRibbonAndPage(int ribbonIndex, string pageKey)
    {
        if (ribbonIndex >= 0 && ribbonIndex < ctrl_Menu.Pages.Count)
            ctrl_Menu.SelectedIndex = ribbonIndex;
        AdvOfficePager2.SelectPage(pageKey);
    }

    private void OpenNetworkConfigDialog()
    {
        if (IsHeadlessTestMode) return;
        using var dlg = new NetworkConfigForm();
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            ApplySessionState();
        }
    }

    private static string FormatRoleTag(NetworkRole role) =>
        role == NetworkRole.Server ? "Serveur" : "Client";

    private void OpenScreenExplorer()
    {
        using var explorer = new GStockSW4.Views.Dialogs.ScreenExplorerForm();
        explorer.ShowDialog(this);
    }

    private async Task RunDatabaseBackupAsync()
    {
        if (!SessionService.Instance.IsAdmin)
        {
            MessageBox.Show("Opération réservée à l'administrateur.", "Sauvegarde", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Directory.CreateDirectory(DatabaseBackupService.DefaultBackupFolder);
        using var sfd = new SaveFileDialog
        {
            Title = "Sauvegarder la base de données gstock",
            Filter = "Sauvegarde SQL Server (*.bak)|*.bak",
            InitialDirectory = DatabaseBackupService.DefaultBackupFolder,
            FileName = $"gstock_{DateTime.Now:yyyyMMdd_HHmm}.bak"
        };
        if (sfd.ShowDialog(this) != DialogResult.OK) return;

        pbProgress.Visible = true;
        pbProgress.Style = ProgressBarStyle.Marquee;
        try
        {
            var (_, msg, _) = await DatabaseBackupService.BackupAsync(sfd.FileName);
            await new LogRepository().WriteLogAsync(SessionService.Instance.CurrentUser?.Nom ?? "ADMIN",
                $"Sauvegarde base de données : {Path.GetFileName(sfd.FileName)}", "BACKUP", sfd.FileName);
            SuccessMessageForm.ShowMessage(msg, this);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Échec de la sauvegarde : {ex.Message}", "Sauvegarde", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            pbProgress.Visible = false;
            pbProgress.Style = ProgressBarStyle.Blocks;
        }
    }

    private async Task RunDatabaseRestoreAsync()
    {
        if (!SessionService.Instance.IsAdmin)
        {
            MessageBox.Show("Opération réservée à l'administrateur.", "Restauration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Directory.CreateDirectory(DatabaseBackupService.DefaultBackupFolder);
        using var ofd = new OpenFileDialog
        {
            Title = "Restaurer la base de données gstock",
            Filter = "Sauvegarde SQL Server (*.bak)|*.bak",
            InitialDirectory = DatabaseBackupService.DefaultBackupFolder
        };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;

        if (QuestionMessageForm.Ask(
            $"Voulez-vous vraiment restaurer la base depuis '{Path.GetFileName(ofd.FileName)}' ?\nLes données saisies après cette sauvegarde seront remplacées.",
            this) != DialogResult.Yes)
            return;

        pbProgress.Visible = true;
        pbProgress.Style = ProgressBarStyle.Marquee;
        try
        {
            var (_, msg) = await DatabaseBackupService.RestoreAsync(ofd.FileName);
            await SessionService.Instance.ReloadCompanyAsync();
            await SessionService.Instance.ReloadSettingsAsync();
            SuccessMessageForm.ShowMessage(msg, this);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Échec de la restauration : {ex.Message}", "Restauration", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            pbProgress.Visible = false;
            pbProgress.Style = ProgressBarStyle.Blocks;
        }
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
