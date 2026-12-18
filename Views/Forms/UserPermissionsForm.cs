using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class UserPermissionsForm : Form
{
    private readonly AccountRepository _accountRepo = new();
    private readonly LogRepository _logRepo = new();
    private ComboBox _cmbUser = null!;
    private List<Account> _users = [];

    public UserPermissionsForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        DoubleBuffered = true;
        KeyPreview = true;
        GradientLabel144.Text = "Permissions Utilisateurs";

        var lblUser = new GradientLabel
        {
            Text = "Utilisateur :",
            Location = new Point(340, 82),
            Size = new Size(95, 24),
            Font = UiFontStore.GetFont("Arial", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(21, 98, 163),
            TextAlign = ContentAlignment.MiddleLeft,
            GradientStyle = GradientLabelStyle.BottomLine,
            ColorFrom = Color.FromArgb(96, 175, 207),
            ColorTo = Color.FromArgb(53, 144, 194),
            IsTransparentBackground = true
        };
        _cmbUser = new ComboBox
        {
            Name = "cmbUser",
            Location = new Point(442, 79),
            Size = new Size(290, 26),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = UiFontStore.GetFont("Segoe UI", 9.5f, FontStyle.Bold)
        };
        Controls.AddRange([lblUser, _cmbUser]);

        var lblDel = new GradientLabel
        {
            Text = "Supprimer Factures / Bons :",
            Location = new Point(340, 224),
            Size = new Size(245, 24),
            Font = UiFontStore.GetFont("Arial", 9.5f, FontStyle.Bold),
            ForeColor = Color.Black,
            TextAlign = ContentAlignment.MiddleLeft,
            GradientStyle = GradientLabelStyle.BottomLine,
            ColorFrom = Color.FromArgb(96, 175, 207),
            ColorTo = Color.FromArgb(53, 144, 194),
            IsTransparentBackground = true
        };
        var lblProfit = new GradientLabel
        {
            Text = "Voir Bénéfices && Coûts Achat :",
            Location = new Point(340, 272),
            Size = new Size(245, 24),
            Font = UiFontStore.GetFont("Arial", 9.5f, FontStyle.Bold),
            ForeColor = Color.Black,
            TextAlign = ContentAlignment.MiddleLeft,
            GradientStyle = GradientLabelStyle.BottomLine,
            ColorFrom = Color.FromArgb(96, 175, 207),
            ColorTo = Color.FromArgb(53, 144, 194),
            IsTransparentBackground = true
        };
        Controls.AddRange([lblDel, lblProfit]);

        var btnSave = new GlowButton
        {
            Name = "btnSavePermissions",
            Text = "Enregistrer",
            Location = new Point(442, 520),
            Size = new Size(290, 42),
            BackColor = Color.FromArgb(30, 92, 148),
            BackColorFrom = Color.FromArgb(45, 130, 195),
            BackColorTo = Color.FromArgb(21, 98, 163),
            HotColor = Color.FromArgb(69, 170, 242),
            DownColor = Color.FromArgb(21, 98, 163),
            BorderColor = Color.FromArgb(21, 98, 163),
            ForeColor = Color.White,
            HotForeColor = Color.White,
            Font = UiFontStore.GetFont("Segoe UI", 10f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        Controls.Add(btnSave);

        var toggleButtons = new[]
        {
            AdvMetroButton1, AdvMetroButton2, AdvMetroButton3, AdvMetroButton4,
            AdvMetroButton5, AdvMetroButton6, AdvMetroButton7, AdvMetroButton8,
            AdvMetroButton9, AdvMetroButton10, AdvMetroButton11, AdvMetroButton12
        };

        foreach (var btn in toggleButtons)
        {
            btn.Size = new Size(Math.Max(btn.Width, 64), Math.Max(btn.Height, 28));
            btn.Font = UiFontStore.GetFont("Segoe UI", 8.5f, FontStyle.Bold);
            btn.Tag = true;
            ApplyStateVisual(btn, true);
            btn.Click += (_, _) =>
            {
                var next = !(btn.Tag as bool? ?? true);
                btn.Tag = next;
                ApplyStateVisual(btn, next);
            };
        }

        _cmbUser.SelectedIndexChanged += (_, _) => LoadSelectedUserPermissions();
        btnSave.Click += async (_, _) => await SaveSelectedUserPermissionsAsync();
        Load += async (_, _) => await LoadUsersAsync();

        AdvMetroButton13.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task LoadUsersAsync()
    {
        try
        {
            _users = (await _accountRepo.GetSelectableUsersAsync()).ToList();
            _cmbUser.Items.Clear();
            foreach (var u in _users)
                _cmbUser.Items.Add($"{u.Nom} ({u.Typ})");
            if (_cmbUser.Items.Count > 0)
            {
                var nonAdminIdx = _users.FindIndex(u => !u.IsAdmin);
                _cmbUser.SelectedIndex = nonAdminIdx >= 0 ? nonAdminIdx : 0;
            }
        }
        catch { }
    }

    private void LoadSelectedUserPermissions()
    {
        if (_cmbUser.SelectedIndex < 0 || _cmbUser.SelectedIndex >= _users.Count) return;
        var user = _users[_cmbUser.SelectedIndex];
        var p = UserPermissionsService.GetPermissions(user);

        SetBtn(AdvMetroButton9, p.Clients);
        SetBtn(AdvMetroButton1, p.Fournisseurs);
        SetBtn(AdvMetroButton2, p.Factures);
        SetBtn(AdvMetroButton3, p.Bons);
        SetBtn(AdvMetroButton4, p.Proforma);
        SetBtn(AdvMetroButton5, p.Produits);
        SetBtn(AdvMetroButton12, p.Avoire);
        SetBtn(AdvMetroButton6, p.Comptoir);
        SetBtn(AdvMetroButton7, p.GestionCamion);
        SetBtn(AdvMetroButton8, p.Casse);
        SetBtn(AdvMetroButton10, p.AllowDeleteDocuments);
        SetBtn(AdvMetroButton11, p.AllowViewProfitAndPurchaseCost);
        Invalidate(true);
        Update();
    }

    private async Task SaveSelectedUserPermissionsAsync()
    {
        if (_cmbUser.SelectedIndex < 0 || _cmbUser.SelectedIndex >= _users.Count) return;
        var user = _users[_cmbUser.SelectedIndex];
        if (user.IsAdmin)
        {
            MessageBox.Show("Le compte ADMIN dispose toujours de tous les droits.", "Permissions", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var p = new UserPermissionSet
        {
            Clients = GetBtn(AdvMetroButton9),
            Fournisseurs = GetBtn(AdvMetroButton1),
            Factures = GetBtn(AdvMetroButton2),
            Bons = GetBtn(AdvMetroButton3),
            Proforma = GetBtn(AdvMetroButton4),
            Produits = GetBtn(AdvMetroButton5),
            Avoire = GetBtn(AdvMetroButton12),
            Comptoir = GetBtn(AdvMetroButton6),
            GestionCamion = GetBtn(AdvMetroButton7),
            Casse = GetBtn(AdvMetroButton8),
            AllowDeleteDocuments = GetBtn(AdvMetroButton10),
            AllowViewProfitAndPurchaseCost = GetBtn(AdvMetroButton11)
        };

        UserPermissionsService.SavePermissions(user.Nom, p);
        await _logRepo.WriteLogAsync(SessionService.Instance.CurrentUser?.Nom ?? "ADMIN",
            $"Mise à jour permissions utilisateur : {user.Nom}", "PERMISSIONS", user.Nom);
        SuccessMessageForm.ShowMessage($"Permissions enregistrées pour '{user.Nom}'.", this);
    }

    private static void SetBtn(GlowButton btn, bool val)
    {
        btn.Tag = val;
        ApplyStateVisual(btn, val);
    }

    private static bool GetBtn(GlowButton btn) => btn.Tag as bool? ?? true;

    private static void ApplyStateVisual(GlowButton btn, bool enabled)
    {
        btn.Text = enabled ? "ON" : "OFF";
        btn.BackColorFrom = enabled ? Color.FromArgb(46, 204, 113) : Color.FromArgb(231, 76, 60);
        btn.BackColorTo = btn.BackColorFrom;
        btn.ForeColor = Color.White;
    }
}
