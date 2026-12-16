using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Security.Cryptography;
using System.Windows.Forms;
using GStockSW4.Setup.Models;
using GStockSW4.Setup.Services;

namespace GStockSW4.Setup.UI;

/// <summary>
/// Smart GStockSW4 Installer Wizard: auto-detects existing installs, local SQL Server,
/// and LAN GStock servers, then executes the installation behind the GStock Splash progress window.
/// </summary>
public sealed class SetupWizardForm : Form
{
    private readonly ExistingInstallationInfo _existing;
    private readonly List<LocalSqlInstanceInfo> _localSql;
    private List<DiscoveredLanServer> _lanServers = [];

    private readonly Label _lblDetectionBanner;
    private readonly RadioButton _rbServer;
    private readonly RadioButton _rbClient;
    private readonly RadioButton _rbUpdate;
    private readonly RadioButton _rbReconfig;
    private readonly RadioButton _rbUninstall;

    private readonly TextBox _txtInstallDir;
    private readonly Button _btnBrowseDir;

    private readonly Panel _pnlServerOptions;
    private readonly ComboBox _cmbLocalSql;
    private readonly CheckBox _chkInitDb;
    private readonly CheckBox _chkEnableLanShare;
    private readonly TextBox _txtServerSqlUser;
    private readonly TextBox _txtServerSqlPass;
    private readonly Button _btnCopyCredentials;

    private readonly Panel _pnlClientOptions;
    private readonly ListView _lvLanServers;
    private readonly Button _btnRefreshLan;
    private readonly TextBox _txtClientServer;
    private readonly RadioButton _rbClientAuthSql;
    private readonly RadioButton _rbClientAuthWin;
    private readonly TextBox _txtClientUser;
    private readonly TextBox _txtClientPass;
    private readonly Button _btnTestClient;
    private readonly Label _lblTestResult;

    private readonly CheckBox _chkDesktopShortcut;
    private readonly CheckBox _chkStartMenuShortcut;
    private readonly CheckBox _chkLaunchAfter;
    private readonly Button _btnElevate;
    private readonly Button _btnInstall;
    private readonly Button _btnCancel;

    private readonly Panel _pnlWizardBody;
    private readonly Panel _pnlDoneView;
    private readonly Label _lblDoneSummary;
    private readonly Button _btnFinish;

    public SetupWizardForm(bool uninstallRequested = false)
    {
        _existing = EnvironmentDetector.DetectExistingInstall();
        _localSql = EnvironmentDetector.DetectLocalSqlInstances();

        Text = "Installation Intelligente — GStockSW4";
        ClientSize = new Size(760, 620);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 248, 252);
        Font = new Font("Segoe UI", 9.5f);

        var ico = EmbeddedAssetLoader.LoadAppIcon();
        if (ico != null)
            Icon = ico;

