using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;

namespace GStockSW4.Views.Forms;

public partial class ReturnViewForm : Form
{
    private readonly TruckLoadingRepository _repo = new();

    public TruckLoadingDocument? SelectedLoading { get; private set; }

    public ReturnViewForm()
    {
        InitializeComponent();
        KeyPreview = true;
        DBGrid1.AutoGenerateColumns = false;
        Load += async (_, _) =>
        {
            try { DBGrid1.DataSource = (await _repo.GetLoadingsAsync()).ToList(); }
            catch { }
        };
        DBGrid1.DoubleClick += (_, _) =>
        {
            if (DBGrid1.CurrentRow?.DataBoundItem is TruckLoadingDocument doc)
            {
                SelectedLoading = doc;
                DialogResult = DialogResult.OK;
                Close();
            }
        };
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }
}
