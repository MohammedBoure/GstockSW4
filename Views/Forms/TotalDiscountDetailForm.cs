using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Models;

namespace GStockSW4.Views.Forms;

public partial class TotalDiscountDetailForm : Form
{
    public TotalDiscountDetailForm()
    {
        InitializeComponent();
        KeyPreview = true;
        AdvShapeButton4.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    public void LoadSummary(PeriodFinancialSummary summary)
    {
        AdvLUEdit48.Text = summary.RemiseVente.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit1.Text = summary.RemiseComptoir.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit2.Text = summary.RemiseCamion.ToString("0.00", CultureInfo.InvariantCulture);
    }
}
