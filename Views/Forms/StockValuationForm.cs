using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Services;

namespace GStockSW4.Views.Forms;

public partial class StockValuationForm : Form
{
    private readonly ProductRepository _repo = new();

    public StockValuationForm()
    {
        InitializeComponent();
        Load += async (_, _) => await LoadValuationAsync();
        Button1.Click += (_, _) => Close();
        AdvMetroButton2.Click += (_, _) => Close();
    }

    private async Task LoadValuationAsync()
    {
        try
        {
            var val = await _repo.GetStockValuationAsync();
            Lbl7.Text = $"{val.TotalAchat:N2} DA";
            GradientLabel1.Text = $"{val.TotalGros:N2} DA";
            GradientLabel2.Text = $"{val.TotalDetail:N2} DA";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur calcul du stock: {ex.Message}", "Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
