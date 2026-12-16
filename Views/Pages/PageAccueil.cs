using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Pages;

public partial class PageAccueil : UserControl
{
    private readonly AccountRepository _accountRepo = new();
    private bool _wired;

    public PageAccueil()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        if (_wired) return;
        _wired = true;

        Panel20.Visible = false;
        Label243.Visible = false;
        Edit129.Visible = false;
        Edit1298.Visible = true;
        Edit1298.BringToFront();
        Edit130.UseSystemPasswordChar = true;
        lbpc.Text = Environment.MachineName;

        Load += async (_, _) => await InitializeLoginStateAsync();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode && !SessionService.Instance.IsAuthenticated)
                await InitializeLoginStateAsync();
        };

        AdvShapeButton18.Click += async (_, _) => await TryLoginAsync();
        Edit130.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                await TryLoginAsync();
            }
        };
        Edit1298.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                Edit130.Focus();
            }
        };

        AdvGlowButton25.Click += async (_, _) => await TryConnectServerAsync();
        AdvLUEdit187.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                await TryConnectServerAsync();
            }
        };

        // Add LAN Network configuration shortcut button inside Panel125 without editing Designer.cs
        var btnLanConfig = new Button
        {
            Text = "Réseau LAN / Recherche Serveur...",
            Font = UiFontStore.GetFont("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.FromArgb(30, 92, 148),
            FlatStyle = FlatStyle.Flat,
            Size = new Size(230, 30),
            Location = new Point(AdvGlowButton25.Left, AdvGlowButton25.Bottom + 8),
            Cursor = Cursors.Hand
        };
        btnLanConfig.FlatAppearance.BorderSize = 0;
        btnLanConfig.Click += async (_, _) =>
        {
            using var dlg = new NetworkConfigForm();
            if (dlg.ShowDialog(FindForm()) == DialogResult.OK)
                await InitializeLoginStateAsync();
        };
        Panel125.Controls.Add(btnLanConfig);
        btnLanConfig.BringToFront();
    }

    public async Task InitializeLoginStateAsync()
    {
        Panel20.Visible = false;
        Label243.Visible = false;
        AdvLUEdit187.Text = SessionService.Instance.ServerName;

        bool connected = await SessionService.Instance.InitializeAsync();
        if (connected)
        {
            ShowLoginPanel();
            await LoadUsersAsync();
        }
        else
        {
            ShowServerConfigPanel();
        }
    }

    private void ShowLoginPanel()
    {
        Panel125.Visible = false;
        Panel7.Dock = DockStyle.Fill;
        Panel7.Visible = true;
        Panel7.BringToFront();
        Edit129.Visible = false;
        Edit1298.Visible = true;
        Edit1298.BringToFront();
        Edit130.Text = string.Empty;
        Label243.Visible = false;
    }

    private void ShowServerConfigPanel()
    {
        Panel7.Visible = false;
        Panel125.Dock = DockStyle.Fill;
        Panel125.Visible = true;
        Panel125.BringToFront();
    }

    private async Task LoadUsersAsync()
    {
        try
        {
            var users = await _accountRepo.GetSelectableUsersAsync();
            Edit1298.Items.Clear();
            foreach (var u in users)
                Edit1298.Items.Add(u.Nom);

            int adminIdx = Edit1298.Items.IndexOf("ADMIN");
            if (adminIdx >= 0)
                Edit1298.SelectedIndex = adminIdx;
            else if (Edit1298.Items.Count > 0)
                Edit1298.SelectedIndex = 0;

            Edit130.Focus();
        }
        catch (Exception ex)
        {
            Label243.Text = ex.Message;
            Label243.Visible = true;
        }
    }

    private async Task TryConnectServerAsync()
    {
        var server = string.IsNullOrWhiteSpace(AdvLUEdit187.Text)
            ? DatabaseSettings.DefaultServerName
            : AdvLUEdit187.Text.Trim();

        bool ok = await SessionService.Instance.InitializeAsync(server);
        if (ok)
        {
            ShowLoginPanel();
            await LoadUsersAsync();
        }
        else
        {
            MessageBox.Show(
                $"Impossible de se connecter à SQL Server ({server}):\n{SessionService.Instance.ConnectionError}",
                "Connexion SQL Server",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private async Task TryLoginAsync()
    {
        Label243.Visible = false;
        var username = Edit1298.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(username))
        {
            Label243.Text = "Veuillez sélectionner un utilisateur";
            Label243.Visible = true;
            Edit1298.Focus();
            return;
        }

        try
        {
            var user = await _accountRepo.AuthenticateAsync(username, Edit130.Text);
            if (user == null)
            {
                Label243.Text = "Nom de l'utilisateur ou mot de passe et incorrecte";
                Label243.Visible = true;
                Edit130.Text = string.Empty;
                Edit130.Focus();
                return;
            }

            Edit130.Text = string.Empty;
            await SessionService.Instance.SignInAsync(user);
            NavigationService.Instance.NavigateToPage("Home");
        }
        catch (Exception ex)
        {
            Label243.Text = ex.Message;
            Label243.Visible = true;
        }
    }
}
