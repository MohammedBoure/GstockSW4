using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace GStockSW4.Views.Forms;

public partial class DiscountEntryForm : Form
{
    private bool _syncing;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public decimal BasePrice { get; set; }
    public decimal DiscountAmount { get; private set; }
    public double DiscountPercent { get; private set; }

    public DiscountEntryForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        Load += (_, _) =>
        {
            _syncing = true;
            prix.Text = BasePrice.ToString("0.00", CultureInfo.InvariantCulture);
            rms.Text = DiscountAmount.ToString("0.00", CultureInfo.InvariantCulture);
            AdvLUEdit1.Text = Math.Max(0m, BasePrice - DiscountAmount).ToString("0.00", CultureInfo.InvariantCulture);
            _syncing = false;
            rms.Focus();
        };

        rms.TextChanged += (_, _) =>
        {
            if (_syncing) return;
            _syncing = true;
            var disc = Math.Clamp(ParseDec(rms.Text), 0m, Math.Max(0m, BasePrice));
            AdvLUEdit1.Text = (BasePrice - disc).ToString("0.00", CultureInfo.InvariantCulture);
            _syncing = false;
        };

        AdvLUEdit1.TextChanged += (_, _) =>
        {
            if (_syncing) return;
            _syncing = true;
            var net = Math.Clamp(ParseDec(AdvLUEdit1.Text), 0m, Math.Max(0m, BasePrice));
            rms.Text = (BasePrice - net).ToString("0.00", CultureInfo.InvariantCulture);
            _syncing = false;
        };

        BitBtn3.Click += (_, _) => ConfirmAndClose();
        AdvShapeButton4.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                ConfirmAndClose();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        };
    }

    private void ConfirmAndClose()
    {
        var baseAmt = ParseDec(prix.Text);
        if (baseAmt > 0m) BasePrice = baseAmt;
        DiscountAmount = Math.Clamp(ParseDec(rms.Text), 0m, Math.Max(0m, BasePrice));
        DiscountPercent = BasePrice > 0m ? (double)(DiscountAmount * 100m / BasePrice) : 0;
        DialogResult = DialogResult.OK;
        Close();
    }

    private static decimal ParseDec(string s) =>
        decimal.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;
}
