using System.Windows.Forms;

namespace GStockSW4.Views.Forms;

public partial class FloatingOverlayForm : Form
{
    public FloatingOverlayForm()
    {
        InitializeComponent();
        KeyPreview = true;
        ShowInTaskbar = false;
        Click += (_, _) => Hide();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Hide(); };
    }

    public void AttachToOwner(Form owner)
    {
        if (owner == null) return;
        Bounds = owner.Bounds;
        Owner = owner;
    }
}
