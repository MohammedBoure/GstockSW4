using System.Windows.Forms;

namespace GStockSW4.Views.Forms;

public partial class PriceModeSelectorForm : Form
{
    public bool UseWholesale { get; private set; }

    public PriceModeSelectorForm()
    {
        InitializeComponent();
        KeyPreview = true;
        AdvGlowButton27.Click += (_, _) =>
        {
            UseWholesale = true;
            DialogResult = DialogResult.OK;
            Close();
        };
        AdvGlowButton1.Click += (_, _) =>
        {
            UseWholesale = false;
            DialogResult = DialogResult.OK;
            Close();
        };
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        };
    }
}
