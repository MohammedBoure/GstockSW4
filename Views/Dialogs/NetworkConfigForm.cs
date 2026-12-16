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
    private readonly Button _btnScan;
    private readonly TextBox _txtServer;
    private readonly RadioButton _rbAuthWindows;
    private readonly RadioButton _rbAuthSql;
    private readonly TextBox _txtSqlUser;
    private readonly TextBox _txtSqlPassword;
    private readonly Label _lblStatus;
    private readonly Button _btnTest;
    private readonly Button _btnSave;
    private readonly Button _btnCancel;

    private List<DiscoveredServerInfo> _discovered = [];

    public NetworkConfigForm()
    {
        Text = "Configuration Réseau LAN — GStockSW4";
        ClientSize = new Size(640, 520);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(245, 248, 252);
        Font = UiFontStore.GetFont("Segoe UI", 9.5f);

        var appIcon = UiImageStore.GetAppIcon();
        if (appIcon != null)
            Icon = appIcon;

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = Color.FromArgb(30, 92, 148)
        };
        var lblHeader = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            Font = UiFontStore.GetFont("Segoe UI", 12f, FontStyle.Bold),
            Text = "   Configuration Réseau & Serveur SQL",
            TextAlign = ContentAlignment.MiddleLeft
        };
        header.Controls.Add(lblHeader);
        Controls.Add(header);

        var grpRole = new GroupBox
        {
            Text = "Mode de fonctionnement de ce poste",
            Location = new Point(16, 68),
            Size = new Size(608, 60),
            ForeColor = Color.FromArgb(30, 92, 148),
            Font = UiFontStore.GetFont("Segoe UI", 9.5f, FontStyle.Bold)
        };
        _rbServer = new RadioButton
        {
            Text = "Poste Serveur (Principal + Diffuseur réseau)",
            Location = new Point(16, 25),
            Size = new Size(285, 24),
            ForeColor = Color.FromArgb(32, 42, 56),
            Font = UiFontStore.GetFont("Segoe UI", 9.5f)
        };
        _rbClient = new RadioButton
        {
            Text = "Poste Client (Connecté au Serveur LAN)",
            Location = new Point(315, 25),
            Size = new Size(280, 24),
            ForeColor = Color.FromArgb(32, 42, 56),
            Font = UiFontStore.GetFont("Segoe UI", 9.5f)
        };
        grpRole.Controls.AddRange([_rbServer, _rbClient]);
        Controls.Add(grpRole);

        var grpDiscovery = new GroupBox
        {
            Text = "Serveurs GStock / SQL détectés sur le réseau local (LAN)",
            Location = new Point(16, 136),
            Size = new Size(608, 138),
            ForeColor = Color.FromArgb(30, 92, 148),
            Font = UiFontStore.GetFont("Segoe UI", 9.5f, FontStyle.Bold)
        };
        _lvServers = new ListView
        {
            Location = new Point(12, 24),
            Size = new Size(462, 100),
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            MultiSelect = false,
            Font = UiFontStore.GetFont("Segoe UI", 9f)
        };
        _lvServers.Columns.Add("Machine", 130);
        _lvServers.Columns.Add("Adresse IP", 110);
        _lvServers.Columns.Add("Instance / Port", 120);
        _lvServers.Columns.Add("Source", 94);

        _btnScan = new Button
        {
            Text = "Rechercher\nServeurs LAN",
            Location = new Point(484, 24),
            Size = new Size(112, 50),
            BackColor = Color.FromArgb(30, 92, 148),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = UiFontStore.GetFont("Segoe UI", 9f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        _btnScan.FlatAppearance.BorderSize = 0;

        grpDiscovery.Controls.AddRange([_lvServers, _btnScan]);
        Controls.Add(grpDiscovery);

        var grpConn = new GroupBox
        {
            Text = "Paramètres de connexion SQL Server",
            Location = new Point(16, 282),
            Size = new Size(608, 146),
            ForeColor = Color.FromArgb(30, 92, 148),
            Font = UiFontStore.GetFont("Segoe UI", 9.5f, FontStyle.Bold)
        };

        var lblSrv = new Label
        {
            Text = "Adresse Serveur SQL :",
            Location = new Point(14, 28),
            Size = new Size(145, 22),
            ForeColor = Color.FromArgb(40, 50, 65),
            Font = UiFontStore.GetFont("Segoe UI", 9.5f)
        };
        _txtServer = new TextBox
        {
            Location = new Point(165, 25),
            Size = new Size(425, 24),
            Font = UiFontStore.GetFont("Segoe UI", 9.5f)
        };

        _rbAuthWindows = new RadioButton
        {
            Text = "Authentification Windows (Poste local)",
            Location = new Point(16, 62),
            Size = new Size(275, 22),
            ForeColor = Color.FromArgb(40, 50, 65),
            Font = UiFontStore.GetFont("Segoe UI", 9.5f)
        };
        _rbAuthSql = new RadioButton
        {
            Text = "Authentification SQL (Mode Réseau LAN)",
            Location = new Point(305, 62),
            Size = new Size(285, 22),
            ForeColor = Color.FromArgb(40, 50, 65),
            Font = UiFontStore.GetFont("Segoe UI", 9.5f)
        };

        var lblUsr = new Label
        {
            Text = "Utilisateur SQL :",
            Location = new Point(14, 98),
            Size = new Size(110, 22),
            ForeColor = Color.FromArgb(40, 50, 65),
            Font = UiFontStore.GetFont("Segoe UI", 9.5f)
        };
        _txtSqlUser = new TextBox
        {
            Location = new Point(128, 95),
            Size = new Size(165, 24),
            Font = UiFontStore.GetFont("Segoe UI", 9.5f)
        };

        var lblPwd = new Label
        {
            Text = "Mot de passe :",
            Location = new Point(308, 98),
            Size = new Size(98, 22),
            ForeColor = Color.FromArgb(40, 50, 65),
            Font = UiFontStore.GetFont("Segoe UI", 9.5f)
        };
        _txtSqlPassword = new TextBox
        {
            Location = new Point(410, 95),
            Size = new Size(180, 24),
            UseSystemPasswordChar = true,
            Font = UiFontStore.GetFont("Segoe UI", 9.5f)
        };

        grpConn.Controls.AddRange([lblSrv, _txtServer, _rbAuthWindows, _rbAuthSql, lblUsr, _txtSqlUser, lblPwd, _txtSqlPassword]);
        Controls.Add(grpConn);

        _lblStatus = new Label
        {
            Location = new Point(16, 438),
            Size = new Size(608, 26),
            ForeColor = Color.FromArgb(60, 80, 100),
            Font = UiFontStore.GetFont("Segoe UI", 9f),
            Text = "Prêt."
        };
        Controls.Add(_lblStatus);

        _btnTest = new Button
        {
            Text = "Tester la connexion",
            Location = new Point(16, 472),
            Size = new Size(165, 34),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 92, 148),
            FlatStyle = FlatStyle.Flat,
            Font = UiFontStore.GetFont("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        _btnTest.FlatAppearance.BorderColor = Color.FromArgb(30, 92, 148);

        _btnSave = new Button
        {
            Text = "Enregistrer & Connecter",
            Location = new Point(352, 472),
            Size = new Size(170, 34),
            BackColor = Color.FromArgb(22, 130, 76),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = UiFontStore.GetFont("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        _btnSave.FlatAppearance.BorderSize = 0;

        _btnCancel = new Button
        {
            Text = "Fermer",
            Location = new Point(530, 472),
            Size = new Size(94, 34),
            BackColor = Color.FromArgb(228, 234, 242),
            ForeColor = Color.FromArgb(40, 50, 65),
            FlatStyle = FlatStyle.Flat,
            Font = UiFontStore.GetFont("Segoe UI", 9.5f),
            Cursor = Cursors.Hand
        };
        _btnCancel.FlatAppearance.BorderSize = 0;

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
        _lblStatus.ForeColor = Color.FromArgb(30, 92, 148);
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
        _lblStatus.ForeColor = Color.FromArgb(30, 92, 148);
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
        _lblStatus.ForeColor = Color.FromArgb(30, 92, 148);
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
