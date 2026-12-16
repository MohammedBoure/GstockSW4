using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class BarcodeListEditorForm : Form
{
    private readonly ProductRepository _repo = new();
    private string _idref = string.Empty;

    public BarcodeListEditorForm()
    {
        InitializeComponent();
        WireEvents();
    }

    public void BindProduct(string idref, string designation)
    {
        _idref = idref;
        GradientLabel1.Text = string.IsNullOrWhiteSpace(designation) ? idref : designation;
    }

    private void WireEvents()
    {
        Load += async (_, _) => await RefreshAsync();
        BitBtn1.Click += async (_, _) => await AddAsync();
        BitBtn2.Click += async (_, _) => await DeleteAsync();
        AdvShapeButton4.Click += (_, _) => Close();
        Edit1.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                await AddAsync();
            }
        };
    }

    private async Task RefreshAsync()
    {
        if (string.IsNullOrWhiteSpace(_idref)) return;
        try
        {
            var rows = await _repo.GetBarcodesAsync(_idref);
            DBGrid2.AutoGenerateColumns = false;
            DBGrid2.DataSource = rows.ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur: {ex.Message}", "Codes à barre", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async Task AddAsync()
    {
        var code = Edit1.Text.Trim();
        if (string.IsNullOrWhiteSpace(_idref) || string.IsNullOrEmpty(code)) return;

        await _repo.AddBarcodeAsync(_idref, code);
        Edit1.Text = string.Empty;
        Edit1.Focus();
        await RefreshAsync();
    }

    private async Task DeleteAsync()
    {
        if (DBGrid2.CurrentRow?.DataBoundItem is not ProductBarcode bc) return;
        if (bc.Main == "1")
        {
            MessageBox.Show("Le code à barre principal ne peut pas être supprimé ici.", "Codes à barre", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (QuestionMessageForm.Ask($"Supprimer le code à barre '{bc.Codeb}' ?", this) != DialogResult.Yes) return;

        await _repo.DeleteBarcodeAsync(bc.Id);
        await RefreshAsync();
    }

    public static void OpenForProduct(string idref, string designation, IWin32Window? owner = null)
    {
        using var dlg = new BarcodeListEditorForm();
        dlg.BindProduct(idref, designation);
        if (owner != null) dlg.ShowDialog(owner);
        else dlg.ShowDialog();
    }
}
