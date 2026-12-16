using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GStockSW4.Setup.UI;

/// <summary>
/// Displays the exact GStockSW4 splash/loading window styling (795x500 frameless card,
/// G-STOCK logo, codded footer, live status message, and bottom progress bar at y=400)
/// while installation, database setup, and network configuration run.
/// </summary>
public sealed class SetupSplashProgressForm : Form
{
    private readonly PictureBox _picLogo;
    private readonly Label _lblTitle;
    private readonly Label _lblStatus;
    private readonly Label _lblPercent;
    private readonly ProgressBar _progressBar;
    private readonly PictureBox _picFooter;

    public SetupSplashProgressForm(string subtitleText = "Installation & Configuration Réseau GStockSW4")
    {
        ClientSize = new Size(795, 500);
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;
        BackColor = Color.White;
        Text = "GStockSW4 — Installation";

        var ico = EmbeddedAssetLoader.LoadAppIcon();
        if (ico != null)
            Icon = ico;

        _picLogo = new PictureBox
        {
            Location = new Point(140, 118),
            Size = new Size(515, 72),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent,
            Image = EmbeddedAssetLoader.LoadImage("GStockSW4.Setup.logo.png")
        };

        _lblTitle = new Label
        {
            AutoSize = false,
            Location = new Point(20, 206),
            Size = new Size(755, 36),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(30, 92, 148),
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            Text = subtitleText
        };

        _lblStatus = new Label
        {
            AutoSize = false,
            Location = new Point(20, 366),
            Size = new Size(650, 26),
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(65, 82, 102),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
            Text = "Initialisation de l'installeur..."
        };

        _lblPercent = new Label
        {
            AutoSize = false,
            Location = new Point(680, 366),
            Size = new Size(95, 26),
            TextAlign = ContentAlignment.MiddleRight,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(30, 92, 148),
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Text = "0 %"
        };

        _progressBar = new ProgressBar
        {
            Location = new Point(0, 400),
            Size = new Size(795, 33),
            Minimum = 0,
            Maximum = 100,
            Value = 0,
            Style = ProgressBarStyle.Continuous
        };

        _picFooter = new PictureBox
        {
            Location = new Point(98, 444),
            Size = new Size(600, 46),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent,
            Image = EmbeddedAssetLoader.LoadImage("GStockSW4.Setup.footer.png")
        };

        Controls.AddRange([_picLogo, _lblTitle, _lblStatus, _lblPercent, _progressBar, _picFooter]);
    }

    public void UpdateProgress(int percent, string statusText)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => UpdateProgress(percent, statusText));
            return;
        }

        int clamped = Math.Clamp(percent, 0, 100);
        _progressBar.Value = clamped;
        _lblPercent.Text = $"{clamped} %";
        if (!string.IsNullOrWhiteSpace(statusText))
            _lblStatus.Text = statusText;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var topRect = new Rectangle(0, 0, Width, 10);
        using (var topBrush = new LinearGradientBrush(
                   topRect,
                   Color.FromArgb(20, 72, 128),
                   Color.FromArgb(42, 138, 228),
                   LinearGradientMode.Horizontal))
        {
            g.FillRectangle(topBrush, topRect);
        }

        var bodyRect = new Rectangle(0, 10, Width, Height - 10);
        using (var bgBrush = new LinearGradientBrush(
                   bodyRect,
                   Color.White,
                   Color.FromArgb(238, 245, 253),
                   LinearGradientMode.Vertical))
        {
            g.FillRectangle(bgBrush, bodyRect);
        }

        using var pen = new Pen(Color.FromArgb(30, 92, 148), 2f);
        g.DrawRectangle(pen, 1, 1, Width - 3, Height - 3);
    }
}
