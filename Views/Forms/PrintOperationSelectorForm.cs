using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;

namespace GStockSW4.Views.Forms;

public partial class PrintOperationSelectorForm : Form
{
    private readonly CatalogRepository _catRepo = new();
    private readonly ProductRepository _prodRepo = new();
    private readonly TruckLoadingRepository _truckRepo = new();

    public PrintOperationSelectorForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        Load += async (_, _) => await LoadCatalogFiltersAsync();

        pf.Click += async (_, _) => await PrintProductsAsync("Liste des prix (Gros & Détail)", true, true, false);
        AdvGlowButton2.Click += async (_, _) => await PrintProductsAsync("Liste des prix (Gros)", true, false, false);
        AdvGlowButton3.Click += async (_, _) => await PrintProductsAsync("Liste des prix (Détail)", false, true, false);
        AdvGlowButton4.Click += async (_, _) => await PrintProductsAsync("État du Stock", false, false, true);

        pb.Click += async (_, _) => await PrintTruckSlipAsync(isReturn: false);
        pp.Click += async (_, _) => await PrintTruckSlipAsync(isReturn: true);

        AdvGlowButton1.Click += (_, _) =>
        {
            using var dlg = new BarcodeTicketPrintForm();
            dlg.ShowDialog(this);
        };

        AdvShapeButton4.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task LoadCatalogFiltersAsync()
    {
        try
        {
            await FillComboAsync(ComboBox3, CatalogKind.Category);
            await FillComboAsync(LUCombo1, CatalogKind.Family);
            await FillComboAsync(LUCombo2, CatalogKind.Family2);
            await FillComboAsync(LUCombo3, CatalogKind.Group);
        }
        catch { }
    }

    private async Task FillComboAsync(ComboBox cb, CatalogKind kind)
    {
        cb.Items.Clear();
        cb.Items.Add("Tous");
        foreach (var item in await _catRepo.GetItemsAsync(kind)) cb.Items.Add(item);
        cb.Text = "Tous";
    }

    private async Task PrintProductsAsync(string title, bool showGros, bool showDetail, bool showStock)
    {
        IEnumerable<Product> items = await _prodRepo.GetAllAsync();

        if (TS1.Checked && !string.IsNullOrWhiteSpace(ComboBox3.Text) && ComboBox3.Text != "Tous")
            items = items.Where(p => string.Equals(p.Typ, ComboBox3.Text, StringComparison.OrdinalIgnoreCase));
        if (TS2.Checked && !string.IsNullOrWhiteSpace(LUCombo1.Text) && LUCombo1.Text != "Tous")
            items = items.Where(p => string.Equals(p.Mar, LUCombo1.Text, StringComparison.OrdinalIgnoreCase));
        if (TS3.Checked && !string.IsNullOrWhiteSpace(LUCombo2.Text) && LUCombo2.Text != "Tous")
            items = items.Where(p => string.Equals(p.Fam2, LUCombo2.Text, StringComparison.OrdinalIgnoreCase));
        if (TS4.Checked && !string.IsNullOrWhiteSpace(LUCombo3.Text) && LUCombo3.Text != "Tous")
            items = items.Where(p => string.Equals(p.Grou, LUCombo3.Text, StringComparison.OrdinalIgnoreCase));

        PrintService.PrintProductCatalog(items.ToList(), title, showGros, showDetail, showStock, this);
    }

    private async Task PrintTruckSlipAsync(bool isReturn)
    {
        string? nmrFc = null;
        if (isReturn)
        {
            using var dlg = new ReturnSlipListForm();
            if (dlg.ShowDialog(this) == DialogResult.OK)
                nmrFc = dlg.SelectedLoading?.NmrFc;
        }
        else
        {
            using var dlg = new LoadingSlipListForm();
            if (dlg.ShowDialog(this) == DialogResult.OK)
                nmrFc = dlg.SelectedLoading?.NmrFc;
        }

        if (string.IsNullOrEmpty(nmrFc)) return;
        var doc = await _truckRepo.GetLoadingByNumberAsync(nmrFc);
        if (doc == null) return;

        var charges = await _truckRepo.GetChargeLinesAsync(nmrFc);
        var returns = isReturn ? await _truckRepo.GetReturnLinesAsync(nmrFc) : null;
        PrintService.PrintTruckSlip(doc, charges, returns, isReturn, this);
    }
}
