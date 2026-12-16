using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;

namespace GStockSW4.Views.Forms;

public partial class TruckListForm : Form
{
    private readonly TruckRepository _repo = new();

    public Truck? SelectedTruck { get; private set; }

    public TruckListForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        dbgrd1.AutoGenerateColumns = false;
        Load += async (_, _) => await RefreshAsync();
        Edit1.TextChanged += async (_, _) => await RefreshAsync();
        dbgrd1.DoubleClick += (_, _) => ConfirmSelection();
        AdvGlowButton1.Click += (_, _) => ConfirmSelection();
        AdvMetroButton1.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
    }

    private async Task RefreshAsync()
    {
        try
        {
            var rows = await _repo.GetAllAsync(Edit1.Text);
            dbgrd1.DataSource = rows.ToList();
        }
        catch { }
    }

    private void ConfirmSelection()
    {
        if (dbgrd1.CurrentRow?.DataBoundItem is Truck t)
        {
            SelectedTruck = t;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
