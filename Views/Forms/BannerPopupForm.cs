using System.Windows.Forms;

namespace GStockSW4.Views.Forms;

public partial class BannerPopupForm : Form
{
    public BannerPopupForm()
    {
        InitializeComponent();
        KeyPreview = true;
        Click += (_, _) => Close();
        Image1.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Enter) Close(); };
    }
}
