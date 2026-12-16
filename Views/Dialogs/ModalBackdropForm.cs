using System.Windows.Forms;

namespace GStockSW4.Views.Dialogs;

public partial class ModalBackdropForm : Form
{
    public ModalBackdropForm()
    {
        InitializeComponent();
        KeyPreview = true;
        ShowInTaskbar = false;
        Opacity = 0.45;
        Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    public void SyncBounds(Form owner)
    {
        if (owner == null) return;
        Bounds = owner.Bounds;
        Owner = owner;
    }
}
