using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;
using GStockSW4.Setup.Models;
using GStockSW4.Setup.Services;

namespace GStockSW4.Setup.UI;

/// <summary>
/// Official step-by-step GStockSW4 Enterprise Installer Wizard matching the exact
/// GStockSW4 native Delphi/TMS visual identity.
/// </summary>
public sealed class SetupWizardForm : Form
{
    private const int WmNclButtonDown = 0xA1;
    private const int HtCaption = 0x2;

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    private static readonly string[] StepTitles =
    [
        "Bienvenue",
        "Type & Dossier",
        "SQL & Réseau LAN",
        "Prêt à installer",
        "Installation",
        "Terminé"
    ];

    private readonly ExistingInstallationInfo _existing;
    private readonly List<LocalSqlInstanceInfo> _localSql;
    private readonly List<string> _sqlWithDb;
    private List<DiscoveredLanServer> _lanServers = [];

    private readonly SetupSidebarPanel _sidebar;
    private readonly Label _lblStepTitle;
    private readonly Label _lblStepSubtitle;
    private readonly Panel[] _stepPages = new Panel[6];
    private int _stepIndex;

    // Step 0 (Welcome)
    private Label _lblWelcomeSummary = null!;
    private Label _lblDetectInstallVal = null!;
    private Label _lblDetectSqlVal = null!;
    private Label _lblDetectAdminVal = null!;

    // Step 1 (Mode & Directory)
    private RadioButton _rbServer = null!;
    private RadioButton _rbClient = null!;
    private RadioButton _rbUpdate = null!;
    private RadioButton _rbReconfig = null!;
    private RadioButton _rbUninstall = null!;
    private Label _lblModeHint = null!;
    private SetupTextBox _txtInstallDir = null!;
    private SetupGlowButton _btnBrowseDir = null!;

    // Step 2 (SQL & LAN)
    private Panel _pnlServerOptions = null!;
    private ComboBox _cmbLocalSql = null!;
    private CheckBox _chkInitDb = null!;
    private CheckBox _chkEnableLanShare = null!;
    private SetupTextBox _txtServerSqlUser = null!;
    private SetupTextBox _txtServerSqlPass = null!;
    private SetupGlowButton _btnCopyCredentials = null!;

    private Panel _pnlClientOptions = null!;
    private ListView _lvLanServers = null!;
    private SetupGlowButton _btnRefreshLan = null!;
    private SetupTextBox _txtClientServer = null!;
    private RadioButton _rbClientAuthSql = null!;
    private RadioButton _rbClientAuthWin = null!;
    private SetupTextBox _txtClientUser = null!;
    private SetupTextBox _txtClientPass = null!;
    private SetupGlowButton _btnTestClient = null!;
    private Label _lblTestResult = null!;

    private Panel _pnlUninstallNotice = null!;
    private CheckBox _chkPurgeAppData = null!;
    private CheckBox _chkDeleteDatabase = null!;
    private ComboBox _cmbUninstallSql = null!;
    private Label _lblUninstallDbInfo = null!;

    // Step 3 (Shortcuts & Summary)
    private CheckBox _chkDesktopShortcut = null!;
    private CheckBox _chkStartMenuShortcut = null!;
    private Label _lblSummaryContent = null!;

    // Step 4 (Installing Progress)
    private Label _lblProgSubtitle = null!;
    private Label _lblProgStatus = null!;
    private Label _lblProgPercent = null!;
    private SetupProgressBar _progBar = null!;

    // Step 5 (Done)
    private Label _lblDoneSummary = null!;
    private CheckBox _chkLaunchAfter = null!;

    // Footer buttons
    private readonly SetupGlowButton _btnElevate;
    private readonly SetupGlowButton _btnBack;
    private readonly SetupGlowButton _btnNext;
    private readonly SetupGlowButton _btnCancel;
    private readonly SetupGlowButton _btnFinish;

    public SetupWizardForm(bool uninstallRequested = false)
    {
        _existing = EnvironmentDetector.DetectExistingInstall();
        _localSql = EnvironmentDetector.DetectLocalSqlInstances();
        _sqlWithDb = SqlNetworkConfigurator.DetectInstancesWithGstockDatabase(_localSql);

        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.None;
        BackColor = SystemColors.Control;
        ClientSize = new Size(800, 560);
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;
        KeyPreview = true;
        Text = "Assistant d'installation — GStockSW4 v4.0";

        var ico = EmbeddedAssetLoader.LoadAppIcon();
        if (ico != null) Icon = ico;

        // Top GStock Gradient Bar
        var titleBar = new SetupGradientLabel
        {
            Location = new Point(1, 1),
            Size = new Size(798, 34),
            LabelStyle = SetupLabelStyle.FullVertical,
            ColorFrom = Color.FromArgb(79, 144, 194),
            ColorTo = Color.FromArgb(21, 98, 163),
            ForeColor = Color.White,
            Font = new Font("Century Gothic", 9.8f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Text = "Assistant d'installation officiel — GStockSW4 v4.0",
            Cursor = Cursors.SizeAll
        };
        titleBar.MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Left && IsHandleCreated)
            {
                ReleaseCapture();
                SendMessage(Handle, WmNclButtonDown, HtCaption, 0);
            }
        };
        var btnCloseX = new SetupGlowButton
        {
            Location = new Point(768, 5),
            Size = new Size(24, 24),
            Text = "",
            NormalImage = EmbeddedAssetLoader.LoadImage("GStockSW4.Setup.close_x.png"),
            ImageOnlyMode = true,
            ShowBorder = false,
            BackColor = SystemColors.Control
        };
        btnCloseX.Click += (_, _) => Close();
        titleBar.Controls.Add(btnCloseX);
        Controls.Add(titleBar);

