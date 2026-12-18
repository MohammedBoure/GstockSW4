using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GStockSW4.Controls;

public enum GradientLabelStyle
{
    FullHorizontal,
    FullVertical,
    BottomLine,
    CenterLine
}

/// <summary>
/// Gradient-filled or line-accented label matching Delphi TMS TGradientLabel.
/// </summary>
public class GradientLabel : Control
{
    private Color _colorFrom = Color.FromArgb(223, 232, 246);
    private Color _colorTo = Color.FromArgb(223, 232, 246);
    private Color _borderColor = Color.Transparent;
    private bool _gradientHorizontal = true;
    private GradientLabelStyle _gradientStyle = GradientLabelStyle.FullHorizontal;
    private bool _verticalText;
    private bool _isTransparentBackground;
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
        BackColor = Color.Transparent;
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
        set
        {
            _gradientHorizontal = value;
            if (_gradientStyle is GradientLabelStyle.FullHorizontal or GradientLabelStyle.FullVertical)
            {
                _gradientStyle = value ? GradientLabelStyle.FullHorizontal : GradientLabelStyle.FullVertical;
            }
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public GradientLabelStyle GradientStyle
    {
        get => _gradientStyle;
        set { _gradientStyle = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool VerticalText
    {
        get => _verticalText;
        set { _verticalText = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsTransparentBackground
    {
        get => _isTransparentBackground;
        set { _isTransparentBackground = value; Invalidate(); }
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

        var c1 = _colorFrom == Color.Transparent ? Color.FromArgb(53, 144, 194) : _colorFrom;
        var c2 = _colorTo == Color.Transparent ? c1 : _colorTo;

        if (_gradientStyle == GradientLabelStyle.BottomLine)
        {
            UiCompositeHelper.DrawSiblingPictureBackgrounds(this, e.Graphics);
            var lineRect = new Rectangle(0, Math.Max(0, rect.Height - 2), rect.Width, 2);
            using (var brush = new LinearGradientBrush(lineRect, c1, c2, LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(brush, lineRect);
            }
            DrawLabelText(e.Graphics, new Rectangle(0, 0, rect.Width, Math.Max(1, rect.Height - 2)));
            return;
        }

        if (_gradientStyle == GradientLabelStyle.CenterLine)
        {
            UiCompositeHelper.DrawSiblingPictureBackgrounds(this, e.Graphics);
            int lineY = rect.Height / 2;
            var lineRect = new Rectangle(0, lineY, rect.Width, 2);
            using (var brush = new LinearGradientBrush(lineRect, c1, c2, LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(brush, lineRect);
            }

            var trimmed = (Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(trimmed))
            {
                var measured = TextRenderer.MeasureText(e.Graphics, trimmed, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPrefix);
                int pad = 8;
                int boxW = Math.Min(rect.Width, measured.Width + pad * 2);
                int boxX = _textAlign switch
                {
                    ContentAlignment.TopLeft or ContentAlignment.MiddleLeft or ContentAlignment.BottomLeft => 8,
                    ContentAlignment.TopRight or ContentAlignment.MiddleRight or ContentAlignment.BottomRight => Math.Max(0, rect.Width - boxW - 8),
                    _ => Math.Max(0, (rect.Width - boxW) / 2)
                };

                var bg = Parent?.BackColor ?? SystemColors.Control;
                if (bg == Color.Transparent) bg = SystemColors.Control;
                using (var bgBrush = new SolidBrush(bg))
                {
                    e.Graphics.FillRectangle(bgBrush, boxX, 0, boxW, rect.Height);
                }
                TextRenderer.DrawText(e.Graphics, trimmed, Font, new Rectangle(boxX, 0, boxW, rect.Height), ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            }
            return;
        }

        if (_isTransparentBackground)
        {
            UiCompositeHelper.DrawSiblingPictureBackgrounds(this, e.Graphics);
            DrawLabelText(e.Graphics, rect);
            return;
        }

        var mode = (_gradientStyle == GradientLabelStyle.FullVertical || !_gradientHorizontal)
            ? LinearGradientMode.Vertical
            : LinearGradientMode.Horizontal;
        using (var brush = new LinearGradientBrush(rect, c1, c2, mode))
        {
            e.Graphics.FillRectangle(brush, rect);
        }

        if (_borderColor != Color.Transparent && _borderColor.A > 0)
        {
            using var pen = new Pen(_borderColor, 1f);
            e.Graphics.DrawRectangle(pen, 0, 0, rect.Width - 1, rect.Height - 1);
        }

        DrawLabelText(e.Graphics, rect);
    }

    private void DrawLabelText(Graphics g, Rectangle rect)
    {
        if (string.IsNullOrEmpty(Text)) return;

        if (_verticalText)
        {
            var state = g.Save();
            g.TranslateTransform(rect.Width / 2f, rect.Height / 2f);
            g.RotateTransform(-90f);
            using var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            using var tb = new SolidBrush(ForeColor);
            g.DrawString(Text.Trim(), Font, tb, new RectangleF(-rect.Height / 2f, -rect.Width / 2f, rect.Height, rect.Width), sf);
            g.Restore(state);
            return;
        }

        var flags = TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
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

        TextRenderer.DrawText(g, Text, Font, rect, ForeColor, flags);
    }
}
