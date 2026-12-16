using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;

namespace GStockSW4.Views.Forms;

public partial class LoadingSlipListForm : Form
{
    private readonly TruckLoadingRepository _repo = new();

    public TruckLoadingDocument? SelectedLoading { get; private set; }

    public LoadingSlipListForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        DBGrid1.AutoGenerateColumns = false;
        Load += async (_, _) => await RefreshAsync();
        Edit1.TextChanged += async (_, _) => await RefreshAsync();
        AdvLUEdit9.TextChanged += async (_, _) => await RefreshAsync();
        BitBtn3.Click += (_, _) => ConfirmSelection();
        DBGrid1.DoubleClick += (_, _) => ConfirmSelection();
        AdvShapeButton4.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape) Close();
        };
    }

    private async Task RefreshAsync()
    {
        try
        {
            var q = !string.IsNullOrWhiteSpace(Edit1.Text) ? Edit1.Text : AdvLUEdit9.Text;
            var rows = await _repo.GetLoadingsAsync(q, returnedOnly: false);
            DBGrid1.DataSource = rows.ToList();
        }
        catch { }
    }

    private void ConfirmSelection()
    {
        if (DBGrid1.CurrentRow?.DataBoundItem is not TruckLoadingDocument doc) return;
        SelectedLoading = doc;
        DialogResult = DialogResult.OK;
        Close();
    }
}
