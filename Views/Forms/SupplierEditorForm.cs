using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class SupplierEditorForm : Form
{
    private readonly SupplierRepository _repo = new();
    private Supplier? _editing;
    private string _photoPath = string.Empty;

    public Supplier? SavedSupplier { get; private set; }

    public SupplierEditorForm()
    {
        InitializeComponent();
        WireEvents();
    }

    public void LoadForEdit(Supplier s)
    {
        _editing = s;
        Edit1.Text = s.Nfour;
        Edit1.ReadOnly = true;
        Edit2.Text = s.Raison;
        LUCombo1.Text = s.Stt;
        Edit4.Text = s.Tel;
        Edit5.Text = s.Mob1;
        AdvLUEdit1.Text = s.Mob2;
        AdvLUEdit2.Text = s.Fax;
        AdvLUEdit4.Text = s.Adr;
        AdvLUEdit6.Text = s.Adr2;
        AdvLUEdit8.Text = s.Emailw;
        AdvLUEdit3.Text = s.Emailp;
        AdvLUEdit5.Text = s.Websit;
        AdvLUEdit10.Text = s.Act;
        Edit24.Text = s.Rc;
        Edit25.Text = s.Mf;
        Edit66.Text = s.Ai;
        AdvLUEdit9.Text = s.Nis;
        LUCombo2.Text = s.Typbnq;
        AdvLUEdit11.Text = s.Bnq;
        AdvLUEdit7.Text = s.Compt;
        _photoPath = s.Pic1;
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
        using var ofd = new OpenFileDialog { Title = "Photo du fournisseur", Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp" };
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
            MessageBox.Show("Le code et la raison sociale sont obligatoires.", "Fournisseur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var s = _editing ?? new Supplier { Nfour = code };
        s.Raison = raison;
        s.Stt = LUCombo1.Text.Trim();
        s.Tel = Edit4.Text.Trim();
        s.Mob1 = Edit5.Text.Trim();
        s.Mob2 = AdvLUEdit1.Text.Trim();
        s.Fax = AdvLUEdit2.Text.Trim();
        s.Adr = AdvLUEdit4.Text.Trim();
        s.Adr2 = AdvLUEdit6.Text.Trim();
        s.Emailw = AdvLUEdit8.Text.Trim();
        s.Emailp = AdvLUEdit3.Text.Trim();
        s.Websit = AdvLUEdit5.Text.Trim();
        s.Act = AdvLUEdit10.Text.Trim();
        s.Rc = Edit24.Text.Trim();
        s.Mf = Edit25.Text.Trim();
        s.Ai = Edit66.Text.Trim();
        s.Nis = AdvLUEdit9.Text.Trim();
        s.Typbnq = LUCombo2.Text.Trim();
        s.Bnq = AdvLUEdit11.Text.Trim();
        s.Compt = AdvLUEdit7.Text.Trim();
        s.Pic1 = _photoPath;

        var op = SessionService.Instance.CurrentUser?.Nom ?? "ADMIN";
        if (_editing == null)
        {
            if (await _repo.GetByCodeAsync(code) != null)
            {
                MessageBox.Show("Ce code fournisseur existe déjà.", "Fournisseur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await _repo.AddAsync(s, op);
            SuccessMessageForm.ShowMessage("Fournisseur ajouté avec succès.", this);
        }
        else
        {
            await _repo.UpdateAsync(s, op);
            SuccessMessageForm.ShowMessage("Fournisseur modifié avec succès.", this);
        }

        SavedSupplier = s;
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
        Edit5.Text = string.Empty;
        AdvLUEdit1.Text = string.Empty;
        AdvLUEdit2.Text = string.Empty;
        AdvLUEdit4.Text = string.Empty;
        AdvLUEdit6.Text = string.Empty;
        AdvLUEdit3.Text = string.Empty;
        AdvLUEdit5.Text = string.Empty;
        AdvLUEdit10.Text = string.Empty;
        Edit24.Text = string.Empty;
        Edit25.Text = string.Empty;
        Edit66.Text = string.Empty;
        AdvLUEdit9.Text = string.Empty;
        AdvLUEdit11.Text = string.Empty;
        AdvLUEdit7.Text = string.Empty;
        _photoPath = string.Empty;
        Image2.Image = null;
    }
}
