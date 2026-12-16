using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Models;

namespace GStockSW4.Views.Forms;

public partial class TotalReceiptDetailForm : Form
{
    public TotalReceiptDetailForm()
    {
        InitializeComponent();
        KeyPreview = true;
        AdvShapeButton4.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    public void LoadSummary(PeriodFinancialSummary summary)
    {
        AdvLUEdit48.Text = summary.VenteFacture.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit1.Text = summary.VenteComptoir.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit2.Text = summary.VenteCamion.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit182.Text = summary.TvaVente.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit3.Text = summary.TotalVente.ToString("0.00", CultureInfo.InvariantCulture);
    }
}
