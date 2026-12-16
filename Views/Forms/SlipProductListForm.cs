using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;

namespace GStockSW4.Views.Forms;

public partial class SlipProductListForm : Form
{
    private readonly PosRepository _posRepo = new();
    private bool _loaded;

    public SlipProductListForm()
    {
        InitializeComponent();
        KeyPreview = true;
        DBGrid4.AutoGenerateColumns = false;
        Load += async (_, _) => await LoadDefaultIfEmptyAsync();
        AdvMetroButton2.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    public void LoadLines(IReadOnlyList<PosLine> lines)
    {
        _loaded = true;
        DBGrid4.DataSource = lines.ToList();
    }

    private async Task LoadDefaultIfEmptyAsync()
    {
        if (_loaded) return;
        try
        {
            var recent = (await _posRepo.GetRecentSalesAsync(null, 1)).FirstOrDefault();
            if (recent != null)
            {
                DBGrid4.DataSource = (await _posRepo.GetLinesAsync(recent.NmrF, 1)).ToList();
            }
        }
        catch { }
    }
}
