using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class UnitManagementForm : Form
{
    private readonly CatalogRepository _repo = new();
    private CatalogKind _kind = CatalogKind.Unit;

    public UnitManagementForm()
    {
        InitializeComponent();
        WireEvents();
    }

    public void SetCatalogKind(CatalogKind kind)
    {
        _kind = kind;
        Label1.Text = kind switch
        {
            CatalogKind.Unit => "    Unité    ",
            CatalogKind.Category => "    Catégorie    ",
            CatalogKind.Family => "    Famille    ",
            CatalogKind.Family2 => "    Famille 2    ",
            CatalogKind.Group => "    Groupe    ",
            _ => "    Unité    "
        };

        DBGrid1.Visible = kind == CatalogKind.Category;
        DBGrid2.Visible = kind == CatalogKind.Family;
        DBGrid3.Visible = kind == CatalogKind.Unit;
        DBGrid4.Visible = kind == CatalogKind.Family2;
        DBGrid5.Visible = kind == CatalogKind.Group;
        ActiveGrid.BringToFront();
    }

    private StyledDataGridView ActiveGrid => _kind switch
    {
        CatalogKind.Category => DBGrid1,
        CatalogKind.Family => DBGrid2,
        CatalogKind.Family2 => DBGrid4,
        CatalogKind.Group => DBGrid5,
        _ => DBGrid3
    };

    private void WireEvents()
    {
        Load += async (_, _) =>
        {
            SetCatalogKind(_kind);
            await RefreshGridAsync();
        };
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

    private async Task RefreshGridAsync()
    {
        try
        {
            var items = await _repo.GetItemsAsync(_kind);
            var grid = ActiveGrid;
            grid.AutoGenerateColumns = false;
            grid.DataSource = items.Select(x => new CatalogRow(x)).ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur: {ex.Message}", "Catalogue", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async Task AddAsync()
    {
        var val = Edit1.Text.Trim();
        if (string.IsNullOrEmpty(val)) return;

        await _repo.AddItemAsync(_kind, val);
        Edit1.Text = string.Empty;
        Edit1.Focus();
        await RefreshGridAsync();
    }

    private async Task DeleteAsync()
    {
        if (ActiveGrid.CurrentRow?.DataBoundItem is not CatalogRow row) return;
        if (QuestionMessageForm.Ask($"Supprimer '{row.Value}' ?", this) != DialogResult.Yes) return;

        await _repo.DeleteItemAsync(_kind, row.Value);
        await RefreshGridAsync();
    }

    public static void OpenCatalog(CatalogKind kind, IWin32Window? owner = null)
    {
        using var form = new UnitManagementForm();
        form.SetCatalogKind(kind);
        if (owner != null) form.ShowDialog(owner);
        else form.ShowDialog();
    }

    private sealed class CatalogRow
    {
        public CatalogRow(string value)
        {
            Value = value;
            Unit = value;
            mark = value;
            fammi = value;
            groupp = value;
        }
        public string Value { get; }
        public string Unit { get; }
        public string mark { get; }
        public string fammi { get; }
        public string groupp { get; }
    }
}
