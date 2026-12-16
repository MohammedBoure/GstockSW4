using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class TruckEditorForm : Form
{
    private readonly TruckRepository _repo = new();
    private Truck? _editing;
    private string _photoPath = string.Empty;

    public Truck? SavedTruck { get; private set; }

    public TruckEditorForm()
    {
        InitializeComponent();
        WireEvents();
    }

    public void LoadForEdit(Truck t)
    {
        _editing = t;
        Edit1.Text = t.Idca;
        Edit1.ReadOnly = true;
        Edit2.Text = t.Matricule;
        Edit4.Text = t.Driver;
        AdvLUEdit1.Text = t.Seller;
        Edit5.Text = t.Mob1;
        AdvLUEdit2.Text = t.Mob2;
        AdvLUEdit3.Text = t.Emailp;
        Edit24.Text = t.Adr2;
        AdvLUEdit7.Text = t.Compt;
        _photoPath = t.Pic1;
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
        AdvMetroButton2.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
    }

    private void ChoosePhoto()
    {
        using var ofd = new OpenFileDialog { Title = "Photo du camion", Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp" };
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
        var matricule = Edit2.Text.Trim();
        var driver = Edit4.Text.Trim();
        if (string.IsNullOrEmpty(code) || (string.IsNullOrEmpty(matricule) && string.IsNullOrEmpty(driver)))
        {
            MessageBox.Show("Le code, le matricule ou le chauffeur est obligatoire.", "Camion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var t = _editing ?? new Truck { Idca = code };
        t.Matricule = matricule;
        t.Driver = string.IsNullOrEmpty(driver) ? matricule : driver;
        t.Seller = AdvLUEdit1.Text.Trim();
        t.Mob1 = Edit5.Text.Trim();
        t.Mob2 = AdvLUEdit2.Text.Trim();
        t.Emailp = AdvLUEdit3.Text.Trim();
        t.Adr2 = Edit24.Text.Trim();
        t.Compt = AdvLUEdit7.Text.Trim();
        t.Pic1 = _photoPath;

        var op = SessionService.Instance.CurrentUser?.Nom ?? "ADMIN";
        if (_editing == null)
        {
            if (await _repo.GetByCodeAsync(code) != null)
            {
                MessageBox.Show("Ce code camion existe déjà.", "Camion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await _repo.AddAsync(t, op);
            SuccessMessageForm.ShowMessage("Camion ajouté avec succès.", this);
        }
        else
        {
            await _repo.UpdateAsync(t, op);
            SuccessMessageForm.ShowMessage("Camion modifié avec succès.", this);
        }

        SavedTruck = t;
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
        Edit5.Text = string.Empty;
        AdvLUEdit2.Text = string.Empty;
        AdvLUEdit3.Text = string.Empty;
        Edit24.Text = string.Empty;
        AdvLUEdit7.Text = string.Empty;
        _photoPath = string.Empty;
        Image2.Image = null;
    }
}
