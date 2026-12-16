using System.Windows.Forms;

namespace GStockSW4.Views.Forms;

public partial class WorkspaceHostForm : Form
{
    public WorkspaceHostForm()
    {
        InitializeComponent();
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    public void HostControl(Control content, string? title = null)
    {
        Controls.Clear();
        if (!string.IsNullOrWhiteSpace(title)) Text = title;
        content.Dock = DockStyle.Fill;
        Controls.Add(content);
    }
}
