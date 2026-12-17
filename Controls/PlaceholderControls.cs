using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GStockSW4.Controls;

/// <summary>
/// Collapsible side panel matching Delphi TSplitView.
/// </summary>
public class SplitViewPanel : Panel
{
    public SplitViewPanel()
    {
        BorderStyle = BorderStyle.FixedSingle;
    }
}

/// <summary>
/// Circular progress indicator matching Delphi TAdvSmoothCircularProgress.
/// </summary>
public class CircularProgressControl : Control
{
    private int _value = 65;

    public CircularProgressControl()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);
        BackColor = Color.Transparent;
        Size = new Size(130, 130);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Value
    {
        get => _value;
        set { _value = Math.Clamp(value, 0, 100); Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        int diameter = Math.Max(24, Math.Min(Width, Height) - 16);
        int x = (Width - diameter) / 2;
        int y = (Height - diameter) / 2;
        var rect = new Rectangle(x, y, diameter, diameter);

        using var bgPen = new Pen(Color.FromArgb(217, 227, 238), 10f);
        using var fgPen = new Pen(Color.FromArgb(53, 144, 194), 10f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };
        e.Graphics.DrawEllipse(bgPen, rect);
        if (_value > 0)
            e.Graphics.DrawArc(fgPen, rect, -90, (int)(360f * _value / 100f));
    }
}

/// <summary>
/// Placeholder panel for TeeChart TDBChart statistical charts (ready for LiveCharts/ScottPlot later).
/// </summary>
public class ChartPlaceholderControl : Panel
{
    public ChartPlaceholderControl()
    {
        BorderStyle = BorderStyle.FixedSingle;
        BackColor = Color.White;
        Paint += OnChartPaint;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string ChartTitle { get; set; } = "Statistiques";

    private void OnChartPaint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = ClientRectangle;
        if (rect.Width < 40 || rect.Height < 40) return;

        using var axisPen = new Pen(Color.FromArgb(180, 190, 200), 1f);
        g.DrawLine(axisPen, 32, 28, 32, rect.Height - 24);
        g.DrawLine(axisPen, 32, rect.Height - 24, rect.Width - 16, rect.Height - 24);

        var bars = new[] { 0.45f, 0.72f, 0.58f, 0.85f, 0.64f, 0.90f };
        int availW = Math.Max(60, rect.Width - 64);
        int barW = Math.Max(12, availW / (bars.Length * 2));
        int maxH = Math.Max(20, rect.Height - 60);

        using var barBrush = new SolidBrush(Color.FromArgb(74, 144, 226));
        for (int i = 0; i < bars.Length; i++)
        {
            int bh = (int)(maxH * bars[i]);
            int bx = 46 + i * (barW * 2);
            int by = rect.Height - 24 - bh;
            if (bx + barW < rect.Width - 10)
                g.FillRectangle(barBrush, bx, by, barW, bh);
        }

        TextRenderer.DrawText(g, ChartTitle, Font, new Rectangle(8, 6, rect.Width - 16, 20), Color.DimGray,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}

/// <summary>
/// Live report/label preview control replacing FastReport TfrxPreview.
/// </summary>
public class ReportPreviewPlaceholder : Panel
{
    private Image? _previewImage;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Image? PreviewImage
    {
        get => _previewImage;
        set
        {
            if (ReferenceEquals(_previewImage, value)) return;
            _previewImage?.Dispose();
            _previewImage = value;
            Invalidate();
        }
    }

    public ReportPreviewPlaceholder()
    {
        DoubleBuffered = true;
        BorderStyle = BorderStyle.FixedSingle;
        BackColor = Color.FromArgb(248, 250, 253);
        Paint += (_, e) =>
        {
            var g = e.Graphics;
            if (_previewImage != null)
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                var availW = Math.Max(10, ClientSize.Width - 10);
                var availH = Math.Max(10, ClientSize.Height - 10);
                float ratio = Math.Min((float)availW / _previewImage.Width, (float)availH / _previewImage.Height);
                int w = Math.Max(1, (int)(_previewImage.Width * ratio));
                int h = Math.Max(1, (int)(_previewImage.Height * ratio));
                int x = (ClientSize.Width - w) / 2;
                int y = (ClientSize.Height - h) / 2;
                g.DrawImage(_previewImage, x, y, w, h);
                return;
            }

            TextRenderer.DrawText(g, "Aperçu du ticket", Font, ClientRectangle, Color.Gray,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
    }
}

/// <summary>
/// Visual touch keyboard placeholder matching Delphi TAdvSmoothTouchKeyBoard.
/// </summary>
public class TouchKeyboardControl : Panel
{
    public TouchKeyboardControl()
    {
        BorderStyle = BorderStyle.FixedSingle;
        BackColor = Color.FromArgb(242, 244, 248);
        Paint += (_, e) =>
        {
            TextRenderer.DrawText(e.Graphics, "Clavier Tactile", Font, ClientRectangle, Color.DimGray,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
    }
}

/// <summary>
/// Visual calculator placeholder matching Delphi TAdvSmoothCalculator / TRzCalculator.
/// </summary>
public class CalculatorControl : Panel
{
    public CalculatorControl()
    {
        BorderStyle = BorderStyle.FixedSingle;
        BackColor = Color.FromArgb(248, 249, 252);
        Paint += (_, e) =>
        {
            TextRenderer.DrawText(e.Graphics, "Calculatrice", Font, ClientRectangle, Color.DimGray,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
    }
}
