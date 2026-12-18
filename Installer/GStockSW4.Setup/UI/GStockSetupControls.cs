using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GStockSW4.Setup.UI;

public enum SetupLabelStyle
{
    FullVertical,
    FullHorizontal,
    BottomLine,
    CenterLine
}

public enum SetupButtonTone
{
    Sky,
    PrimaryBlue,
    ConfirmGreen,
    DangerRed
}

/// <summary>
/// Gradient-filled or line-accented label matching GStockSW4's native GradientLabel.
/// </summary>
public sealed class SetupGradientLabel : Control
{
    private Color _colorFrom = Color.FromArgb(96, 175, 207);
    private Color _colorTo = Color.FromArgb(53, 144, 194);
    private SetupLabelStyle _style = SetupLabelStyle.BottomLine;
    private ContentAlignment _textAlign = ContentAlignment.MiddleCenter;

    public SetupGradientLabel()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ColorFrom { get => _colorFrom; set { _colorFrom = value; Invalidate(); } }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ColorTo { get => _colorTo; set { _colorTo = value; Invalidate(); } }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public SetupLabelStyle LabelStyle { get => _style; set { _style = value; Invalidate(); } }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ContentAlignment TextAlign { get => _textAlign; set { _textAlign = value; Invalidate(); } }

    protected override void OnPaint(PaintEventArgs e)
    {
        var rect = ClientRectangle;
        if (rect.Width <= 0 || rect.Height <= 0) return;

        if (_style == SetupLabelStyle.BottomLine)
        {
            var lineRect = new Rectangle(0, Math.Max(0, rect.Height - 2), rect.Width, 2);
            using var brush = new LinearGradientBrush(lineRect, _colorFrom, _colorTo, LinearGradientMode.Horizontal);
            e.Graphics.FillRectangle(brush, lineRect);
            DrawAlignedText(e.Graphics, new Rectangle(0, 0, rect.Width, Math.Max(1, rect.Height - 2)));
            return;
        }

        if (_style == SetupLabelStyle.CenterLine)
        {
            var lineRect = new Rectangle(0, rect.Height / 2, rect.Width, 2);
            using var brush = new LinearGradientBrush(lineRect, _colorFrom, _colorTo, LinearGradientMode.Horizontal);
            e.Graphics.FillRectangle(brush, lineRect);

            var trimmed = (Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(trimmed))
            {
                var measured = TextRenderer.MeasureText(e.Graphics, trimmed, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPrefix);
                int boxW = Math.Min(rect.Width, measured.Width + 16);
                int boxX = _textAlign is ContentAlignment.MiddleLeft or ContentAlignment.TopLeft or ContentAlignment.BottomLeft
                    ? 8
                    : Math.Max(0, (rect.Width - boxW) / 2);
                var bg = Parent?.BackColor ?? SystemColors.Control;
                if (bg == Color.Transparent) bg = SystemColors.Control;
                using var bgBrush = new SolidBrush(bg);
                e.Graphics.FillRectangle(bgBrush, boxX, 0, boxW, rect.Height);
                TextRenderer.DrawText(e.Graphics, trimmed, Font, new Rectangle(boxX, 0, boxW, rect.Height), ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            }
            return;
        }

        var mode = _style == SetupLabelStyle.FullVertical ? LinearGradientMode.Vertical : LinearGradientMode.Horizontal;
        using (var brush = new LinearGradientBrush(rect, _colorFrom, _colorTo, mode))
            e.Graphics.FillRectangle(brush, rect);
        DrawAlignedText(e.Graphics, rect);
    }

    private void DrawAlignedText(Graphics g, Rectangle rect)
    {
        if (string.IsNullOrEmpty(Text)) return;
        var flags = TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
        flags |= _textAlign switch
        {
            ContentAlignment.MiddleLeft => TextFormatFlags.Left | TextFormatFlags.VerticalCenter,
            ContentAlignment.MiddleRight => TextFormatFlags.Right | TextFormatFlags.VerticalCenter,
            ContentAlignment.TopLeft => TextFormatFlags.Left | TextFormatFlags.Top,
            _ => TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
        };
        TextRenderer.DrawText(g, Text, Font, rect, ForeColor, flags);
    }
}

/// <summary>
/// Double-buffered gradient button matching GStockSW4's native GlowButton.
/// </summary>
public sealed class SetupGlowButton : Control
{
    private bool _hovered;
    private bool _pressed;

