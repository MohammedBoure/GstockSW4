using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Services;

namespace GStockSW4.Views.Dialogs;

/// <summary>
/// Interactive LAN Network & SQL Server configuration dialog supporting automatic
/// LAN server discovery, Serveur/Client role switching, and live connection testing.
/// </summary>
public sealed class NetworkConfigForm : Form
{
    private readonly RadioButton _rbServer;
    private readonly RadioButton _rbClient;
    private readonly ListView _lvServers;
    private readonly GlowButton _btnScan;
    private readonly LookupTextBox _txtServer;
    private readonly RadioButton _rbAuthWindows;
    private readonly RadioButton _rbAuthSql;
    private readonly LookupTextBox _txtSqlUser;
    private readonly LookupTextBox _txtSqlPassword;
    private readonly Label _lblStatus;
    private readonly GlowButton _btnTest;
    private readonly GlowButton _btnSave;
    private readonly GlowButton _btnCancel;

    private List<DiscoveredServerInfo> _discovered = [];

    public NetworkConfigForm()
    {
        GStockDialogTheme.ApplyDialogChrome(this, "Configuration Réseau & Serveur SQL", 660, 526);

        var secRole = GStockDialogTheme.CreateSectionHeader("Mode de fonctionnement de ce poste", 16, 46, 628);
        _rbServer = new RadioButton
        {
            Name = "rbServer",
            Text = "Poste Serveur (Principal + Diffuseur réseau)",
            Location = new Point(22, 76),
            Size = new Size(305, 24),
            ForeColor = SystemColors.WindowText,
            Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold)
        };
        _rbClient = new RadioButton
        {
            Name = "rbClient",
            Text = "Poste Client (Connecté au Serveur LAN)",
            Location = new Point(340, 76),
            Size = new Size(300, 24),
            ForeColor = SystemColors.WindowText,
            Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold)
        };
        Controls.AddRange([secRole, _rbServer, _rbClient]);

        var secDiscovery = GStockDialogTheme.CreateSectionHeader("Serveurs GStock / SQL détectés sur le réseau local (LAN)", 16, 110, 628);

        var lvBorder = new Panel
        {
            Location = new Point(16, 140),
            Size = new Size(494, 112),
            BackColor = Color.FromArgb(69, 170, 242),
            Padding = new Padding(1)
        };
        _lvServers = new ListView
        {
            Name = "lvServers",
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.None,
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            MultiSelect = false,
            BackColor = Color.White,
            Font = UiFontStore.GetFont("Arial", 9.0f)
        };
        _lvServers.Columns.Add("Machine", 130);
        _lvServers.Columns.Add("Adresse IP", 115);
        _lvServers.Columns.Add("Instance / Port", 135);
        _lvServers.Columns.Add("Source", 104);
        lvBorder.Controls.Add(_lvServers);

        _btnScan = GStockDialogTheme.CreateButton("Rechercher\nServeurs LAN", 518, 140, 126, 56, GStockButtonTone.Sky, null, "btnScan");
        Controls.AddRange([secDiscovery, lvBorder, _btnScan]);

        var secConn = GStockDialogTheme.CreateSectionHeader("Paramètres de connexion SQL Server", 16, 266, 628);

        var lblSrv = GStockDialogTheme.CreateFieldLabel("Adresse SQL", 16, 300, 130, 26);
        _txtServer = GStockDialogTheme.CreateTextBox("txtServer", 154, 300, 490, 26);

        _rbAuthWindows = new RadioButton
        {
            Name = "rbAuthWindows",
            Text = "Authentification Windows (Poste local)",
            Location = new Point(22, 336),
            Size = new Size(285, 24),
            ForeColor = SystemColors.WindowText,
            Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold)
        };
        _rbAuthSql = new RadioButton
        {
            Name = "rbAuthSql",
            Text = "Authentification SQL (Mode Réseau LAN)",
            Location = new Point(332, 336),
            Size = new Size(300, 24),
            ForeColor = SystemColors.WindowText,
            Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold)
        };

        var lblUsr = GStockDialogTheme.CreateFieldLabel("Utilisateur SQL", 16, 370, 130, 26);
        _txtSqlUser = GStockDialogTheme.CreateTextBox("txtSqlUser", 154, 370, 180, 26);

        var lblPwd = GStockDialogTheme.CreateFieldLabel("Mot de passe", 346, 370, 120, 26);
        _txtSqlPassword = GStockDialogTheme.CreateTextBox("txtSqlPassword", 474, 370, 170, 26, password: true);

        Controls.AddRange([secConn, lblSrv, _txtServer, _rbAuthWindows, _rbAuthSql, lblUsr, _txtSqlUser, lblPwd, _txtSqlPassword]);

        _lblStatus = new Label
        {
            Name = "lblStatus",
            Location = new Point(16, 412),
            Size = new Size(628, 30),
            BackColor = SystemColors.Control,
            ForeColor = Color.FromArgb(21, 98, 163),
            Font = UiFontStore.GetFont("Arial", 9.2f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Text = "Prêt."
        };
        Controls.Add(_lblStatus);

        _btnTest = GStockDialogTheme.CreateButton("Tester connexion", 16, 456, 175, 48, GStockButtonTone.Sky, null, "btnTest");
        _btnSave = GStockDialogTheme.CreateButton("Enregistrer & Connecter", 328, 456, 198, 48, GStockButtonTone.ConfirmGreen, null, "btnSave");
        _btnCancel = GStockDialogTheme.CreateButton("Fermer", 534, 456, 110, 48, GStockButtonTone.DangerRed, null, "btnCancel");

        Controls.AddRange([_btnTest, _btnSave, _btnCancel]);

        LoadCurrentConfig();

        _rbAuthWindows.CheckedChanged += (_, _) => UpdateAuthInputs();
        _rbAuthSql.CheckedChanged += (_, _) => UpdateAuthInputs();
        _rbServer.CheckedChanged += (_, _) =>
        {
            if (_rbServer.Checked && !DatabaseSettings.IsLocalServerName(_txtServer.Text))
                _txtServer.Text = DatabaseSettings.DefaultServerName;
        };
        _lvServers.SelectedIndexChanged += (_, _) => ApplySelectedServer();
        _lvServers.DoubleClick += (_, _) => ApplySelectedServer();
        _btnScan.Click += async (_, _) => await ScanLanAsync();
        _btnTest.Click += async (_, _) => await TestCurrentAsync();
        _btnSave.Click += async (_, _) => await SaveAndConnectAsync();
        _btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        Shown += async (_, _) => await ScanLanAsync();
    }

    private void LoadCurrentConfig()
    {
        var cfg = DatabaseSettings.LoadConfig();
        _rbServer.Checked = cfg.Role == NetworkRole.Server;
        _rbClient.Checked = cfg.Role == NetworkRole.Client;
        _txtServer.Text = cfg.ServerName;
        _rbAuthSql.Checked = cfg.UseSqlAuth;
        _rbAuthWindows.Checked = !cfg.UseSqlAuth;
        _txtSqlUser.Text = cfg.SqlUser;
        _txtSqlPassword.Text = cfg.GetSqlPassword();
        UpdateAuthInputs();
    }

    private void UpdateAuthInputs()
    {
        bool sql = _rbAuthSql.Checked;
        _txtSqlUser.Enabled = sql;
        _txtSqlPassword.Enabled = sql;
    }

    private void ApplySelectedServer()
    {
        if (_lvServers.SelectedIndices.Count == 0) return;
        int idx = _lvServers.SelectedIndices[0];
        if (idx < 0 || idx >= _discovered.Count) return;

        var info = _discovered[idx];
        bool isSelf = string.Equals(info.HostName, Environment.MachineName, StringComparison.OrdinalIgnoreCase);

        if (isSelf)
        {
            _rbServer.Checked = true;
            _txtServer.Text = string.IsNullOrWhiteSpace(info.SqlInstance) ? "." : $@".\{info.SqlInstance}";
        }
        else
        {
            _rbClient.Checked = true;
            _txtServer.Text = info.SuggestedServerAddress;
            if (string.Equals(info.AuthHint, "Sql", StringComparison.OrdinalIgnoreCase))
            {
                _rbAuthSql.Checked = true;
                if (!string.IsNullOrWhiteSpace(info.SqlUserHint) && string.IsNullOrWhiteSpace(_txtSqlUser.Text))
                    _txtSqlUser.Text = info.SqlUserHint;
            }
        }
    }

    private NetworkConfig BuildConfigFromInputs()
    {
        var cfg = DatabaseSettings.LoadConfig();
        cfg.Role = _rbClient.Checked ? NetworkRole.Client : NetworkRole.Server;
        cfg.ServerName = string.IsNullOrWhiteSpace(_txtServer.Text)
            ? DatabaseSettings.DefaultServerName
            : _txtServer.Text.Trim();
        cfg.UseSqlAuth = _rbAuthSql.Checked;
        cfg.SqlUser = _txtSqlUser.Text.Trim();
        cfg.SetSqlPassword(_txtSqlPassword.Text);
        return cfg;
    }

    private async Task ScanLanAsync()
    {
        _btnScan.Enabled = false;
        _lblStatus.ForeColor = Color.FromArgb(21, 98, 163);
        _lblStatus.Text = "Recherche des serveurs GStock / SQL sur le réseau LAN...";

        try
        {
            _discovered = await LanDiscoveryService.DiscoverServersAsync();
            _lvServers.Items.Clear();
            foreach (var srv in _discovered)
            {
                var inst = string.IsNullOrWhiteSpace(srv.SqlInstance)
                    ? $"Port {srv.SqlPort}"
                    : $"{srv.SqlInstance} ({srv.SqlPort})";
                var item = new ListViewItem([srv.HostName, srv.IpAddress, inst, srv.Source]);
                _lvServers.Items.Add(item);
            }

            _lblStatus.ForeColor = _discovered.Count > 0 ? Color.FromArgb(22, 130, 76) : Color.FromArgb(160, 100, 20);
            _lblStatus.Text = _discovered.Count > 0
                ? $"{_discovered.Count} serveur(s) détecté(s) sur le réseau."
                : "Aucun autre serveur détecté sur le réseau (vérifiez que le poste Serveur est allumé).";
        }
        catch (Exception ex)
        {
            _lblStatus.ForeColor = Color.Crimson;
            _lblStatus.Text = $"Erreur de scan : {ex.Message}";
        }
        finally
        {
            _btnScan.Enabled = true;
        }
    }

    private async Task TestCurrentAsync()
    {
        _btnTest.Enabled = false;
        _lblStatus.ForeColor = Color.FromArgb(21, 98, 163);
        _lblStatus.Text = "Test de connexion SQL en cours...";

        var cfg = BuildConfigFromInputs();
        var (ok, msg) = await SqlConnectionFactory.TestConnectionAsync(cfg);

        _lblStatus.ForeColor = ok ? Color.FromArgb(22, 130, 76) : Color.Crimson;
        _lblStatus.Text = ok ? $"Connexion réussie : {cfg.ServerName}" : $"Échec : {msg}";
        _btnTest.Enabled = true;
    }

    private async Task SaveAndConnectAsync()
    {
        _btnSave.Enabled = false;
        _lblStatus.ForeColor = Color.FromArgb(21, 98, 163);
        _lblStatus.Text = "Connexion et enregistrement de la configuration réseau...";

        var cfg = BuildConfigFromInputs();
        bool ok = await SessionService.Instance.InitializeAsync(cfg, saveOnSuccess: true);
        if (ok)
        {
            if (cfg.Role == NetworkRole.Server)
                LanDiscoveryService.Instance.StartServerBeacon(cfg);
            else
                LanDiscoveryService.Instance.StopServerBeacon();

            DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            _lblStatus.ForeColor = Color.Crimson;
            _lblStatus.Text = $"Impossible de se connecter : {SessionService.Instance.ConnectionError}";
            _btnSave.Enabled = true;
        }
    }
}
