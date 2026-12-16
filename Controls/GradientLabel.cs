using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GStockSW4.Controls;

/// <summary>
/// Gradient-filled label matching Delphi TMS TGradientLabel.
/// </summary>
public class GradientLabel : Control
{
    private Color _colorFrom = Color.FromArgb(223, 232, 246);
    private Color _colorTo = Color.FromArgb(223, 232, 246);
    private Color _borderColor = Color.Transparent;
    private bool _gradientHorizontal = true;
    private ContentAlignment _textAlign = ContentAlignment.MiddleCenter;

    public GradientLabel()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);
        Size = new Size(100, 24);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ColorFrom
    {
        get => _colorFrom;
        set { _colorFrom = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ColorTo
    {
        get => _colorTo;
        set { _colorTo = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor
    {
        get => _borderColor;
        set { _borderColor = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool GradientHorizontal
    {
        get => _gradientHorizontal;
        set { _gradientHorizontal = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ContentAlignment TextAlign
    {
        get => _textAlign;
        set { _textAlign = value; Invalidate(); }
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var rect = ClientRectangle;
        if (rect.Width <= 0 || rect.Height <= 0) return;

        var mode = _gradientHorizontal ? LinearGradientMode.Horizontal : LinearGradientMode.Vertical;
        using (var brush = new LinearGradientBrush(rect, _colorFrom, _colorTo, mode))
        {
            e.Graphics.FillRectangle(brush, rect);
        }

        if (_borderColor != Color.Transparent && _borderColor.A > 0)
        {
            using var pen = new Pen(_borderColor, 1f);
            e.Graphics.DrawRectangle(pen, 0, 0, rect.Width - 1, rect.Height - 1);
        }

        if (!string.IsNullOrEmpty(Text))
        {
            var flags = TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis;
            flags |= _textAlign switch
            {
                ContentAlignment.TopLeft => TextFormatFlags.Left | TextFormatFlags.Top,
                ContentAlignment.TopCenter => TextFormatFlags.HorizontalCenter | TextFormatFlags.Top,
                ContentAlignment.TopRight => TextFormatFlags.Right | TextFormatFlags.Top,
                ContentAlignment.MiddleLeft => TextFormatFlags.Left | TextFormatFlags.VerticalCenter,
                ContentAlignment.MiddleCenter => TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter,
                ContentAlignment.MiddleRight => TextFormatFlags.Right | TextFormatFlags.VerticalCenter,
                ContentAlignment.BottomLeft => TextFormatFlags.Left | TextFormatFlags.Bottom,
                ContentAlignment.BottomCenter => TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom,
                ContentAlignment.BottomRight => TextFormatFlags.Right | TextFormatFlags.Bottom,
                _ => TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            };

            TextRenderer.DrawText(e.Graphics, Text, Font, rect, ForeColor, flags);
        }
    }
}