        // Top G-STOCK Brand Header
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 76,
            BackColor = Color.White
        };
        var accent = new Panel
        {
            Dock = DockStyle.Top,
            Height = 5,
            BackColor = Color.FromArgb(30, 92, 148)
        };
        var picLogo = new PictureBox
        {
            Location = new Point(18, 16),
            Size = new Size(340, 44),
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = EmbeddedAssetLoader.LoadImage("GStockSW4.Setup.logo.png")
        };
        var lblHeaderRight = new Label
        {
            Location = new Point(370, 14),
            Size = new Size(372, 48),
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = Color.FromArgb(30, 92, 148),
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Text = "Assistant d'installation & Réseau LAN\nVersion 4.0"
        };
        var headerSep = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 1,
            BackColor = Color.FromArgb(215, 224, 236)
        };
        header.Controls.AddRange([accent, picLogo, lblHeaderRight, headerSep]);
        Controls.Add(header);

        // Smart detection status bar
        _lblDetectionBanner = new Label
        {
            Dock = DockStyle.Top,
            Height = 32,
            BackColor = Color.FromArgb(232, 242, 252),
            ForeColor = Color.FromArgb(20, 72, 128),
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(16, 0, 16, 0),
            Text = BuildInitialDetectionText()
        };
        Controls.Add(_lblDetectionBanner);
        _lblDetectionBanner.BringToFront();

        // Main Wizard Container
        _pnlWizardBody = new Panel
        {
            Location = new Point(0, 108),
            Size = new Size(760, 456),
            BackColor = Color.FromArgb(245, 248, 252)
        };

        // 1. Mode Selection Group
        var grpMode = new GroupBox
        {
            Text = "1. Choisissez le type d'installation",
            Location = new Point(16, 8),
            Size = new Size(728, 122),
            ForeColor = Color.FromArgb(30, 92, 148),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };

        _rbServer = new RadioButton
        {
            Text = "Poste Serveur (Principal + Base SQL)",
            Location = new Point(14, 26),
            Size = new Size(340, 24),
            ForeColor = Color.FromArgb(30, 40, 52),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };
        _rbClient = new RadioButton
        {
            Text = "Poste Client (Réseau LAN → Serveur)",
            Location = new Point(372, 26),
            Size = new Size(340, 24),
            ForeColor = Color.FromArgb(30, 40, 52),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };
        _rbUpdate = new RadioButton
        {
            Text = "Mettre à jour / Réparer l'installation",
            Location = new Point(14, 58),
            Size = new Size(340, 24),
            ForeColor = Color.FromArgb(30, 40, 52),
            Font = new Font("Segoe UI", 9.5f),
            Enabled = _existing.IsInstalled
        };
        _rbReconfig = new RadioButton
        {
            Text = "Reconfigurer uniquement le réseau",
            Location = new Point(372, 58),
            Size = new Size(340, 24),
            ForeColor = Color.FromArgb(30, 40, 52),
            Font = new Font("Segoe UI", 9.5f),
            Enabled = _existing.IsInstalled
        };
        _rbUninstall = new RadioButton
        {
            Text = "Désinstaller GStockSW4 (conserve la base SQL)",
            Location = new Point(14, 88),
            Size = new Size(420, 24),
            ForeColor = Color.FromArgb(165, 42, 42),
            Font = new Font("Segoe UI", 9.5f),
            Enabled = _existing.IsInstalled
        };
        grpMode.Controls.AddRange([_rbServer, _rbClient, _rbUpdate, _rbReconfig, _rbUninstall]);
        _pnlWizardBody.Controls.Add(grpMode);

        // 2. Install Directory Row
        var lblDir = new Label
        {
            Text = "Dossier d'installation :",
            Location = new Point(18, 140),
            Size = new Size(148, 24),
            ForeColor = Color.FromArgb(40, 50, 65)
        };
        _txtInstallDir = new TextBox
        {
            Location = new Point(170, 138),
            Size = new Size(478, 24),
            Text = _existing.IsInstalled ? _existing.InstallPath : EnvironmentDetector.DefaultInstallDir
        };
        _btnBrowseDir = new Button
        {
            Text = "Parcourir...",
            Location = new Point(656, 137),
            Size = new Size(88, 26),
            BackColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        _pnlWizardBody.Controls.AddRange([lblDir, _txtInstallDir, _btnBrowseDir]);

        // 3A. Server Configuration Panel
        _pnlServerOptions = new Panel
        {
            Location = new Point(16, 172),
            Size = new Size(728, 224),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };
        var lblSrvTitle = new Label
        {
            Text = "Configuration Poste Serveur & Partage Réseau LAN",
            Location = new Point(12, 10),
            Size = new Size(700, 22),
            ForeColor = Color.FromArgb(30, 92, 148),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };
        var lblSqlInst = new Label
        {
            Text = "Instance SQL Server locale :",
            Location = new Point(14, 42),
            Size = new Size(185, 22)
        };
        _cmbLocalSql = new ComboBox
        {
            Location = new Point(205, 39),
            Size = new Size(340, 25),
            DropDownStyle = ComboBoxStyle.DropDown
        };
        foreach (var inst in _localSql)
            _cmbLocalSql.Items.Add(inst.ConnectionTarget);
        if (_cmbLocalSql.Items.Count > 0)
            _cmbLocalSql.SelectedIndex = 0;
        else
            _cmbLocalSql.Text = @".\SQLEXPRESS";

        _chkInitDb = new CheckBox
        {
            Text = "Initialiser la base [gstock] si elle n'existe pas encore (ne modifie pas une base existante)",
            Location = new Point(16, 74),
            Size = new Size(690, 24),
            Checked = true
        };
        _chkEnableLanShare = new CheckBox
        {
            Text = "Activer automatiquement le mode Réseau LAN (TCP/IP 1433 + SQL Browser + Pare-feu + Compte SQL)",
            Location = new Point(16, 102),
            Size = new Size(690, 24),
            Checked = true,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(20, 95, 65)
        };

        var lblLanUser = new Label { Text = "Compte SQL Réseau :", Location = new Point(36, 136), Size = new Size(140, 22) };
        _txtServerSqlUser = new TextBox { Location = new Point(180, 134), Size = new Size(150, 24), Text = "gstock_lan" };
        var lblLanPwd = new Label { Text = "Mot de passe généré :", Location = new Point(342, 136), Size = new Size(142, 22) };
        _txtServerSqlPass = new TextBox { Location = new Point(486, 134), Size = new Size(135, 24), Text = GenerateSessionPassword() };
        _btnCopyCredentials = new Button
        {
            Text = "Copier",
            Location = new Point(628, 133),
            Size = new Size(80, 26),
            BackColor = Color.FromArgb(232, 240, 250),
            FlatStyle = FlatStyle.Flat
        };

        var lblLanHint = new Label
        {
            Location = new Point(16, 168),
            Size = new Size(694, 46),
            ForeColor = Color.FromArgb(75, 90, 110),
            Font = new Font("Segoe UI", 8.5f),
            Text = $"Adresse IP de ce poste sur le réseau LAN : {EnvironmentDetector.GetPrimaryLanIpv4()},1433\n" +
                   "Notez le compte SQL et mot de passe ci-dessus pour connecter les Postes Clients (ou utilisez la détection automatique)."
        };

        _pnlServerOptions.Controls.AddRange([
            lblSrvTitle, lblSqlInst, _cmbLocalSql, _chkInitDb, _chkEnableLanShare,
            lblLanUser, _txtServerSqlUser, lblLanPwd, _txtServerSqlPass, _btnCopyCredentials, lblLanHint
        ]);
        _pnlWizardBody.Controls.Add(_pnlServerOptions);

        // 3B. Client Configuration Panel
        _pnlClientOptions = new Panel
        {
            Location = new Point(16, 172),
            Size = new Size(728, 224),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Visible = false
        };
        var lblCliTitle = new Label
        {
            Text = "Serveurs GStock / SQL détectés sur le réseau local (cliquez pour sélectionner)",
            Location = new Point(12, 8),
            Size = new Size(575, 22),
            ForeColor = Color.FromArgb(30, 92, 148),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };
        _btnRefreshLan = new Button
        {
            Text = "Actualiser LAN",
            Location = new Point(596, 6),
            Size = new Size(118, 26),
            BackColor = Color.FromArgb(30, 92, 148),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
        };
        _btnRefreshLan.FlatAppearance.BorderSize = 0;

        _lvLanServers = new ListView
        {
            Location = new Point(12, 36),
            Size = new Size(702, 78),
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            MultiSelect = false
        };
        _lvLanServers.Columns.Add("Poste Serveur", 160);
        _lvLanServers.Columns.Add("Adresse IP", 125);
        _lvLanServers.Columns.Add("Adresse SQL suggérée", 210);
        _lvLanServers.Columns.Add("Source", 185);

        var lblCliSrv = new Label { Text = "Adresse Serveur :", Location = new Point(12, 124), Size = new Size(120, 22) };
        _txtClientServer = new TextBox { Location = new Point(135, 121), Size = new Size(250, 24), Text = _existing.CurrentServer };

        _rbClientAuthSql = new RadioButton { Text = "Auth SQL", Location = new Point(398, 122), Size = new Size(95, 22), Checked = true };
        _rbClientAuthWin = new RadioButton { Text = "Windows", Location = new Point(496, 122), Size = new Size(95, 22) };

        _btnTestClient = new Button
        {
            Text = "Tester",
            Location = new Point(604, 120),
            Size = new Size(110, 26),
            BackColor = Color.FromArgb(232, 242, 252),
            ForeColor = Color.FromArgb(30, 92, 148),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };

        var lblCliUsr = new Label { Text = "Utilisateur SQL :", Location = new Point(12, 156), Size = new Size(120, 22) };
        _txtClientUser = new TextBox { Location = new Point(135, 154), Size = new Size(180, 24), Text = string.IsNullOrWhiteSpace(_existing.CurrentSqlUser) ? "gstock_lan" : _existing.CurrentSqlUser };
        var lblCliPwd = new Label { Text = "Mot de passe :", Location = new Point(328, 156), Size = new Size(105, 22) };
        _txtClientPass = new TextBox { Location = new Point(438, 154), Size = new Size(276, 24), UseSystemPasswordChar = true };

        _lblTestResult = new Label
        {
            Location = new Point(12, 188),
            Size = new Size(702, 26),
            ForeColor = Color.FromArgb(70, 88, 110),
            Font = new Font("Segoe UI", 8.5f),
            Text = "Sélectionnez un serveur ci-dessus ou saisissez IP,1433 puis cliquez sur Tester."
        };

        _pnlClientOptions.Controls.AddRange([
            lblCliTitle, _btnRefreshLan, _lvLanServers, lblCliSrv, _txtClientServer,
            _rbClientAuthSql, _rbClientAuthWin, _btnTestClient,
            lblCliUsr, _txtClientUser, lblCliPwd, _txtClientPass, _lblTestResult
        ]);
        _pnlWizardBody.Controls.Add(_pnlClientOptions);

        // 4. Shortcuts Checkboxes
        _chkDesktopShortcut = new CheckBox
        {
            Text = "Créer un raccourci sur le Bureau (avec l'icône GStock)",
            Location = new Point(18, 408),
            Size = new Size(365, 24),
            Checked = true
        };
        _chkStartMenuShortcut = new CheckBox
        {
            Text = "Ajouter au Menu Démarrer Windows",
            Location = new Point(395, 408),
            Size = new Size(310, 24),
            Checked = true
        };
        _pnlWizardBody.Controls.AddRange([_chkDesktopShortcut, _chkStartMenuShortcut]);
        Controls.Add(_pnlWizardBody);

        // Completion View (hidden until finished)
        _pnlDoneView = new Panel
        {
            Location = new Point(0, 108),
            Size = new Size(760, 456),
            BackColor = Color.FromArgb(245, 248, 252),
            Visible = false
        };
        var cardDone = new Panel
        {
            Location = new Point(36, 36),
            Size = new Size(688, 340),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };
        var lblDoneTitle = new Label
        {
            Location = new Point(24, 24),
            Size = new Size(640, 36),
            ForeColor = Color.FromArgb(22, 130, 76),
            Font = new Font("Segoe UI", 15f, FontStyle.Bold),
            Text = "Opération terminée avec succès !"
        };
        _lblDoneSummary = new Label
        {
            Location = new Point(24, 76),
            Size = new Size(640, 190),
            ForeColor = Color.FromArgb(40, 52, 68),
            Font = new Font("Segoe UI", 10.5f),
            Text = string.Empty
        };
        _chkLaunchAfter = new CheckBox
        {
            Location = new Point(24, 286),
            Size = new Size(380, 28),
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 92, 148),
            Text = "Lancer GStockSW4 maintenant",
            Checked = true
        };
        cardDone.Controls.AddRange([lblDoneTitle, _lblDoneSummary, _chkLaunchAfter]);
        _pnlDoneView.Controls.Add(cardDone);
        Controls.Add(_pnlDoneView);

        // Footer Action Bar
        var footerBar = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 56,
            BackColor = Color.White
        };
        var footerSep = new Panel
        {
            Dock = DockStyle.Top,
            Height = 1,
            BackColor = Color.FromArgb(215, 224, 236)
        };
        _btnElevate = new Button
        {
            Text = "Mode Administrateur (Requis pour Pare-feu/SQL LAN)",
            Location = new Point(16, 12),
            Size = new Size(355, 32),
            BackColor = Color.FromArgb(255, 244, 224),
            ForeColor = Color.FromArgb(145, 85, 10),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            Visible = !EnvironmentDetector.IsRunningAsAdministrator()
        };
        _btnElevate.FlatAppearance.BorderColor = Color.FromArgb(220, 165, 65);

        _btnInstall = new Button
        {
            Text = "Installer GStockSW4",
            Location = new Point(470, 10),
            Size = new Size(170, 36),
            BackColor = Color.FromArgb(22, 130, 76),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        _btnInstall.FlatAppearance.BorderSize = 0;

        _btnCancel = new Button
        {
            Text = "Annuler",
            Location = new Point(650, 10),
            Size = new Size(94, 36),
            BackColor = Color.FromArgb(228, 234, 242),
            ForeColor = Color.FromArgb(40, 50, 65),
            FlatStyle = FlatStyle.Flat
        };
        _btnCancel.FlatAppearance.BorderSize = 0;

        _btnFinish = new Button
        {
            Text = "Terminer",
            Location = new Point(574, 10),
            Size = new Size(170, 36),
            BackColor = Color.FromArgb(30, 92, 148),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Visible = false
        };
        _btnFinish.FlatAppearance.BorderSize = 0;

        footerBar.Controls.AddRange([footerSep, _btnElevate, _btnInstall, _btnCancel, _btnFinish]);
        Controls.Add(footerBar);

        // Select intelligent default mode
        SelectSmartDefaultMode(uninstallRequested);

        // Wire events
        _rbServer.CheckedChanged += (_, _) => UpdateModeVisibility();
        _rbClient.CheckedChanged += (_, _) => UpdateModeVisibility();
        _rbUpdate.CheckedChanged += (_, _) => UpdateModeVisibility();
        _rbReconfig.CheckedChanged += (_, _) => UpdateModeVisibility();
        _rbUninstall.CheckedChanged += (_, _) => UpdateModeVisibility();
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
        _btnElevate.Click += (_, _) => RelaunchAsAdministrator();
        _btnInstall.Click += async (_, _) => await RunInstallationAsync();
        _btnCancel.Click += (_, _) => Close();
        _btnFinish.Click += (_, _) => FinishAndClose();

        Shown += async (_, _) => await RefreshLanServersAsync(autoSelectIfFreshClient: !_existing.IsInstalled && _localSql.Count == 0);
    }

    private string BuildInitialDetectionText()
    {
        var parts = new List<string>();
        if (_existing.IsInstalled)
            parts.Add($"Installation détectée ({_existing.CurrentRole} : {_existing.InstallPath})");
        else
            parts.Add("Nouvelle installation");

        if (_localSql.Count > 0)
            parts.Add($"SQL local détecté ({string.Join(", ", _localSql.Select(i => i.ConnectionTarget))})");
        else
            parts.Add("Aucun SQL local détecté");

        if (EnvironmentDetector.IsRunningAsAdministrator())
            parts.Add("Droits Admin : OK");

        return string.Join("   •   ", parts);
    }

    private void SelectSmartDefaultMode(bool uninstallRequested)
    {
        if (uninstallRequested && _existing.IsInstalled)
            _rbUninstall.Checked = true;
        else if (_existing.IsInstalled)
            _rbUpdate.Checked = true;
        else if (_localSql.Count > 0)
            _rbServer.Checked = true;
        else
            _rbClient.Checked = true;

        UpdateModeVisibility();
    }

    private void UpdateModeVisibility()
    {
        _pnlServerOptions.Visible = _rbServer.Checked ||
            (_rbReconfig.Checked && !string.Equals(_existing.CurrentRole, "Client", StringComparison.OrdinalIgnoreCase));
        _pnlClientOptions.Visible = _rbClient.Checked ||
            (_rbReconfig.Checked && string.Equals(_existing.CurrentRole, "Client", StringComparison.OrdinalIgnoreCase));

        bool allowShortcuts = !_rbUninstall.Checked;
        _chkDesktopShortcut.Visible = allowShortcuts;
        _chkStartMenuShortcut.Visible = allowShortcuts;
        _txtInstallDir.Enabled = !_rbReconfig.Checked && !_rbUninstall.Checked;
        _btnBrowseDir.Enabled = _txtInstallDir.Enabled;

        _btnInstall.Text = _rbUninstall.Checked ? "Désinstaller" :
                           _rbUpdate.Checked ? "Mettre à jour" :
                           _rbReconfig.Checked ? "Appliquer Réseau" : "Installer GStockSW4";
        _btnInstall.BackColor = _rbUninstall.Checked
            ? Color.FromArgb(180, 48, 48)
            : Color.FromArgb(22, 130, 76);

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

    private async Task RefreshLanServersAsync(bool autoSelectIfFreshClient = false)
    {
        _btnRefreshLan.Enabled = false;
        _lblTestResult.ForeColor = Color.FromArgb(30, 92, 148);
        _lblTestResult.Text = "Scan du réseau local en cours...";

        try
        {
            _lanServers = await LanServerScanner.ScanAsync();
            _lvLanServers.Items.Clear();
            foreach (var s in _lanServers)
            {
                _lvLanServers.Items.Add(new ListViewItem([s.HostName, s.IpAddress, s.SuggestedServerAddress, s.Source]));
            }

            if (_lanServers.Count > 0)
            {
                var remoteHit = _lanServers.FirstOrDefault(s =>
                    !string.Equals(s.HostName, Environment.MachineName, StringComparison.OrdinalIgnoreCase));

                if (autoSelectIfFreshClient && remoteHit != null)
                {
                    _rbClient.Checked = true;
                    _lblDetectionBanner.Text = $"Serveur GStock détecté sur le réseau : {remoteHit.HostName} ({remoteHit.IpAddress})";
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
        _lblTestResult.ForeColor = Color.FromArgb(30, 92, 148);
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

        bool useClientFields = mode == SetupInstallMode.Client ||
            (mode == SetupInstallMode.ReconfigureNetwork && _pnlClientOptions.Visible);

        return new InstallOptions
        {
            Mode = mode,
            InstallDir = _txtInstallDir.Text.Trim(),
            ServerAddress = useClientFields
                ? _txtClientServer.Text.Trim()
                : (string.IsNullOrWhiteSpace(_cmbLocalSql.Text) ? @".\SQLEXPRESS" : _cmbLocalSql.Text.Trim()),
            DatabaseName = "gstock",
            UseSqlAuth = useClientFields ? _rbClientAuthSql.Checked : _chkEnableLanShare.Checked,
            SqlUser = useClientFields ? _txtClientUser.Text.Trim() : _txtServerSqlUser.Text.Trim(),
            SqlPassword = useClientFields ? _txtClientPass.Text : _txtServerSqlPass.Text,
            InitializeDatabaseIfMissing = _chkInitDb.Checked,
            ConfigureLanFirewallAndSql = _chkEnableLanShare.Checked,
            CreateDesktopShortcut = _chkDesktopShortcut.Checked,
            CreateStartMenuShortcut = _chkStartMenuShortcut.Checked
        };
    }

    private async Task RunInstallationAsync()
    {
        var opts = CollectOptions();
        if (string.IsNullOrWhiteSpace(opts.InstallDir))
        {
            MessageBox.Show(this, "Veuillez indiquer un dossier d'installation valide.", "GStockSW4", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (opts.Mode == SetupInstallMode.Uninstall)
        {
            if (MessageBox.Show(
                    this,
                    "Voulez-vous vraiment désinstaller GStockSW4 ?\n(La base de données SQL Server [gstock] sera conservée.)",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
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

        Hide();
        var subtitle = opts.Mode switch
        {
            SetupInstallMode.Server => "Installation Poste Serveur & Réseau GStockSW4",
            SetupInstallMode.Client => "Installation Poste Client Réseau GStockSW4",
            SetupInstallMode.UpdateRepair => "Mise à jour / Réparation GStockSW4",
            SetupInstallMode.Uninstall => "Désinstallation de GStockSW4",
            _ => "Configuration Réseau GStockSW4"
        };

        using var splashProgress = new SetupSplashProgressForm(subtitle);
        splashProgress.Show();
        Application.DoEvents();

        var progress = new Progress<(int pct, string msg)>(p => splashProgress.UpdateProgress(p.pct, p.msg));

        try
        {
            var res = await InstallerEngine.ExecuteAsync(opts, progress);
            splashProgress.UpdateProgress(100, "Terminé.");
            await Task.Delay(350);
            splashProgress.Close();

            Show();
            if (!res.Success)
            {
                MessageBox.Show(this, res.SummaryMessage, "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _lblDoneSummary.Text = res.SummaryMessage;
            _chkLaunchAfter.Visible = opts.Mode != SetupInstallMode.Uninstall;
            _chkLaunchAfter.Checked = opts.Mode != SetupInstallMode.Uninstall;
            _pnlWizardBody.Visible = false;
            _pnlDoneView.Visible = true;
            _btnInstall.Visible = false;
            _btnCancel.Visible = false;
            _btnElevate.Visible = false;
            _btnFinish.Visible = true;
        }
        catch (Exception ex)
        {
            splashProgress.Close();
            Show();
            MessageBox.Show(this, $"Erreur pendant l'installation :\n{ex.Message}", "Erreur d'installation", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        if (string.IsNullOrWhiteSpace(selfPath) || !File.Exists(selfPath))
            return;

        try
        {
            Process.Start(new ProcessStartInfo(selfPath)
            {
                UseShellExecute = true,
                Verb = "runas"
            });
            Application.Exit();
        }
        catch
        {
            // User declined UAC prompt
        }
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
