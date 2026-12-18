using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class ProductListForm : Form
{
    private readonly ProductRepository _repo = new();

    public Product? SelectedProduct { get; private set; }

    public ProductListForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        DBGrid1.AutoGenerateColumns = false;
        DBGrid1.BringToFront();

        Load += async (_, _) => await RefreshAsync();
        Edit1.TextChanged += async (_, _) => await RefreshAsync();
        AdvLUEdit159.TextChanged += async (_, _) => await RefreshAsync();
        AdvLUEdit159.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await RefreshAsync();
                if (DBGrid1.Rows.Count == 1)
                    SelectAndClose();
            }
        };

        AdvMetroButton25.Click += (_, _) =>
        {
            if (DBGrid1.CurrentRow?.DataBoundItem is Product p)
            {
                using var dlg = new BarcodeTicketPrintForm();
                dlg.LoadProduct(p);
                dlg.ShowDialog(this);
            }
        };

        pb.Click += async (_, _) => await AddQuickAsync();
        af.Click += async (_, _) => await EditSelectedAsync();
        AdvShapeButton5.Click += async (_, _) => await DeleteSelectedAsync();
        BitBtn3.Click += (_, _) => SelectAndClose();
        DBGrid1.DoubleClick += (_, _) => SelectAndClose();
        AdvShapeButton4.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.F1) await AddQuickAsync();
            else if (e.KeyCode == Keys.F2) await EditSelectedAsync();
            else if (e.KeyCode == Keys.Delete) await DeleteSelectedAsync();
            else if (e.KeyCode == Keys.Enter) { e.Handled = true; SelectAndClose(); }
            else if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); }
        };
    }

    private async Task RefreshAsync()
    {
        try
        {
            var perms = UserPermissionsService.Current;
            AdvShapeButton5.Enabled = perms.AllowDeleteDocuments;
            foreach (DataGridViewColumn col in DBGrid1.Columns)
            {
                if (string.Equals(col.DataPropertyName, "Pa", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(col.HeaderText?.Trim(), "Achat", StringComparison.OrdinalIgnoreCase))
                {
                    col.Visible = perms.AllowViewProfitAndPurchaseCost;
                }
            }
            var rows = await _repo.GetAllAsync(Edit1.Text, AdvLUEdit159.Text);
            DBGrid1.DataSource = rows.ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur chargement produits: {ex.Message}", "Produits", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async Task AddQuickAsync()
    {
        using var dlg = new QuickAddProductForm();
        if (dlg.ShowDialog(this) == DialogResult.OK)
            await RefreshAsync();
    }

    private async Task EditSelectedAsync()
    {
        if (DBGrid1.CurrentRow?.DataBoundItem is not Product p) return;
        using var dlg = new QuickAddProductForm();
        dlg.LoadForEdit(p);
        if (dlg.ShowDialog(this) == DialogResult.OK)
            await RefreshAsync();
    }

    private async Task DeleteSelectedAsync()
    {
        if (!UserPermissionsService.Current.AllowDeleteDocuments) return;
        if (DBGrid1.CurrentRow?.DataBoundItem is not Product p) return;
        if (QuestionMessageForm.Ask($"Voulez-vous supprimer '{p.Desi}' ?", this) != DialogResult.Yes) return;

        await _repo.DeleteAsync(p.Idref, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        await RefreshAsync();
    }

    private void SelectAndClose()
    {
        if (DBGrid1.CurrentRow?.DataBoundItem is Product p)
        {
            SelectedProduct = p;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
