using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GStockSW4.Controls;

/// <summary>
/// Custom GDI+ toggle switch matching Delphi VCL TToggleSwitch.
/// </summary>
public class ToggleSwitchControl : Control
{
    private bool _checked;

    public ToggleSwitchControl()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);
        Cursor = Cursors.Hand;
        Size = new Size(50, 22);
    }

    public event EventHandler? CheckedChanged;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Checked
    {
        get => _checked;
        set
        {
            if (_checked == value) return;
            _checked = value;
            Invalidate();
            CheckedChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        Checked = !Checked;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(1, 1, Math.Max(10, Width - 3), Math.Max(10, Height - 3));
        int radius = rect.Height;

        using var path = new GraphicsPath();
        path.AddArc(rect.X, rect.Y, radius, radius, 90, 180);
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 180);
        path.CloseFigure();

        var trackColor = _checked ? Color.FromArgb(46, 139, 87) : Color.FromArgb(180, 188, 198);
        using (var tb = new SolidBrush(trackColor))
            e.Graphics.FillPath(tb, path);

        int knobSize = Math.Max(8, rect.Height - 4);
        int knobX = _checked ? rect.Right - knobSize - 2 : rect.X + 2;
        using var kb = new SolidBrush(Color.White);
        e.Graphics.FillEllipse(kb, knobX, rect.Y + 2, knobSize, knobSize);
    }
}
