using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GStockSW4.Controls;

/// <summary>
/// Flat bordered text box matching Delphi TMS TAdvLUEdit, TDBAdvLUEdit, and VCL TEdit.
/// </summary>
public class LookupTextBox : Control
{
    private readonly TextBox _inner;
    private Color _borderColor = Color.FromArgb(165, 185, 210);

    public LookupTextBox()
    {
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = Color.White;
        Size = new Size(160, 26);

        _inner = new TextBox
        {
            BorderStyle = BorderStyle.None,
            Location = new Point(5, 4),
            Width = Width - 10,
            Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top
        };

        _inner.TextChanged += (_, e) => OnTextChanged(e);
        _inner.KeyDown += (_, e) => OnKeyDown(e);
        _inner.KeyPress += (_, e) => OnKeyPress(e);
        _inner.KeyUp += (_, e) => OnKeyUp(e);

        Controls.Add(_inner);
        LayoutInner();
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [System.Diagnostics.CodeAnalysis.AllowNull]
    public override string Text
    {
        get => _inner.Text;
        set => _inner.Text = value ?? string.Empty;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor
    {
        get => _borderColor;
        set { _borderColor = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string PlaceholderText
    {
        get => _inner.PlaceholderText;
        set => _inner.PlaceholderText = value ?? string.Empty;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public HorizontalAlignment TextAlign
    {
        get => _inner.TextAlign;
        set => _inner.TextAlign = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public CharacterCasing CharacterCasing
    {
        get => _inner.CharacterCasing;
        set => _inner.CharacterCasing = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool UseSystemPasswordChar
    {
        get => _inner.UseSystemPasswordChar;
        set => _inner.UseSystemPasswordChar = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ReadOnly
    {
        get => _inner.ReadOnly;
        set => _inner.ReadOnly = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override Color BackColor
    {
        get => base.BackColor;
        set
        {
            base.BackColor = value == Color.Transparent ? Color.White : value;
            if (_inner != null) _inner.BackColor = base.BackColor;
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override Color ForeColor
    {
        get => base.ForeColor;
        set
        {
            base.ForeColor = value;
            if (_inner != null) _inner.ForeColor = value;
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [System.Diagnostics.CodeAnalysis.AllowNull]
    public override Font Font
    {
        get => base.Font;
        set
        {
            base.Font = value ?? SystemFonts.DefaultFont;
            if (_inner != null)
            {
                _inner.Font = base.Font;
                LayoutInner();
            }
        }
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        LayoutInner();
    }

    private void LayoutInner()
    {
        if (_inner == null) return;
        int y = Math.Max(2, (Height - _inner.Height) / 2);
        _inner.Location = new Point(5, y);
        _inner.Width = Math.Max(10, Width - 10);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(_borderColor, 1f);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}