        // Left Official Gradient Sidebar
        _sidebar = new SetupSidebarPanel(StepTitles)
        {
            Location = new Point(1, 35),
            Size = new Size(212, 524)
        };
        var logoBox = new PictureBox
        {
            Location = new Point(14, 16),
            Size = new Size(184, 52),
            BackColor = Color.White,
            Padding = new Padding(10, 8, 10, 8),
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = EmbeddedAssetLoader.LoadTrimmedLogo()
        };
        var lblSideFooter = new Label
        {
            Location = new Point(10, 488),
            Size = new Size(192, 26),
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(215, 232, 248),
            Font = new Font("Century Gothic", 8.5f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Text = "© codded — GStock v4.0"
        };
        _sidebar.Controls.AddRange([logoBox, lblSideFooter]);
        Controls.Add(_sidebar);

        // Step Sub-Header Strip
        var subHeader = new Panel
        {
            Location = new Point(213, 35),
            Size = new Size(586, 62),
            BackColor = Color.White
        };
        _lblStepTitle = new Label
        {
            Location = new Point(18, 8),
            Size = new Size(550, 24),
            ForeColor = Color.FromArgb(21, 98, 163),
            Font = new Font("Century Gothic", 11.2f, FontStyle.Bold),
            BackColor = Color.White,
            UseMnemonic = false
        };
        _lblStepSubtitle = new Label
        {
            Location = new Point(18, 34),
            Size = new Size(550, 20),
            ForeColor = Color.FromArgb(75, 92, 112),
            Font = new Font("Arial", 9.0f),
            BackColor = Color.White,
            UseMnemonic = false
        };
        var subLine = new SetupGradientLabel
        {
            Dock = DockStyle.Bottom,
            Height = 2,
            LabelStyle = SetupLabelStyle.FullHorizontal,
            ColorFrom = Color.FromArgb(96, 175, 207),
            ColorTo = Color.FromArgb(53, 144, 194),
            Text = ""
        };
        subHeader.Controls.AddRange([_lblStepTitle, _lblStepSubtitle, subLine]);
        Controls.Add(subHeader);

        // Build all 6 step pages
        BuildStep0Welcome();
        BuildStep1ModeAndDir();
        BuildStep2SqlAndLan();
        BuildStep3Summary();
        BuildStep4Installing();
        BuildStep5Done();

        foreach (var pg in _stepPages)
        {
            pg.Location = new Point(213, 97);
            pg.Size = new Size(586, 404);
            pg.BackColor = SystemColors.Control;
            pg.Visible = false;
            Controls.Add(pg);
        }

        // Bottom Wizard Navigation Footer
        var footer = new Panel
        {
            Location = new Point(213, 501),
            Size = new Size(586, 58),
            BackColor = Color.White
        };
        var footerTopLine = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Color.FromArgb(69, 170, 242) };

        _btnElevate = CreateBtn("Admin (UAC)", 12, 11, 130, 36, SetupButtonTone.Sky);
        _btnElevate.Visible = !EnvironmentDetector.IsRunningAsAdministrator();
        _btnElevate.Click += (_, _) => RelaunchAsAdministrator();

        _btnBack = CreateBtn("< Précédent", 200, 11, 116, 36, SetupButtonTone.Sky);
        _btnBack.Click += (_, _) => GoBack();

        _btnNext = CreateBtn("Suivant >", 324, 11, 134, 36, SetupButtonTone.PrimaryBlue);
        _btnNext.Click += async (_, _) => await GoNextAsync();

        _btnCancel = CreateBtn("Annuler", 466, 11, 106, 36, SetupButtonTone.DangerRed);
        _btnCancel.Click += (_, _) => Close();

        _btnFinish = CreateBtn("Terminer", 422, 11, 150, 36, SetupButtonTone.ConfirmGreen);
        _btnFinish.Visible = false;
        _btnFinish.Click += (_, _) => FinishAndClose();

        footer.Controls.AddRange([footerTopLine, _btnElevate, _btnBack, _btnNext, _btnCancel, _btnFinish]);
        Controls.Add(footer);

