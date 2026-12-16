using System.Globalization;
using System.Windows.Forms;

namespace GStockSW4.Views.Forms;

public partial class CashCounterForm : Form
{
    public CashCounterForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        var fields = new[] { edt1, edt2, edt3, edt4, edt5, edt6, edt7, edt8, edt9 };
        foreach (var f in fields)
        {
            f.TextChanged += (_, _) => Recalculate();
        }

        BitBtn1.Click += (_, _) =>
        {
            foreach (var f in fields) f.Text = "0";
            Recalculate();
        };

        Image29.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
        Recalculate();
    }

    private void Recalculate()
    {
        static decimal Count(string s) =>
            decimal.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? Math.Max(0m, v) : 0m;

        var total =
            Count(edt1.Text) * 2000m +
            Count(edt3.Text) * 1000m +
            Count(edt4.Text) * 500m +
            Count(edt2.Text) * 200m +
            Count(edt5.Text) * 100m +
            Count(edt6.Text) * 50m +
            Count(edt7.Text) * 20m +
            Count(edt8.Text) * 10m +
            Count(edt9.Text) * 5m;

        advdt1.Text = $"{total:0.00} DA";
    }
}
