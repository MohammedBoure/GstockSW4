using System.Globalization;
using System.Windows.Forms;

namespace GStockSW4.Views.Forms;

public partial class QuickModificationForm : Form
{
    public string ItemName { get; private set; } = string.Empty;
    public double Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    public QuickModificationForm()
    {
        InitializeComponent();
        WireEvents();
    }

    public void LoadItem(string name, double qty, decimal price)
    {
        ItemName = name;
        Quantity = qty;
        UnitPrice = price;
        desiedit.Text = name;
        qte.Text = qty.ToString("0.##", CultureInfo.InvariantCulture);
        prix.Text = price.ToString("0.00", CultureInfo.InvariantCulture);
    }

    private void WireEvents()
    {
        KeyPreview = true;
        Image68.Click += (_, _) => StepQty(1);
        AdvMetroButton1.Click += (_, _) => StepQty(-1);
        AdvMetroButton3.Click += (_, _) => StepPrice(10m);
        AdvMetroButton2.Click += (_, _) => StepPrice(-10m);

        BitBtn3.Click += (_, _) => AcceptAndClose();
        AdvGlowButton1.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) { AcceptAndClose(); e.Handled = true; }
            else if (e.KeyCode == Keys.Escape) Close();
        };
    }

    private void StepQty(double delta)
    {
        var cur = double.TryParse(qte.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0;
        qte.Text = Math.Max(0, cur + delta).ToString("0.##", CultureInfo.InvariantCulture);
    }

    private void StepPrice(decimal delta)
    {
        var cur = decimal.TryParse(prix.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;
        prix.Text = Math.Max(0m, cur + delta).ToString("0.00", CultureInfo.InvariantCulture);
    }

    private void AcceptAndClose()
    {
        ItemName = desiedit.Text.Trim();
        Quantity = double.TryParse(qte.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var q) ? q : 1;
        UnitPrice = decimal.TryParse(prix.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var p) ? p : 0m;
        DialogResult = DialogResult.OK;
        Close();
    }
}
