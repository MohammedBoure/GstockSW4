using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace GStockSW4.Views.Forms;

public partial class TvaRemiseDialogForm : Form
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public double TvaPercent { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public double RemisePercent { get; set; }

    public TvaRemiseDialogForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        Load += (_, _) =>
        {
            etva.Text = TvaPercent.ToString("0.##", CultureInfo.InvariantCulture);
            eremise.Text = RemisePercent.ToString("0.##", CultureInfo.InvariantCulture);
            etva.Focus();
        };

        BitBtn27.Click += (_, _) => AcceptAndClose();
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                AcceptAndClose();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        };
    }

    private void AcceptAndClose()
    {
        TvaPercent = ParseDbl(etva.Text);
        RemisePercent = ParseDbl(eremise.Text);
        DialogResult = DialogResult.OK;
        Close();
    }

    private static double ParseDbl(string s) =>
        double.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? Math.Max(0, v) : 0;
}
