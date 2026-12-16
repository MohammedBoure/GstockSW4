using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Services;

namespace GStockSW4.Views.Dialogs;

public partial class SuccessMessageForm : Form
{
    public SuccessMessageForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        AdvGlowButton81.Click += (_, _) =>
        {
            DialogResult = DialogResult.OK;
            Close();
        };
        KeyPreview = true;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode is Keys.Enter or Keys.Escape)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        };
    }

    public static void ShowMessage(string message, IWin32Window? owner = null)
    {
        using var dlg = new SuccessMessageForm();
        dlg.GradientLabel1.Text = message;
        if (owner != null) dlg.ShowDialog(owner);
        else dlg.ShowDialog();
    }
}