    public SetupGlowButton()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);
        Cursor = Cursors.Hand;
        BackColor = SystemColors.Control;
        Font = new Font("Century Gothic", 9.0f, FontStyle.Bold);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BackColorFrom { get; set; } = Color.FromArgb(190, 217, 238);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BackColorTo { get; set; } = Color.FromArgb(160, 208, 238);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color HotColor { get; set; } = Color.FromArgb(45, 152, 218);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color DownColor { get; set; } = Color.FromArgb(69, 170, 242);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor { get; set; } = Color.FromArgb(190, 217, 238);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color HotForeColor { get; set; } = Color.White;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Image? NormalImage { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ImageOnlyMode { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowBorder { get; set; } = true;

    public void ApplyTone(SetupButtonTone tone)
    {
        switch (tone)
        {
            case SetupButtonTone.PrimaryBlue:
                BackColorFrom = Color.FromArgb(79, 144, 194);
                BackColorTo = Color.FromArgb(21, 98, 163);
                HotColor = Color.FromArgb(45, 152, 218);
                DownColor = Color.FromArgb(21, 98, 163);
                BorderColor = Color.FromArgb(69, 170, 242);
                ForeColor = Color.White;
                HotForeColor = Color.White;
                break;
            case SetupButtonTone.ConfirmGreen:
                BackColorFrom = Color.FromArgb(66, 184, 114);
                BackColorTo = Color.FromArgb(34, 148, 82);
                HotColor = Color.FromArgb(46, 204, 113);
                DownColor = Color.FromArgb(28, 128, 70);
                BorderColor = Color.FromArgb(34, 148, 82);
                ForeColor = Color.White;
                HotForeColor = Color.White;
                break;
            case SetupButtonTone.DangerRed:
                BackColorFrom = Color.FromArgb(255, 124, 124);
                BackColorTo = Color.FromArgb(255, 104, 104);
                HotColor = Color.FromArgb(231, 76, 60);
                DownColor = Color.FromArgb(192, 57, 43);
                BorderColor = Color.FromArgb(190, 217, 238);
                ForeColor = Color.White;
                HotForeColor = Color.White;
                break;
            default:
                BackColorFrom = Color.FromArgb(190, 217, 238);
                BackColorTo = Color.FromArgb(160, 208, 238);
                HotColor = Color.FromArgb(45, 152, 218);
                DownColor = Color.FromArgb(69, 170, 242);
                BorderColor = Color.FromArgb(190, 217, 238);
                ForeColor = SystemColors.WindowText;
                HotForeColor = Color.White;
                break;
        }
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; _pressed = false; Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); if (_pressed) { _pressed = false; Invalidate(); } }
    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var rect = ClientRectangle;
        if (rect.Width <= 0 || rect.Height <= 0) return;

        if (!ImageOnlyMode)
        {
            if (!Enabled)
            {
                using var b = new SolidBrush(Color.FromArgb(228, 234, 242));
                e.Graphics.FillRectangle(b, rect);
            }
            else if (_pressed)
            {
                using var b = new SolidBrush(DownColor);
                e.Graphics.FillRectangle(b, rect);
            }
            else if (_hovered)
            {
                using var b = new SolidBrush(HotColor);
                e.Graphics.FillRectangle(b, rect);
            }
            else
            {
                using var b = new LinearGradientBrush(rect, BackColorFrom, BackColorTo, LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(b, rect);
            }

            if (ShowBorder && BorderColor != Color.Transparent)
            {
                using var pen = new Pen(BorderColor, 1f);
                e.Graphics.DrawRectangle(pen, 0, 0, rect.Width - 1, rect.Height - 1);
            }
        }
        else
        {
            using var bg = new SolidBrush(BackColor);
            e.Graphics.FillRectangle(bg, rect);
        }

        if (NormalImage != null && ImageOnlyMode)
        {
            int ix = Math.Max(0, (rect.Width - NormalImage.Width) / 2);
            int iy = Math.Max(0, (rect.Height - NormalImage.Height) / 2);
            e.Graphics.DrawImage(NormalImage, ix, iy, Math.Min(rect.Width, NormalImage.Width), Math.Min(rect.Height, NormalImage.Height));
            return;
        }

        if (!string.IsNullOrWhiteSpace(Text))
        {
            var tc = !Enabled ? Color.Gray : (_hovered ? HotForeColor : ForeColor);
            TextRenderer.DrawText(e.Graphics, Text, Font, rect, tc,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
        }
    }
}

/// <summary>
/// Flat bordered input matching GStockSW4's LookupTextBox (#45AAF2 border).
/// </summary>
public sealed class SetupTextBox : Control
{
    private readonly TextBox _inner;
    private Color _borderColor = Color.FromArgb(69, 170, 242);

    public SetupTextBox()
    {
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = Color.White;
        Size = new Size(200, 26);
        Font = new Font("Arial", 9.5f, FontStyle.Bold);

        _inner = new TextBox
        {
            BorderStyle = BorderStyle.None,
            Location = new Point(5, 4),
            Width = Width - 10,
            Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
            BackColor = Color.White,
            ForeColor = SystemColors.WindowText,
            Font = Font
        };
        _inner.TextChanged += (_, e) => OnTextChanged(e);
        Controls.Add(_inner);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [System.Diagnostics.CodeAnalysis.AllowNull]
    public override string Text { get => _inner.Text; set => _inner.Text = value ?? string.Empty; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool UseSystemPasswordChar { get => _inner.UseSystemPasswordChar; set => _inner.UseSystemPasswordChar = value; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ReadOnly { get => _inner.ReadOnly; set => _inner.ReadOnly = value; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor { get => _borderColor; set { _borderColor = value; Invalidate(); } }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        if (_inner == null) return;
        _inner.Enabled = Enabled;
        BackColor = Enabled ? Color.White : Color.FromArgb(240, 242, 245);
        _inner.BackColor = BackColor;
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (_inner == null) return;
        _inner.Location = new Point(5, Math.Max(2, (Height - _inner.Height) / 2));
        _inner.Width = Math.Max(10, Width - 10);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(_borderColor, 1f);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}

/// <summary>
/// Left vertical GStock gradient sidebar showing branding and current wizard step progression.
/// </summary>
public sealed class SetupSidebarPanel : Panel
{
    private readonly string[] _steps;
    private int _currentStep;

    public SetupSidebarPanel(string[] steps)
    {
        _steps = steps;
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CurrentStep
    {
        get => _currentStep;
        set { _currentStep = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var rect = ClientRectangle;
        if (rect.Width <= 0 || rect.Height <= 0) return;

        using (var bg = new LinearGradientBrush(rect, Color.FromArgb(79, 144, 194), Color.FromArgb(21, 98, 163), LinearGradientMode.Vertical))
        {
            e.Graphics.FillRectangle(bg, rect);
        }

        using var stepFont = new Font("Century Gothic", 9.0f, FontStyle.Regular);
        using var activeFont = new Font("Century Gothic", 9.2f, FontStyle.Bold);
        using var badgeFont = new Font("Century Gothic", 8.5f, FontStyle.Bold);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        int y = 92;
        for (int i = 0; i < _steps.Length; i++)
        {
            bool isDone = i < _currentStep;
            bool isActive = i == _currentStep;
            var rowRect = new Rectangle(10, y, rect.Width - 20, 34);

            if (isActive)
            {
                using var hi = new SolidBrush(Color.FromArgb(55, 255, 255, 255));
                e.Graphics.FillRectangle(hi, rowRect);
                using var border = new Pen(Color.FromArgb(140, 255, 255, 255), 1f);
                e.Graphics.DrawRectangle(border, rowRect);
            }

            var circleRect = new Rectangle(18, y + 6, 22, 22);
            using (var cBrush = new SolidBrush(isDone ? Color.FromArgb(46, 204, 113) : (isActive ? Color.White : Color.FromArgb(50, 255, 255, 255))))
            {
                e.Graphics.FillEllipse(cBrush, circleRect);
            }
            string numText = isDone ? "✓" : (i + 1).ToString();
            var numColor = isDone ? Color.White : (isActive ? Color.FromArgb(21, 98, 163) : Color.White);
            TextRenderer.DrawText(e.Graphics, numText, badgeFont, circleRect, numColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            var textRect = new Rectangle(48, y, rect.Width - 60, 34);
            var textColor = isActive ? Color.White : (isDone ? Color.FromArgb(225, 245, 232) : Color.FromArgb(210, 230, 246));
            TextRenderer.DrawText(e.Graphics, _steps[i], isActive ? activeFont : stepFont, textRect, textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            y += 42;
        }
    }
}

/// <summary>
/// GStock-styled smooth gradient progress bar with crisp #45AAF2 perimeter border.
/// </summary>
public sealed class SetupProgressBar : Control
{
    private int _value;

    public SetupProgressBar()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.FromArgb(232, 238, 245);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Value
    {
        get => _value;
        set { _value = Math.Clamp(value, 0, 100); Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var rect = ClientRectangle;
        if (rect.Width <= 2 || rect.Height <= 2) return;

        using (var bg = new SolidBrush(BackColor))
            e.Graphics.FillRectangle(bg, rect);

        if (_value > 0)
        {
            int fillW = Math.Max(4, (int)((rect.Width - 2) * (_value / 100.0)));
            var fillRect = new Rectangle(1, 1, fillW, rect.Height - 2);
            using var br = new LinearGradientBrush(fillRect, Color.FromArgb(79, 168, 224), Color.FromArgb(21, 98, 163), LinearGradientMode.Vertical);
            e.Graphics.FillRectangle(br, fillRect);
        }

        using var pen = new Pen(Color.FromArgb(69, 170, 242), 1f);
        e.Graphics.DrawRectangle(pen, 0, 0, rect.Width - 1, rect.Height - 1);
    }
}