        // Outer 1px perimeter border
        Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(79, 144, 194), 1f);
            e.Graphics.DrawRectangle(pen, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
        };
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape && _stepIndex != 4) Close(); };

        SelectSmartDefaultMode(uninstallRequested);
        WireEvents();
        ShowStep(0);

        Shown += async (_, _) => await RefreshLanServersAsync(autoSelectIfFreshClient: !_existing.IsInstalled && _localSql.Count == 0);
    }

    private void BuildStep0Welcome()
    {
        var p = new Panel();
        _stepPages[0] = p;

        var heroCard = CreateBorderedCard(18, 16, 550, 128);
        var picLogo = new PictureBox
        {
            Location = new Point(16, 14),
            Size = new Size(180, 40),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.White,
            Image = EmbeddedAssetLoader.LoadTrimmedLogo()
        };
        _lblWelcomeSummary = new Label
        {
            Location = new Point(16, 62),
            Size = new Size(518, 56),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(40, 52, 68),
            Font = new Font("Arial", 9.5f),
            UseMnemonic = false,
            Text = "Cet assistant vous guidera étape par étape pour installer GStockSW4, configurer votre base de données SQL Server [gstock], et activer le mode réseau LAN (Serveur / Client)."
        };
        heroCard.Controls.AddRange([picLogo, _lblWelcomeSummary]);

        var secDetect = CreateSection("Analyse automatique de votre poste", 18, 158, 550);

        var lblInstK = CreateFieldLabel("Installation", 18, 194, 140, 26);
        _lblDetectInstallVal = CreateValueBox(_existing.IsInstalled
            ? $"{_existing.CurrentRole} — {_existing.InstallPath}"
            : "Nouvelle installation propre", 166, 194, 402);

        var lblSqlK = CreateFieldLabel("SQL Server local", 18, 228, 140, 26);
        _lblDetectSqlVal = CreateValueBox(_localSql.Count > 0
            ? string.Join(", ", _localSql.Select(i => i.ConnectionTarget))
            : "Aucune instance locale (Mode Client LAN recommandé)", 166, 228, 402);

        var lblAdmK = CreateFieldLabel("Droits Windows", 18, 262, 140, 26);
        _lblDetectAdminVal = CreateValueBox(EnvironmentDetector.IsRunningAsAdministrator()
            ? "Administrateur (Partage LAN & Pare-feu autorisés)"
            : "Standard (Bouton Admin UAC disponible si partage LAN)", 166, 262, 402);

        var picFooter = new PictureBox
        {
            Location = new Point(56, 336),
            Size = new Size(474, 44),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = SystemColors.Control,
            Image = EmbeddedAssetLoader.LoadImage("GStockSW4.Setup.footer.png")
        };

        p.Controls.AddRange([heroCard, secDetect, lblInstK, _lblDetectInstallVal, lblSqlK, _lblDetectSqlVal, lblAdmK, _lblDetectAdminVal, picFooter]);
    }

    private void BuildStep1ModeAndDir()
    {
        var p = new Panel();
        _stepPages[1] = p;

        var secMode = CreateSection("Type d'opération souhaitée", 18, 12, 550);
        var modeCard = CreateBorderedCard(18, 42, 550, 174);

        _rbServer = new RadioButton
        {
            Text = "Poste Serveur (Principal + Base de données SQL [gstock])",
            Location = new Point(16, 12),
            Size = new Size(518, 24),
            Font = new Font("Century Gothic", 9.2f, FontStyle.Bold),
            ForeColor = Color.FromArgb(21, 98, 163)
        };
        _rbClient = new RadioButton
        {
            Text = "Poste Client (Connecté à un Poste Serveur via réseau LAN)",
            Location = new Point(16, 42),
            Size = new Size(518, 24),
            Font = new Font("Century Gothic", 9.2f, FontStyle.Bold),
            ForeColor = Color.FromArgb(21, 98, 163)
        };
        _rbUpdate = new RadioButton
        {
            Text = "Mettre à jour / Réparer l'installation existante",
            Location = new Point(16, 72),
            Size = new Size(518, 24),
            Font = new Font("Arial", 9.2f, FontStyle.Bold),
            Enabled = _existing.IsInstalled
        };
        _rbReconfig = new RadioButton
        {
            Text = "Reconfigurer uniquement la connexion réseau LAN",
            Location = new Point(16, 102),
            Size = new Size(518, 24),
            Font = new Font("Arial", 9.2f, FontStyle.Bold),
            Enabled = _existing.IsInstalled
        };
        _rbUninstall = new RadioButton
        {
            Text = "Désinstaller / Supprimer complètement GStockSW4 du système",
            Location = new Point(16, 132),
            Size = new Size(518, 24),
            Font = new Font("Arial", 9.2f, FontStyle.Bold),
            ForeColor = Color.FromArgb(180, 48, 48),
            Enabled = _existing.IsInstalled || _sqlWithDb.Count > 0 || _localSql.Count > 0
        };
        modeCard.Controls.AddRange([_rbServer, _rbClient, _rbUpdate, _rbReconfig, _rbUninstall]);

        _lblModeHint = new Label
        {
            Location = new Point(18, 224),
            Size = new Size(550, 42),
            BackColor = SystemColors.Control,
            ForeColor = Color.FromArgb(55, 72, 92),
            Font = new Font("Arial", 9.0f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var secDir = CreateSection("Dossier d'installation", 18, 276, 550);
        var lblDir = CreateFieldLabel("Répertoire", 18, 312, 115, 26);
        _txtInstallDir = new SetupTextBox
        {
            Location = new Point(140, 312),
            Size = new Size(320, 26),
            Text = _existing.IsInstalled ? _existing.InstallPath : EnvironmentDetector.DefaultInstallDir
        };
        _btnBrowseDir = CreateBtn("Parcourir...", 468, 310, 100, 30, SetupButtonTone.Sky);

        p.Controls.AddRange([secMode, modeCard, _lblModeHint, secDir, lblDir, _txtInstallDir, _btnBrowseDir]);
    }

    private void BuildStep2SqlAndLan()
    {
        var p = new Panel();
        _stepPages[2] = p;

        // 2A: Server Options
        _pnlServerOptions = new Panel { Location = new Point(0, 0), Size = new Size(586, 404), BackColor = SystemColors.Control };
        var secSrv = CreateSection("Configuration SQL Server & Partage LAN", 18, 12, 550);
        var lblInst = CreateFieldLabel("Instance SQL", 18, 48, 140, 26);
        _cmbLocalSql = new ComboBox
        {
            Location = new Point(166, 48),
            Size = new Size(402, 26),
            DropDownStyle = ComboBoxStyle.DropDown,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Arial", 9.5f, FontStyle.Bold)
        };
        foreach (var inst in _localSql) _cmbLocalSql.Items.Add(inst.ConnectionTarget);
        if (_cmbLocalSql.Items.Count > 0) _cmbLocalSql.SelectedIndex = 0;
        else _cmbLocalSql.Text = @".\SQLEXPRESS";

        _chkInitDb = new CheckBox
        {
            Text = "Initialiser la base [gstock] si absente (ne modifie aucune base existante)",
            Location = new Point(20, 88),
            Size = new Size(548, 24),
            Font = new Font("Arial", 9.2f, FontStyle.Bold),
            Checked = true
        };
        _chkEnableLanShare = new CheckBox
        {
            Text = "Activer le partage réseau LAN (TCP/IP 1433 + SQL Browser + Pare-feu)",
            Location = new Point(20, 118),
            Size = new Size(548, 24),
            Font = new Font("Arial", 9.2f, FontStyle.Bold),
            ForeColor = Color.FromArgb(20, 110, 68),
            Checked = true
        };

        var secCred = CreateSection("Compte SQL pour les Postes Clients LAN", 18, 158, 550);
        var lblUsr = CreateFieldLabel("Utilisateur SQL", 18, 194, 130, 26);
        _txtServerSqlUser = new SetupTextBox { Location = new Point(156, 194), Size = new Size(140, 26), Text = "gstock_lan" };
        var lblPwd = CreateFieldLabel("Mot de passe", 308, 194, 110, 26);
        _txtServerSqlPass = new SetupTextBox { Location = new Point(426, 194), Size = new Size(142, 26), Text = GenerateSessionPassword() };
        _btnCopyCredentials = CreateBtn("Copier les identifiants LAN", 368, 232, 200, 32, SetupButtonTone.Sky);

        var hintCard = CreateBorderedCard(18, 280, 550, 86);
        var lblLanHint = new Label
        {
            Location = new Point(12, 10),
            Size = new Size(526, 66),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(55, 72, 92),
            Font = new Font("Arial", 9.0f),
            Text = $"Adresse IP de ce poste sur le réseau LAN : {EnvironmentDetector.GetPrimaryLanIpv4()},1433\n" +
                   "Les Postes Clients pourront détecter automatiquement ce Serveur lors de leur installation."
        };
        hintCard.Controls.Add(lblLanHint);

        _pnlServerOptions.Controls.AddRange([
            secSrv, lblInst, _cmbLocalSql, _chkInitDb, _chkEnableLanShare,
            secCred, lblUsr, _txtServerSqlUser, lblPwd, _txtServerSqlPass, _btnCopyCredentials, hintCard
        ]);

        // 2B: Client Options
        _pnlClientOptions = new Panel { Location = new Point(0, 0), Size = new Size(586, 404), BackColor = SystemColors.Control, Visible = false };
        var secCli = CreateSection("Serveurs GStock / SQL détectés sur le réseau (LAN)", 18, 10, 550);

        var lvBorder = CreateBorderedCard(18, 40, 424, 120);
        _lvLanServers = new ListView
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.None,
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            MultiSelect = false,
            Font = new Font("Arial", 8.8f)
        };
        _lvLanServers.Columns.Add("Serveur", 110);
        _lvLanServers.Columns.Add("Adresse IP", 95);
        _lvLanServers.Columns.Add("Cible SQL", 125);
        _lvLanServers.Columns.Add("Source", 84);
        lvBorder.Controls.Add(_lvLanServers);

        _btnRefreshLan = CreateBtn("Actualiser\nLAN", 450, 40, 118, 52, SetupButtonTone.PrimaryBlue);

        var secCliConn = CreateSection("Paramètres de connexion au Serveur", 18, 172, 550);
        var lblCliSrv = CreateFieldLabel("Adresse SQL", 18, 206, 120, 26);
        _txtClientServer = new SetupTextBox { Location = new Point(146, 206), Size = new Size(216, 26), Text = _existing.CurrentServer };
        _rbClientAuthSql = new RadioButton { Text = "SQL", Location = new Point(372, 207), Size = new Size(60, 24), Font = new Font("Arial", 9f, FontStyle.Bold), Checked = true };
        _rbClientAuthWin = new RadioButton { Text = "Win", Location = new Point(434, 207), Size = new Size(58, 24), Font = new Font("Arial", 9f, FontStyle.Bold) };
        _btnTestClient = CreateBtn("Tester", 494, 204, 74, 30, SetupButtonTone.Sky);

        var lblCliUsr = CreateFieldLabel("Utilisateur SQL", 18, 244, 120, 26);
        _txtClientUser = new SetupTextBox { Location = new Point(146, 244), Size = new Size(148, 26), Text = string.IsNullOrWhiteSpace(_existing.CurrentSqlUser) ? "gstock_lan" : _existing.CurrentSqlUser };
        var lblCliPwd = CreateFieldLabel("Mot de passe", 306, 244, 110, 26);
        _txtClientPass = new SetupTextBox { Location = new Point(424, 244), Size = new Size(144, 26), UseSystemPasswordChar = true };

        _lblTestResult = new Label
        {
            Location = new Point(18, 286),
            Size = new Size(550, 38),
            ForeColor = Color.FromArgb(21, 98, 163),
            Font = new Font("Arial", 9.0f, FontStyle.Bold),
            Text = "Sélectionnez un serveur ci-dessus ou saisissez IP,1433 puis cliquez sur Tester."
        };

        _pnlClientOptions.Controls.AddRange([
            secCli, lvBorder, _btnRefreshLan, secCliConn, lblCliSrv, _txtClientServer,
            _rbClientAuthSql, _rbClientAuthWin, _btnTestClient,
            lblCliUsr, _txtClientUser, lblCliPwd, _txtClientPass, _lblTestResult
        ]);

        // 2C: Full System Uninstall Options panel
        _pnlUninstallNotice = new Panel { Location = new Point(0, 0), Size = new Size(586, 404), BackColor = SystemColors.Control, Visible = false };

        var secUninst = CreateSection("Options de suppression du système", 18, 12, 550);
        var unCard = CreateBorderedCard(18, 44, 550, 290);

        var lblUnIntro = new Label
        {
            Location = new Point(16, 14),
            Size = new Size(518, 44),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(40, 52, 68),
            Font = new Font("Arial", 9.4f, FontStyle.Bold),
            UseMnemonic = false,
            Text = "Sélectionnez les éléments à supprimer du poste lors de la désinstallation :"
        };

        var lblFilesNote = new Label
        {
            Location = new Point(18, 60),
            Size = new Size(516, 22),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(21, 98, 163),
            Font = new Font("Arial", 9.0f, FontStyle.Bold),
            Text = "✓ Fichiers du programme, raccourcis Bureau/Démarrer et clés Registre Windows"
        };

        _chkPurgeAppData = new CheckBox
        {
            Location = new Point(18, 92),
            Size = new Size(516, 38),
            BackColor = Color.White,
            Font = new Font("Arial", 9.2f, FontStyle.Bold),
            Checked = true,
            Text = "Supprimer toutes les données locales (AppData & ProgramData : réglages, permissions, licences, sauvegardes, pare-feu)"
        };

        var secDbDrop = CreateSection("Base de données SQL Server [gstock] (Poste Serveur)", 16, 142, 518);

        bool hasSqlDb = _sqlWithDb.Count > 0;
        bool hasAnySql = _localSql.Count > 0;
        _lblUninstallDbInfo = new Label
        {
            Location = new Point(18, 174),
            Size = new Size(516, 24),
            BackColor = Color.White,
            ForeColor = hasSqlDb ? Color.FromArgb(180, 48, 48) : Color.FromArgb(85, 98, 112),
            Font = new Font("Arial", 9.0f, FontStyle.Bold),
            UseMnemonic = false,
            Text = hasSqlDb
                ? $"Base [gstock] détectée sur ce poste : {string.Join(", ", _sqlWithDb)}"
                : (hasAnySql ? "Aucune base [gstock] trouvée sur l'instance locale." : "Aucun serveur SQL local détecté (Poste Client uniquement).")
        };

        _chkDeleteDatabase = new CheckBox
        {
            Location = new Point(18, 206),
            Size = new Size(516, 28),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(180, 48, 48),
            Font = new Font("Arial", 9.2f, FontStyle.Bold),
            Enabled = hasSqlDb || hasAnySql,
            Checked = false,
            Text = "Supprimer définitivement la base SQL [gstock] (IRRÉVERSIBLE)"
        };

        var lblUnSql = CreateFieldLabel("Instance SQL", 18, 244, 130, 26);
        _cmbUninstallSql = new ComboBox
        {
            Location = new Point(156, 244),
            Size = new Size(376, 26),
            DropDownStyle = ComboBoxStyle.DropDown,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Arial", 9.2f, FontStyle.Bold),
            Enabled = false
        };
        foreach (var s in (_sqlWithDb.Count > 0 ? _sqlWithDb : _localSql.Select(x => x.ConnectionTarget)))
            _cmbUninstallSql.Items.Add(s);
        if (_cmbUninstallSql.Items.Count > 0) _cmbUninstallSql.SelectedIndex = 0;
        else _cmbUninstallSql.Text = _existing.CurrentServer;

        _chkDeleteDatabase.CheckedChanged += (_, _) => _cmbUninstallSql.Enabled = _chkDeleteDatabase.Checked;

        unCard.Controls.AddRange([
            lblUnIntro, lblFilesNote, _chkPurgeAppData, secDbDrop,
            _lblUninstallDbInfo, _chkDeleteDatabase, lblUnSql, _cmbUninstallSql
        ]);
        _pnlUninstallNotice.Controls.AddRange([secUninst, unCard]);

        p.Controls.AddRange([_pnlServerOptions, _pnlClientOptions, _pnlUninstallNotice]);
    }

    private void BuildStep3Summary()
    {
        var p = new Panel();
        _stepPages[3] = p;

        var secSc = CreateSection("Raccourcis Windows", 18, 12, 550);
        _chkDesktopShortcut = new CheckBox
        {
            Text = "Créer un raccourci sur le Bureau (icône GStockSW4)",
            Location = new Point(22, 44),
            Size = new Size(540, 24),
            Font = new Font("Arial", 9.2f, FontStyle.Bold),
            Checked = true
        };
        _chkStartMenuShortcut = new CheckBox
        {
            Text = "Ajouter au Menu Démarrer Windows",
            Location = new Point(22, 74),
            Size = new Size(540, 24),
            Font = new Font("Arial", 9.2f, FontStyle.Bold),
            Checked = true
        };

        var secSum = CreateSection("Récapitulatif de l'opération", 18, 112, 550);
        var cardSum = CreateBorderedCard(18, 146, 550, 232);
        _lblSummaryContent = new Label
        {
            Location = new Point(16, 14),
            Size = new Size(518, 204),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 42, 56),
            Font = new Font("Arial", 9.8f)
        };
        cardSum.Controls.Add(_lblSummaryContent);

        p.Controls.AddRange([secSc, _chkDesktopShortcut, _chkStartMenuShortcut, secSum, cardSum]);
    }

    private void BuildStep4Installing()
    {
        var p = new Panel();
        _stepPages[4] = p;

        var card = CreateBorderedCard(18, 24, 550, 286);
        var logo = new PictureBox
        {
            Location = new Point(175, 24),
            Size = new Size(200, 52),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.White,
            Image = EmbeddedAssetLoader.LoadTrimmedLogo()
        };
        _lblProgSubtitle = new Label
        {
            Location = new Point(20, 92),
            Size = new Size(510, 28),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(21, 98, 163),
            Font = new Font("Century Gothic", 11.0f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Text = "Installation de GStockSW4..."
        };
        _lblProgStatus = new Label
        {
            Location = new Point(24, 162),
            Size = new Size(410, 24),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(65, 82, 102),
            Font = new Font("Arial", 9.2f, FontStyle.Bold),
            Text = "Préparation des fichiers..."
        };
        _lblProgPercent = new Label
        {
            Location = new Point(440, 162),
            Size = new Size(86, 24),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(21, 98, 163),
            Font = new Font("Century Gothic", 10.0f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleRight,
            Text = "0 %"
        };
        _progBar = new SetupProgressBar
        {
            Location = new Point(24, 194),
            Size = new Size(502, 26)
        };
        card.Controls.AddRange([logo, _lblProgSubtitle, _lblProgStatus, _lblProgPercent, _progBar]);

        var picFooter = new PictureBox
        {
            Location = new Point(56, 336),
            Size = new Size(474, 44),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = SystemColors.Control,
            Image = EmbeddedAssetLoader.LoadImage("GStockSW4.Setup.footer.png")
        };

        p.Controls.AddRange([card, picFooter]);
    }

    private void BuildStep5Done()
    {
        var p = new Panel();
        _stepPages[5] = p;

        var secDone = CreateSection("Opération terminée avec succès", 18, 16, 550);
        var cardDone = CreateBorderedCard(18, 50, 550, 224);

        _lblDoneSummary = new Label
        {
            Location = new Point(18, 16),
            Size = new Size(514, 154),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 42, 56),
            Font = new Font("Arial", 9.8f)
        };
        _chkLaunchAfter = new CheckBox
        {
            Location = new Point(18, 182),
            Size = new Size(420, 26),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(21, 98, 163),
            Font = new Font("Century Gothic", 9.8f, FontStyle.Bold),
            Text = "Lancer GStockSW4 maintenant",
            Checked = true
        };
        cardDone.Controls.AddRange([_lblDoneSummary, _chkLaunchAfter]);

        var picFooter = new PictureBox
        {
            Location = new Point(56, 316),
            Size = new Size(474, 44),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = SystemColors.Control,
            Image = EmbeddedAssetLoader.LoadImage("GStockSW4.Setup.footer.png")
        };

        p.Controls.AddRange([secDone, cardDone, picFooter]);
    }

    private void ShowStep(int index)
    {
        _stepIndex = Math.Clamp(index, 0, _stepPages.Length - 1);
        for (int i = 0; i < _stepPages.Length; i++)
            _stepPages[i].Visible = (i == _stepIndex);

        _sidebar.CurrentStep = _stepIndex;

        (_lblStepTitle.Text, _lblStepSubtitle.Text) = _stepIndex switch
        {
            0 => ("Bienvenue dans l'assistant d'installation GStockSW4", "Vérification automatique de votre environnement Windows et SQL Server"),
            1 => ("Type d'installation & Dossier cible", "Choisissez le rôle de ce poste (Serveur ou Client LAN) et le répertoire cible"),
            2 => ("Configuration SQL Server & Réseau LAN", "Paramétrage de la base [gstock] et communication multi-postes"),
            3 => ("Prêt pour l'installation", "Vérifiez le récapitulatif et cliquez sur le bouton de lancement"),
            4 => ("Exécution en cours...", "Veuillez patienter pendant la copie et la configuration du système"),
            _ => ("Installation terminée", "GStockSW4 est prêt à être utilisé")
        };

        UpdateModeControls();
        if (_stepIndex == 3) RefreshSummaryCard();

        bool isInstalling = _stepIndex == 4;
        bool isDone = _stepIndex == 5;

        _btnBack.Visible = !isInstalling && !isDone;
        _btnBack.Enabled = _stepIndex > 0;
        _btnNext.Visible = !isInstalling && !isDone;
        _btnCancel.Visible = !isInstalling && !isDone;
        _btnFinish.Visible = isDone;
        _btnElevate.Visible = !isInstalling && !isDone && !EnvironmentDetector.IsRunningAsAdministrator();

        if (_stepIndex == 3)
        {
            _btnNext.Text = _rbUninstall.Checked ? "Désinstaller" :
                             _rbUpdate.Checked ? "Mettre à jour" :
                             _rbReconfig.Checked ? "Appliquer" : "Installer >";
            _btnNext.ApplyTone(_rbUninstall.Checked ? SetupButtonTone.DangerRed : SetupButtonTone.ConfirmGreen);
        }
        else
        {
            _btnNext.Text = "Suivant >";
            _btnNext.ApplyTone(SetupButtonTone.PrimaryBlue);
        }
    }

    private void GoBack()
    {
        if (_stepIndex > 0)
            ShowStep(_stepIndex - 1);
    }

    private async Task GoNextAsync()
    {
        if (_stepIndex == 1 && string.IsNullOrWhiteSpace(_txtInstallDir.Text))
        {
            MessageBox.Show(this, "Veuillez indiquer un dossier d'installation valide.", "GStockSW4", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_stepIndex < 3)
        {
            ShowStep(_stepIndex + 1);
            return;
        }

        if (_stepIndex == 3)
            await RunInstallationAsync();
    }

    private void WireEvents()
    {
        _rbServer.CheckedChanged += (_, _) => UpdateModeControls();
        _rbClient.CheckedChanged += (_, _) => UpdateModeControls();
        _rbUpdate.CheckedChanged += (_, _) => UpdateModeControls();
        _rbReconfig.CheckedChanged += (_, _) => UpdateModeControls();
        _rbUninstall.CheckedChanged += (_, _) => UpdateModeControls();
        _chkEnableLanShare.CheckedChanged += (_, _) => UpdateServerAuthInputs();
        _rbClientAuthSql.CheckedChanged += (_, _) => UpdateClientAuthInputs();
        _rbClientAuthWin.CheckedChanged += (_, _) => UpdateClientAuthInputs();

        _btnBrowseDir.Click += (_, _) => BrowseInstallDir();
        _btnCopyCredentials.Click += (_, _) =>
        {
            Clipboard.SetText($"Utilisateur: {_txtServerSqlUser.Text}\r\nMot de passe: {_txtServerSqlPass.Text}");
            MessageBox.Show(this, "Identifiants SQL réseau copiés dans le presse-papiers.", "GStockSW4", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };
        _btnRefreshLan.Click += async (_, _) => await RefreshLanServersAsync();
        _lvLanServers.SelectedIndexChanged += (_, _) => ApplySelectedLanServer();
        _btnTestClient.Click += async (_, _) => await TestClientConnectionAsync();
    }

    private void SelectSmartDefaultMode(bool uninstallRequested)
    {
        if (uninstallRequested && _rbUninstall.Enabled)
            _rbUninstall.Checked = true;
        else if (_existing.IsInstalled)
            _rbUpdate.Checked = true;
        else if (_localSql.Count > 0)
            _rbServer.Checked = true;
        else
            _rbClient.Checked = true;
    }

    private void UpdateModeControls()
    {
        bool isServerSide = _rbServer.Checked || _rbUpdate.Checked ||
            (_rbReconfig.Checked && !string.Equals(_existing.CurrentRole, "Client", StringComparison.OrdinalIgnoreCase));
        bool isClientSide = _rbClient.Checked ||
            (_rbReconfig.Checked && string.Equals(_existing.CurrentRole, "Client", StringComparison.OrdinalIgnoreCase));

        _pnlServerOptions.Visible = !_rbUninstall.Checked && isServerSide;
        _pnlClientOptions.Visible = !_rbUninstall.Checked && isClientSide && !isServerSide;
        _pnlUninstallNotice.Visible = _rbUninstall.Checked;

        _txtInstallDir.Enabled = !_rbReconfig.Checked && !_rbUninstall.Checked;
        _btnBrowseDir.Enabled = _txtInstallDir.Enabled;

        bool allowShortcuts = !_rbUninstall.Checked;
        _chkDesktopShortcut.Enabled = allowShortcuts;
        _chkStartMenuShortcut.Enabled = allowShortcuts;

        _lblModeHint.Text = _rbServer.Checked
            ? "Installe l'application principale, initialise SQL [gstock] si absente, et prépare le partage réseau."
            : _rbClient.Checked
                ? "Installe le logiciel sur un poste caisse/client et le connecte automatiquement au Serveur LAN."
                : _rbUpdate.Checked
                    ? "Met à jour les fichiers exécutables tout en conservant intactes votre base SQL et vos licences."
                    : _rbReconfig.Checked
                        ? "Met à jour uniquement l'adresse réseau / SQL sans réinstaller les fichiers."
                        : "Supprime GStockSW4 du système, avec option d'effacer données locales et base SQL [gstock].";

        UpdateServerAuthInputs();
        UpdateClientAuthInputs();
    }

    private void UpdateServerAuthInputs()
    {
        bool enabled = _chkEnableLanShare.Checked;
        _txtServerSqlUser.Enabled = enabled;
        _txtServerSqlPass.Enabled = enabled;
        _btnCopyCredentials.Enabled = enabled;
    }

    private void UpdateClientAuthInputs()
    {
        bool sql = _rbClientAuthSql.Checked;
        _txtClientUser.Enabled = sql;
        _txtClientPass.Enabled = sql;
    }

    private void RefreshSummaryCard()
    {
        var o = CollectOptions();
        if (o.Mode == SetupInstallMode.Uninstall)
        {
            _lblSummaryContent.Text =
                $"• Opération          :  Désinstallation complète de GStockSW4\n\n" +
                $"• Dossier supprimé   :  {(string.IsNullOrWhiteSpace(o.InstallDir) ? "(Aucun)" : o.InstallDir)}\n\n" +
                $"• Données locales    :  {(o.PurgeAllAppDataAndConfig ? "SUPPRIMÉES (AppData, ProgramData, Registre, Pare-feu)" : "Conservées")}\n\n" +
                $"• Base SQL [gstock]  :  {(o.DeleteDatabaseOnUninstall ? $"SUPPRESSION DÉFINITIVE sur {o.ServerAddress}" : "Conservée intacte")}\n\n" +
                $"• Raccourcis         :  Supprimés du Bureau et du Menu Démarrer";
            return;
        }

        var modeStr = o.Mode switch
        {
            SetupInstallMode.Server => "Poste Serveur (Principal + Base SQL)",
            SetupInstallMode.Client => "Poste Client (Réseau LAN)",
            SetupInstallMode.UpdateRepair => "Mise à jour / Réparation",
            SetupInstallMode.ReconfigureNetwork => "Reconfiguration Réseau",
            _ => "Désinstallation"
        };
        _lblSummaryContent.Text =
            $"• Mode sélectionné   :  {modeStr}\n\n" +
            $"• Dossier cible      :  {o.InstallDir}\n\n" +
            $"• Serveur SQL cible  :  {o.ServerAddress}\n\n" +
            $"• Réseau LAN / Auth  :  {(o.UseSqlAuth ? $"Auth SQL ({o.SqlUser})" : "Authentification Windows")}\n\n" +
            $"• Raccourcis         :  Bureau={(o.CreateDesktopShortcut ? "Oui" : "Non")}, Menu Démarrer={(o.CreateStartMenuShortcut ? "Oui" : "Non")}";
    }

    private async Task RefreshLanServersAsync(bool autoSelectIfFreshClient = false)
    {
        _btnRefreshLan.Enabled = false;
        _lblTestResult.ForeColor = Color.FromArgb(21, 98, 163);
        _lblTestResult.Text = "Scan du réseau local en cours...";

        try
        {
            _lanServers = await LanServerScanner.ScanAsync();
            _lvLanServers.Items.Clear();
            foreach (var s in _lanServers)
                _lvLanServers.Items.Add(new ListViewItem([s.HostName, s.IpAddress, s.SuggestedServerAddress, s.Source]));

            if (_lanServers.Count > 0)
            {
                var remoteHit = _lanServers.FirstOrDefault(s =>
                    !string.Equals(s.HostName, Environment.MachineName, StringComparison.OrdinalIgnoreCase));

                if (autoSelectIfFreshClient && remoteHit != null)
                {
                    _rbClient.Checked = true;
                    UpdateModeControls();
                }

                if (_lvLanServers.Items.Count > 0 && _lvLanServers.SelectedIndices.Count == 0)
                    _lvLanServers.Items[0].Selected = true;

                _lblTestResult.ForeColor = Color.FromArgb(22, 130, 76);
                _lblTestResult.Text = $"{_lanServers.Count} serveur(s) détecté(s) sur le réseau.";
            }
            else
            {
                _lblTestResult.ForeColor = Color.FromArgb(145, 95, 20);
                _lblTestResult.Text = "Aucun serveur distant détecté automatiquement. Saisissez IP,1433 manuellement.";
            }
        }
        catch (Exception ex)
        {
            _lblTestResult.ForeColor = Color.Crimson;
            _lblTestResult.Text = ex.Message;
        }
        finally
        {
            _btnRefreshLan.Enabled = true;
        }
    }

    private void ApplySelectedLanServer()
    {
        if (_lvLanServers.SelectedIndices.Count == 0) return;
        int idx = _lvLanServers.SelectedIndices[0];
        if (idx < 0 || idx >= _lanServers.Count) return;

        var srv = _lanServers[idx];
        _txtClientServer.Text = srv.SuggestedServerAddress;
        if (!string.IsNullOrWhiteSpace(srv.SqlUserHint))
            _txtClientUser.Text = srv.SqlUserHint;
    }

    private async Task TestClientConnectionAsync()
    {
        _btnTestClient.Enabled = false;
        _lblTestResult.ForeColor = Color.FromArgb(21, 98, 163);
        _lblTestResult.Text = "Test de connexion en cours...";

        var (ok, msg) = await SqlNetworkConfigurator.TestConnectionAsync(
            _txtClientServer.Text.Trim(),
            "gstock",
            _rbClientAuthSql.Checked,
            _txtClientUser.Text.Trim(),
            _txtClientPass.Text);

        _lblTestResult.ForeColor = ok ? Color.FromArgb(22, 130, 76) : Color.Crimson;
        _lblTestResult.Text = msg;
        _btnTestClient.Enabled = true;
    }

    private void BrowseInstallDir()
    {
        using var fbd = new FolderBrowserDialog
        {
            SelectedPath = _txtInstallDir.Text,
            Description = "Sélectionnez le dossier d'installation pour GStockSW4"
        };
        if (fbd.ShowDialog(this) == DialogResult.OK)
            _txtInstallDir.Text = fbd.SelectedPath;
    }

    private InstallOptions CollectOptions()
    {
        var mode = _rbUninstall.Checked ? SetupInstallMode.Uninstall :
                   _rbUpdate.Checked ? SetupInstallMode.UpdateRepair :
                   _rbReconfig.Checked ? SetupInstallMode.ReconfigureNetwork :
                   _rbClient.Checked ? SetupInstallMode.Client :
                   SetupInstallMode.Server;

        bool isUninstall = mode == SetupInstallMode.Uninstall;
        bool useClientFields = mode == SetupInstallMode.Client ||
            (mode == SetupInstallMode.ReconfigureNetwork && _pnlClientOptions.Visible);

        return new InstallOptions
        {
            Mode = mode,
            InstallDir = _txtInstallDir.Text.Trim(),
            ServerAddress = isUninstall
                ? (string.IsNullOrWhiteSpace(_cmbUninstallSql.Text) ? @".\SQLEXPRESS" : _cmbUninstallSql.Text.Trim())
                : useClientFields
                    ? _txtClientServer.Text.Trim()
                    : (string.IsNullOrWhiteSpace(_cmbLocalSql.Text) ? @".\SQLEXPRESS" : _cmbLocalSql.Text.Trim()),
            DatabaseName = "gstock",
            UseSqlAuth = useClientFields ? _rbClientAuthSql.Checked : _chkEnableLanShare.Checked,
            SqlUser = useClientFields ? _txtClientUser.Text.Trim() : _txtServerSqlUser.Text.Trim(),
            SqlPassword = useClientFields ? _txtClientPass.Text : _txtServerSqlPass.Text,
            InitializeDatabaseIfMissing = _chkInitDb.Checked,
            ConfigureLanFirewallAndSql = _chkEnableLanShare.Checked,
            CreateDesktopShortcut = _chkDesktopShortcut.Checked,
            CreateStartMenuShortcut = _chkStartMenuShortcut.Checked,
            PurgeAllAppDataAndConfig = _chkPurgeAppData.Checked,
            DeleteDatabaseOnUninstall = isUninstall && _chkDeleteDatabase.Checked
        };
    }

    private async Task RunInstallationAsync()
    {
        var opts = CollectOptions();
        if (opts.Mode == SetupInstallMode.Uninstall)
        {
            var confirmMsg = opts.DeleteDatabaseOnUninstall
                ? $"ATTENTION : Vous allez supprimer définitivement GStockSW4 ET la base de données SQL [{opts.DatabaseName}] sur '{opts.ServerAddress}'.\nToutes les factures, produits, clients et stocks seront perdus !\n\nConfirmer la suppression totale ?"
                : "Voulez-vous vraiment désinstaller GStockSW4 du système ?\n(La base de données SQL Server [gstock] sera conservée.)";

            if (MessageBox.Show(
                    this,
                    confirmMsg,
                    "Confirmation de suppression",
                    MessageBoxButtons.YesNo,
                    opts.DeleteDatabaseOnUninstall ? MessageBoxIcon.Warning : MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
        }

        if (opts.Mode == SetupInstallMode.Server && opts.ConfigureLanFirewallAndSql && !EnvironmentDetector.IsRunningAsAdministrator())
        {
            var ask = MessageBox.Show(
                this,
                "Pour activer le partage réseau LAN (TCP/IP 1433, SQL Browser et Pare-feu Windows), " +
                "l'installeur a besoin des droits Administrateur.\n\nVoulez-vous relancer en tant qu'Administrateur maintenant ?",
                "Droits Administrateur requis",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (ask == DialogResult.Yes)
            {
                RelaunchAsAdministrator();
                return;
            }
            if (ask == DialogResult.Cancel)
                return;

            opts.ConfigureLanFirewallAndSql = false;
        }

        _lblProgSubtitle.Text = opts.Mode switch
        {
            SetupInstallMode.Server => "Installation Poste Serveur & Réseau GStockSW4",
            SetupInstallMode.Client => "Installation Poste Client Réseau GStockSW4",
            SetupInstallMode.UpdateRepair => "Mise à jour / Réparation GStockSW4",
            SetupInstallMode.Uninstall => "Désinstallation de GStockSW4",
            _ => "Configuration Réseau GStockSW4"
        };
        ShowStep(4);

        var progress = new Progress<(int pct, string msg)>(p =>
        {
            int clamped = Math.Clamp(p.pct, 0, 100);
            _progBar.Value = clamped;
            _lblProgPercent.Text = $"{clamped} %";
            if (!string.IsNullOrWhiteSpace(p.msg))
                _lblProgStatus.Text = p.msg;
        });

        try
        {
            var res = await InstallerEngine.ExecuteAsync(opts, progress);
            _progBar.Value = 100;
            _lblProgPercent.Text = "100 %";
            _lblProgStatus.Text = "Terminé.";
            await Task.Delay(300);

            if (!res.Success)
            {
                MessageBox.Show(this, res.SummaryMessage, "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ShowStep(3);
                return;
            }

            _lblDoneSummary.Text = res.SummaryMessage;
            _chkLaunchAfter.Visible = opts.Mode != SetupInstallMode.Uninstall;
            _chkLaunchAfter.Checked = opts.Mode != SetupInstallMode.Uninstall;
            ShowStep(5);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Erreur pendant l'installation :\n{ex.Message}", "Erreur d'installation", MessageBoxButtons.OK, MessageBoxIcon.Error);
            ShowStep(3);
        }
    }

    private void FinishAndClose()
    {
        if (_chkLaunchAfter.Visible && _chkLaunchAfter.Checked && !_rbUninstall.Checked)
        {
            var exePath = Path.Combine(_txtInstallDir.Text.Trim(), "GStockSW4.exe");
            if (File.Exists(exePath))
            {
                try
                {
                    Process.Start(new ProcessStartInfo(exePath)
                    {
                        WorkingDirectory = _txtInstallDir.Text.Trim(),
                        UseShellExecute = true
                    });
                }
                catch { }
            }
        }
        Close();
    }

    private void RelaunchAsAdministrator()
    {
        var selfPath = Environment.ProcessPath;
        if (string.IsNullOrWhiteSpace(selfPath) || !File.Exists(selfPath)) return;

        try
        {
            Process.Start(new ProcessStartInfo(selfPath) { UseShellExecute = true, Verb = "runas" });
            Application.Exit();
        }
        catch { }
    }

    /// <summary>
    /// Captures visual screenshots of each wizard step for automated verification.
    /// </summary>
    internal void CaptureWizardScreenshots(string outDir)
    {
        Directory.CreateDirectory(outDir);
        StartPosition = FormStartPosition.Manual;
        Location = new Point(-32000, -32000);
        Show();
        for (int s = 0; s <= 5; s++)
        {
            if (s == 4)
            {
                _progBar.Value = 65;
                _lblProgPercent.Text = "65 %";
                _lblProgStatus.Text = "Extraction de GStockSW4 et configuration réseau LAN...";
            }
            if (s == 5)
                _lblDoneSummary.Text = "GStockSW4 installé avec succès dans C:\\Program Files\\GStockSW4.\nConfiguration réseau : Serveur (.\\SQLEXPRESS).";

            ShowStep(s);
            Refresh();
            Application.DoEvents();
            using var bmp = new Bitmap(Width, Height);
            DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
            bmp.Save(Path.Combine(outDir, $"wizard_step_{s}.png"), ImageFormat.Png);
        }

        _rbUninstall.Checked = true;
        ShowStep(2);
        Refresh();
        Application.DoEvents();
        using (var unBmp = new Bitmap(Width, Height))
        {
            DrawToBitmap(unBmp, new Rectangle(0, 0, Width, Height));
            unBmp.Save(Path.Combine(outDir, "wizard_uninstall_step2.png"), ImageFormat.Png);
        }
        Close();
    }

    private static SetupGradientLabel CreateSection(string title, int x, int y, int width) => new()
    {
        Text = title,
        Location = new Point(x, y),
        Size = new Size(width, 24),
        LabelStyle = SetupLabelStyle.CenterLine,
        ColorFrom = Color.FromArgb(96, 175, 207),
        ColorTo = Color.FromArgb(53, 144, 194),
        ForeColor = Color.FromArgb(21, 98, 163),
        Font = new Font("Century Gothic", 9.5f, FontStyle.Bold),
        TextAlign = ContentAlignment.MiddleCenter
    };

    private static SetupGradientLabel CreateFieldLabel(string text, int x, int y, int width, int height) => new()
    {
        Text = text,
        Location = new Point(x, y),
        Size = new Size(width, height),
        LabelStyle = SetupLabelStyle.BottomLine,
        ColorFrom = Color.FromArgb(96, 175, 207),
        ColorTo = Color.FromArgb(53, 144, 194),
        ForeColor = SystemColors.WindowText,
        Font = new Font("Century Gothic", 8.8f, FontStyle.Bold),
        TextAlign = ContentAlignment.MiddleCenter
    };

    private static Label CreateValueBox(string text, int x, int y, int width) => new()
    {
        Text = text,
        Location = new Point(x, y),
        Size = new Size(width, 26),
        BackColor = Color.White,
        BorderStyle = BorderStyle.FixedSingle,
        ForeColor = Color.FromArgb(30, 42, 56),
        Font = new Font("Arial", 9.0f, FontStyle.Bold),
        TextAlign = ContentAlignment.MiddleLeft,
        AutoEllipsis = true,
        UseMnemonic = false,
        Padding = new Padding(6, 0, 6, 0)
    };

    private static Panel CreateBorderedCard(int x, int y, int width, int height)
    {
        var panel = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(width, height),
            BackColor = Color.White
        };
        panel.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(69, 170, 242), 1f);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        };
        return panel;
    }

    private static SetupGlowButton CreateBtn(string text, int x, int y, int width, int height, SetupButtonTone tone)
    {
        var b = new SetupGlowButton { Text = text, Location = new Point(x, y), Size = new Size(width, height) };
        b.ApplyTone(tone);
        return b;
    }

    private static string GenerateSessionPassword()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
        Span<byte> buf = stackalloc byte[12];
        RandomNumberGenerator.Fill(buf);
        var outChars = new char[12];
        for (int i = 0; i < outChars.Length; i++)
            outChars[i] = chars[buf[i] % chars.Length];
        return "Gs4!" + new string(outChars);
    }
}
