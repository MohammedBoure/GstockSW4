using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class ClientEditorForm : Form
{
    private readonly ClientRepository _repo = new();
    private Client? _editing;
    private string _photoPath = string.Empty;

    public Client? SavedClient { get; private set; }

    public ClientEditorForm()
    {
        InitializeComponent();
        WireEvents();
    }

    public void LoadForEdit(Client c)
    {
        _editing = c;
        Edit1.Text = c.Nclient;
        Edit1.ReadOnly = true;
        Edit2.Text = c.Raison;
        LUCombo1.Text = c.Stt;
        Edit4.Text = c.Tel;
        AdvLUEdit1.Text = c.Mob1;
        AdvLUEdit12.Text = c.Mob2;
        AdvLUEdit13.Text = c.Fax;
        Edit5.Text = c.Adr;
        AdvLUEdit2.Text = c.Adr2;
        AdvLUEdit14.Text = c.Emailw;
        AdvLUEdit3.Text = c.Emailp;
        AdvLUEdit5.Text = c.Websit;
        AdvLUEdit4.Text = c.Act;
        Edit24.Text = c.Rc;
        Edit25.Text = c.Mf;
        Edit66.Text = c.Ai;
        AdvLUEdit8.Text = c.Nis;
        LUCombo2.Text = c.Typbnq;
        AdvLUEdit15.Text = c.Bnq;
        AdvLUEdit7.Text = c.Compt;
        _photoPath = c.Pic1;
        RenderPhoto(_photoPath);

        BitBtn2.Visible = true;
        BitBtn2.BringToFront();
        BitBtn42.Visible = false;
        AdvGlowButton1.Visible = false;
    }

    private void WireEvents()
    {
        Load += async (_, _) =>
        {
            if (_editing == null)
            {
                BitBtn2.Visible = false;
                BitBtn42.Visible = true;
                AdvGlowButton1.Visible = true;
                if (string.IsNullOrWhiteSpace(Edit1.Text))
                    Edit1.Text = await _repo.GetNextCodeAsync();
            }
        };

        AdvMetroButton14.Click += async (_, _) =>
        {
            if (_editing == null)
                Edit1.Text = await _repo.GetNextCodeAsync();
        };

        AdvGlowButton17.Click += (_, _) => ChoosePhoto();
        BitBtn42.Click += async (_, _) => await SaveAsync(closeAfter: false);
        AdvGlowButton1.Click += async (_, _) => await SaveAsync(closeAfter: true);
        BitBtn2.Click += async (_, _) => await SaveAsync(closeAfter: true);
        AdvGlowButton2.Click += (_, _) => ClearFields();
        BitBtn43.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        AdvMetroButton1.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
    }

    private void ChoosePhoto()
    {
        using var ofd = new OpenFileDialog { Title = "Photo du client", Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp" };
        if (ofd.ShowDialog(this) == DialogResult.OK)
        {
            _photoPath = ofd.FileName;
            RenderPhoto(_photoPath);
        }
    }

    private void RenderPhoto(string path)
    {
        if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
        {
            try
            {
                using var ms = new MemoryStream(File.ReadAllBytes(path));
                using var tmp = Image.FromStream(ms);
                Image2.Image = new Bitmap(tmp);
                return;
            }
            catch { }
        }
        Image2.Image = null;
    }

    private async Task SaveAsync(bool closeAfter)
    {
        var code = Edit1.Text.Trim();
        var raison = Edit2.Text.Trim();
        if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(raison))
        {
            MessageBox.Show("Le code et la raison sociale sont obligatoires.", "Client", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var c = _editing ?? new Client { Nclient = code };
        c.Raison = raison;
        c.Stt = LUCombo1.Text.Trim();
        c.Tel = Edit4.Text.Trim();
        c.Mob1 = AdvLUEdit1.Text.Trim();
        c.Mob2 = AdvLUEdit12.Text.Trim();
        c.Fax = AdvLUEdit13.Text.Trim();
        c.Adr = Edit5.Text.Trim();
        c.Adr2 = AdvLUEdit2.Text.Trim();
        c.Emailw = AdvLUEdit14.Text.Trim();
        c.Emailp = AdvLUEdit3.Text.Trim();
        c.Websit = AdvLUEdit5.Text.Trim();
        c.Act = AdvLUEdit4.Text.Trim();
        c.Rc = Edit24.Text.Trim();
        c.Mf = Edit25.Text.Trim();
        c.Ai = Edit66.Text.Trim();
        c.Nis = AdvLUEdit8.Text.Trim();
        c.Typbnq = LUCombo2.Text.Trim();
        c.Bnq = AdvLUEdit15.Text.Trim();
        c.Compt = AdvLUEdit7.Text.Trim();
        c.Pic1 = _photoPath;

        var op = SessionService.Instance.CurrentUser?.Nom ?? "ADMIN";
        if (_editing == null)
        {
            if (await _repo.GetByCodeAsync(code) != null)
            {
                MessageBox.Show("Ce code client existe déjà.", "Client", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await _repo.AddAsync(c, op);
            SuccessMessageForm.ShowMessage("Client ajouté avec succès.", this);
        }
        else
        {
            await _repo.UpdateAsync(c, op);
            SuccessMessageForm.ShowMessage("Client modifié avec succès.", this);
        }

        SavedClient = c;
        if (closeAfter)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            ClearFields();
            Edit1.Text = await _repo.GetNextCodeAsync();
        }
    }

    private void ClearFields()
    {
        if (_editing == null) Edit1.Text = string.Empty;
        Edit2.Text = string.Empty;
        Edit4.Text = string.Empty;
        AdvLUEdit1.Text = string.Empty;
        AdvLUEdit12.Text = string.Empty;
        AdvLUEdit13.Text = string.Empty;
        Edit5.Text = string.Empty;
        AdvLUEdit2.Text = string.Empty;
        AdvLUEdit3.Text = string.Empty;
        AdvLUEdit5.Text = string.Empty;
        AdvLUEdit4.Text = string.Empty;
        Edit24.Text = string.Empty;
        Edit25.Text = string.Empty;
        Edit66.Text = string.Empty;
        AdvLUEdit8.Text = string.Empty;
        AdvLUEdit15.Text = string.Empty;
        AdvLUEdit7.Text = string.Empty;
        _photoPath = string.Empty;
        Image2.Image = null;
    }
}
