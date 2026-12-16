using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GStockSW4.Controls;

/// <summary>
/// Custom double-buffered button supporting hover/down/disabled images and gradients,
/// matching Delphi TMS TAdvGlowButton, TAdvMetroButton, TAdvShapeButton, and TBitBtn.
/// </summary>
public class GlowButton : Control
{
    private bool _isHovered;
    private bool _isPressed;

    public GlowButton()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);
        Cursor = Cursors.Hand;
        Size = new Size(100, 36);
        BackColor = Color.Transparent;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Image? NormalImage { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Image? HotImage { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Image? DownImage { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Image? DisabledImage { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BackColorFrom { get; set; } = Color.FromArgb(245, 247, 250);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BackColorTo { get; set; } = Color.FromArgb(232, 237, 245);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color HotColor { get; set; } = Color.FromArgb(218, 232, 252);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color DownColor { get; set; } = Color.FromArgb(190, 214, 248);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor { get; set; } = Color.FromArgb(200, 210, 224);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color HotBorderColor { get; set; } = Color.FromArgb(120, 170, 235);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color HotForeColor { get; set; } = Color.Empty;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color DownForeColor { get; set; } = Color.Empty;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ImageOnlyMode { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowBorder { get; set; } = true;

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _isHovered = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _isHovered = false;
        _isPressed = false;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left)
        {
            _isPressed = true;
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_isPressed)
        {
            _isPressed = false;
            Invalidate();
        }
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

        e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

        Image? activeImg = !Enabled
            ? (DisabledImage ?? NormalImage)
            : _isPressed
                ? (DownImage ?? HotImage ?? NormalImage)
                : _isHovered
                    ? (HotImage ?? NormalImage)
                    : NormalImage;

        if (!ImageOnlyMode)
        {
            if (_isPressed && DownColor != Color.Empty)
            {
                using var b = new SolidBrush(DownColor);
                e.Graphics.FillRectangle(b, rect);
            }
            else if (_isHovered && HotColor != Color.Empty)
            {
                using var b = new SolidBrush(HotColor);
                e.Graphics.FillRectangle(b, rect);
            }
            else if (BackColorFrom != Color.Transparent)
            {
                using var b = new LinearGradientBrush(rect, BackColorFrom, BackColorTo == Color.Empty ? BackColorFrom : BackColorTo, LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(b, rect);
            }

            if (ShowBorder && BorderColor != Color.Transparent)
            {
                var bc = _isHovered && HotBorderColor != Color.Empty ? HotBorderColor : BorderColor;
                using var pen = new Pen(bc, 1f);
                e.Graphics.DrawRectangle(pen, 0, 0, rect.Width - 1, rect.Height - 1);
            }
        }

        var textColor = ForeColor;
        if (!Enabled) textColor = Color.Gray;
        else if (_isPressed && DownForeColor != Color.Empty) textColor = DownForeColor;
        else if (_isHovered && HotForeColor != Color.Empty) textColor = HotForeColor;

        if (activeImg != null)
        {
            if (ImageOnlyMode || string.IsNullOrWhiteSpace(Text))
            {
                // Fit image centered preserving aspect ratio if smaller or scaling down if larger
                var drawRect = GetCenteredImageRect(rect, activeImg.Size, stretchIfLarger: true);
                e.Graphics.DrawImage(activeImg, drawRect);
            }
            else
            {
                int maxImgSize = Math.Min(Math.Max(16, rect.Height - 10), 32);
                var imgSize = activeImg.Width <= maxImgSize && activeImg.Height <= maxImgSize
                    ? activeImg.Size
                    : new Size(maxImgSize, maxImgSize);

                int imgX = 8;
                int imgY = (rect.Height - imgSize.Height) / 2;
                e.Graphics.DrawImage(activeImg, new Rectangle(imgX, imgY, imgSize.Width, imgSize.Height));

                var textRect = new Rectangle(imgX + imgSize.Width + 4, 0, Math.Max(1, rect.Width - (imgX + imgSize.Width + 8)), rect.Height);
                TextRenderer.DrawText(e.Graphics, Text, Font, textRect, textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
                return;
            }
        }

        if (!string.IsNullOrWhiteSpace(Text))
        {
            TextRenderer.DrawText(e.Graphics, Text, Font, rect, textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }
    }

    private static Rectangle GetCenteredImageRect(Rectangle bounds, Size imgSize, bool stretchIfLarger)
    {
        if (imgSize.Width <= 0 || imgSize.Height <= 0)
            return bounds;

        if (!stretchIfLarger && imgSize.Width <= bounds.Width && imgSize.Height <= bounds.Height)
        {
            return new Rectangle(
                bounds.X + (bounds.Width - imgSize.Width) / 2,
                bounds.Y + (bounds.Height - imgSize.Height) / 2,
                imgSize.Width,
                imgSize.Height);
        }

        float ratio = Math.Min((float)bounds.Width / imgSize.Width, (float)bounds.Height / imgSize.Height);
        int w = Math.Max(1, (int)(imgSize.Width * ratio));
        int h = Math.Max(1, (int)(imgSize.Height * ratio));
        return new Rectangle(
            bounds.X + (bounds.Width - w) / 2,
            bounds.Y + (bounds.Height - h) / 2,
            w,
            h);
    }
}
