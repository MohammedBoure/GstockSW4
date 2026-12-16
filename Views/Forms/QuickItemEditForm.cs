using System.Windows.Forms;
using GStockSW4.Data;

namespace GStockSW4.Views.Forms;

public partial class QuickItemEditForm : Form
{
    private readonly CatalogRepository _catRepo = new();

    public string SelectedCategory { get; private set; } = string.Empty;
    public string SelectedFamily { get; private set; } = string.Empty;
    public string SelectedFamily2 { get; private set; } = string.Empty;
    public string SelectedGroup { get; private set; } = string.Empty;
    public bool ApplyCategory { get; private set; }
    public bool ApplyFamily { get; private set; }
    public bool ApplyFamily2 { get; private set; }
    public bool ApplyGroup { get; private set; }

    public QuickItemEditForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        Load += async (_, _) => await LoadCatalogsAsync();
        pf.Click += (_, _) =>
        {
            SelectedCategory = ComboBox3.Text.Trim();
            SelectedFamily = LUCombo1.Text.Trim();
            SelectedFamily2 = LUCombo2.Text.Trim();
            SelectedGroup = LUCombo3.Text.Trim();
            ApplyCategory = TS1.Checked;
            ApplyFamily = TS2.Checked;
            ApplyFamily2 = TS3.Checked;
            ApplyGroup = TS4.Checked;
            DialogResult = DialogResult.OK;
            Close();
        };
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task LoadCatalogsAsync()
    {
        try
        {
            await FillAsync(ComboBox3, CatalogKind.Category);
            await FillAsync(LUCombo1, CatalogKind.Family);
            await FillAsync(LUCombo2, CatalogKind.Family2);
            await FillAsync(LUCombo3, CatalogKind.Group);
        }
        catch { }
    }

    private async Task FillAsync(ComboBox cb, CatalogKind kind)
    {
        cb.Items.Clear();
        foreach (var item in await _catRepo.GetItemsAsync(kind)) cb.Items.Add(item);
        if (cb.Items.Count > 0) cb.SelectedIndex = 0;
    }
}
