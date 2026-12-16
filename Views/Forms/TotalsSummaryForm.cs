using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;

namespace GStockSW4.Views.Forms;

public partial class TotalsSummaryForm : Form
{
    private readonly PosRepository _posRepo = new();

    public TotalsSummaryForm()
    {
        InitializeComponent();
        KeyPreview = true;
        DBGrid4.AutoGenerateColumns = false;
        Load += async (_, _) => await LoadAsync();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    public void LoadLines(IReadOnlyList<PosLine> lines)
    {
        DBGrid4.DataSource = lines.ToList();
        desilab.Text = $"{lines.Sum(x => x.Mont):0.00} DA";
    }

    private async Task LoadAsync()
    {
        if (DBGrid4.DataSource != null) return;
        try
        {
            var sales = await _posRepo.GetRecentSalesAsync(DateTime.Today, 1);
            var total = sales.Sum(s => s.Mont);
            desilab.Text = $"{total:0.00} DA";
        }
        catch { }
    }
}
