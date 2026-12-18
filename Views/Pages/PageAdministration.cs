using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;
using GStockSW4.Views.Forms;

namespace GStockSW4.Views.Pages;

public partial class PageAdministration : UserControl
{
    private readonly CompanyRepository _companyRepo = new();
    private readonly AccountRepository _accountRepo = new();
    private readonly LogRepository _logRepo = new();

    private byte[]? _logoBytes;
    private Account? _selectedUserForEdit;

    public PageAdministration()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        Edit74.UseSystemPasswordChar = true;
        Edit75.UseSystemPasswordChar = true;
        AdvGlowButton2.Enabled = true;
        AdvGlowButton3.Enabled = true;
        AdvGlowButton12.Enabled = true;

        Edit73.Items.Clear();
        Edit73.Items.AddRange(["USER", "CAISSIER", "VENDEUR", "ADMIN"]);
        Edit73.SelectedIndex = 0;

        ComboBox15.Items.Clear();
        ComboBox15.Items.AddRange(["USER", "CAISSIER", "VENDEUR", "ADMIN"]);

        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode && SessionService.Instance.IsConnected)
                await LoadCompanyAsync();
        };

        BitBtn8.Click += (_, _) => ChooseLogo();
        BitBtn9.Click += async (_, _) => await SaveCompanyAsync();

        AdvGlowButton2.Click += async (_, _) => await AddUserAsync();
        AdvMetroButton17.Click += (_, _) => PickUserForEdit();
        AdvMetroButton18.Click += (_, _) => PickUserForEdit();
        AdvGlowButton3.Click += async (_, _) => await UpdateUserAsync();
        AdvGlowButton12.Click += async (_, _) => await DeleteUserAsync();

        var btnHwMcp = new Button
        {
            Text = "Matériel POS, Balance & MCP...",
            Location = new Point(16, 8),
            Size = new Size(245, 28),
            BackColor = Color.FromArgb(30, 92, 148),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = UiFontStore.GetFont("Segoe UI", 8.5f, FontStyle.Bold),
            UseMnemonic = false,
            Cursor = Cursors.Hand
        };
        btnHwMcp.FlatAppearance.BorderSize = 0;
        btnHwMcp.Click += (_, _) =>
        {
            using var dlg = new HardwareAndMcpSettingsForm();
            dlg.ShowDialog(FindForm());
        };
        Controls.Add(btnHwMcp);
        btnHwMcp.BringToFront();

        var btnLogs = new Button
        {
            Text = "Journal (Logs)",
            Location = new Point(269, 8),
            Size = new Size(125, 28),
            BackColor = Color.FromArgb(52, 73, 94),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = UiFontStore.GetFont("Segoe UI", 8.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnLogs.FlatAppearance.BorderSize = 0;
        btnLogs.Click += (_, _) => NavigationService.Instance.NavigateToPage("AdvOfficePage24");
        Controls.Add(btnLogs);
        btnLogs.BringToFront();

        var btnPerms = new Button
        {
            Text = "Permissions Utilisateurs",
            Location = new Point(402, 8),
            Size = new Size(175, 28),
            BackColor = Color.FromArgb(41, 128, 185),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = UiFontStore.GetFont("Segoe UI", 8.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnPerms.FlatAppearance.BorderSize = 0;
        btnPerms.Click += (_, _) => NavigationService.Instance.ShowModalForm("UserPermissionsForm", FindForm(), true);
        Controls.Add(btnPerms);
        btnPerms.BringToFront();
    }

    public async Task LoadCompanyAsync()
    {
        try
        {
            var info = await _companyRepo.GetCompanyAsync();
            if (info == null) return;

            DBAdvLUEdit6.Text = info.Nom;
            DBAdvLUEdit7.Text = info.Title;
            DBAdvLUEdit1.Text = info.Adr;
            DBAdvLUEdit2.Text = info.Rc;
            DBAdvLUEdit3.Text = info.Mf;
            DBAdvLUEdit4.Text = info.Nart;
            DBAdvLUEdit5.Text = info.Tel;
            DBAdvLUEdit8.Text = info.Fax;
            DBAdvLUEdit9.Text = info.Email;
            DBAdvLUEdit10.Text = info.Website;
            DBAdvLUEdit11.Text = info.Capital;
            DBAdvLUEdit12.Text = info.Nis;
            DBAdvLUEdit13.Text = info.Mob2;
            DBAdvLUEdit14.Text = info.Mob1;
            DBAdvLUEdit15.Text = info.Bnq;
            LUCombo16.Text = info.Stt;
            LUCombo17.Text = info.Typbnq;

            _logoBytes = info.Photo;
            RenderLogoPreview(_logoBytes);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du chargement des infos entreprise: {ex.Message}", "Administration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void RenderLogoPreview(byte[]? bytes)
    {
        if (bytes == null || bytes.Length == 0)
        {
            Image101.Image = null;
            return;
        }
        try
        {
            using var ms = new MemoryStream(bytes);
            using var tmp = Image.FromStream(ms);
            Image101.Image = new Bitmap(tmp);
        }
        catch
        {
            Image101.Image = null;
        }
    }

    private void ChooseLogo()
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Choisir le logo de l'entreprise",
            Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp"
        };
        if (ofd.ShowDialog(FindForm()) == DialogResult.OK)
        {
            _logoBytes = File.ReadAllBytes(ofd.FileName);
            RenderLogoPreview(_logoBytes);
        }
    }

    private async Task SaveCompanyAsync()
    {
        if (!EnsureAdmin()) return;
        try
        {
            var info = new CompanyInfo
            {
                Nom = DBAdvLUEdit6.Text.Trim(),
                Title = DBAdvLUEdit7.Text.Trim(),
                Adr = DBAdvLUEdit1.Text.Trim(),
                Rc = DBAdvLUEdit2.Text.Trim(),
                Mf = DBAdvLUEdit3.Text.Trim(),
                Nart = DBAdvLUEdit4.Text.Trim(),
                Tel = DBAdvLUEdit5.Text.Trim(),
                Fax = DBAdvLUEdit8.Text.Trim(),
                Email = DBAdvLUEdit9.Text.Trim(),
                Website = DBAdvLUEdit10.Text.Trim(),
                Capital = DBAdvLUEdit11.Text.Trim(),
                Nis = DBAdvLUEdit12.Text.Trim(),
                Mob2 = DBAdvLUEdit13.Text.Trim(),
                Mob1 = DBAdvLUEdit14.Text.Trim(),
                Bnq = DBAdvLUEdit15.Text.Trim(),
                Stt = LUCombo16.Text.Trim(),
                Typbnq = LUCombo17.Text.Trim(),
                Photo = _logoBytes
            };

            await _companyRepo.SaveCompanyAsync(info);
            await SessionService.Instance.ReloadCompanyAsync();
            await _logRepo.WriteLogAsync(SessionService.Instance.CurrentUser?.Nom ?? "ADMIN",
                "Modification des informations de l'entreprise", "ADMIN", info.Nom);
            SuccessMessageForm.ShowMessage("Les informations de l'entreprise ont été enregistrées.", FindForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de l'enregistrement: {ex.Message}", "Administration", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task AddUserAsync()
    {
        if (!EnsureAdmin()) return;
        var nom = Edit47.Text.Trim();
        var typ = string.IsNullOrWhiteSpace(Edit73.Text) ? "USER" : Edit73.Text.Trim().ToUpperInvariant();
        var mdp = Edit74.Text;

        if (string.IsNullOrWhiteSpace(nom))
        {
            MessageBox.Show("Veuillez saisir le nom de l'utilisateur.", "Utilisateurs", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (await _accountRepo.UsernameExistsAsync(nom))
        {
            MessageBox.Show("Ce nom d'utilisateur existe déjà.", "Utilisateurs", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        await _accountRepo.AddUserAsync(nom, typ, mdp);
        await _logRepo.WriteLogAsync(SessionService.Instance.CurrentUser?.Nom ?? "ADMIN",
            $"Ajout utilisateur : {nom} ({typ})", "USER", nom);

        Edit47.Text = string.Empty;
        Edit74.Text = string.Empty;
        SuccessMessageForm.ShowMessage("Utilisateur ajouté avec succès.", FindForm());
    }

    private void PickUserForEdit()
    {
        using var dlg = new UserSelectionForm();
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK && dlg.SelectedAccount != null)
        {
            _selectedUserForEdit = dlg.SelectedAccount;
            Edit76.Text = _selectedUserForEdit.Nom;
            ComboBox15.Text = _selectedUserForEdit.Typ;
            Edit75.Text = _selectedUserForEdit.Mdp;
        }
    }

    private async Task UpdateUserAsync()
    {
        if (!EnsureAdmin()) return;
        if (_selectedUserForEdit == null)
        {
            MessageBox.Show("Veuillez d'abord sélectionner un utilisateur.", "Utilisateurs", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var nom = Edit76.Text.Trim();
        var typ = string.IsNullOrWhiteSpace(ComboBox15.Text) ? "USER" : ComboBox15.Text.Trim().ToUpperInvariant();
        var mdp = Edit75.Text;

        if (string.IsNullOrWhiteSpace(nom))
        {
            MessageBox.Show("Le nom d'utilisateur ne peut pas être vide.", "Utilisateurs", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (await _accountRepo.UsernameExistsAsync(nom, _selectedUserForEdit.ID))
        {
            MessageBox.Show("Ce nom d'utilisateur existe déjà.", "Utilisateurs", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        await _accountRepo.UpdateUserAsync(_selectedUserForEdit.ID, nom, typ, mdp);
        await _logRepo.WriteLogAsync(SessionService.Instance.CurrentUser?.Nom ?? "ADMIN",
            $"Modification utilisateur : {nom} ({typ})", "USER", nom);
        SuccessMessageForm.ShowMessage("Utilisateur modifié avec succès.", FindForm());
    }

    private async Task DeleteUserAsync()
    {
        if (!EnsureAdmin()) return;
        if (_selectedUserForEdit == null)
        {
            MessageBox.Show("Veuillez d'abord sélectionner un utilisateur.", "Utilisateurs", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!_selectedUserForEdit.IsDeletable)
        {
            MessageBox.Show("Cet utilisateur système est protégé et ne peut pas être supprimé.", "Utilisateurs", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (SessionService.Instance.CurrentUser?.ID == _selectedUserForEdit.ID)
        {
            MessageBox.Show("Vous ne pouvez pas supprimer l'utilisateur actuellement connecté.", "Utilisateurs", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (QuestionMessageForm.Ask($"Voulez-vous vraiment supprimer l'utilisateur '{_selectedUserForEdit.Nom}' ?", FindForm()) != DialogResult.Yes)
            return;

        var deletedName = _selectedUserForEdit.Nom;
        await _accountRepo.DeleteUserAsync(_selectedUserForEdit.ID);
        await _logRepo.WriteLogAsync(SessionService.Instance.CurrentUser?.Nom ?? "ADMIN",
            $"Suppression utilisateur : {deletedName}", "USER", deletedName);

        _selectedUserForEdit = null;
        Edit76.Text = string.Empty;
        Edit75.Text = string.Empty;
        SuccessMessageForm.ShowMessage("Utilisateur supprimé avec succès.", FindForm());
    }

    private bool EnsureAdmin()
    {
        if (!SessionService.Instance.IsAdmin)
        {
            MessageBox.Show("Action réservée aux administrateurs.", "Droits d'accès", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }
}
