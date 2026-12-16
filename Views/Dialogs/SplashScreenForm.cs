using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Dialogs;

public partial class SplashScreenForm : Form
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 25 };
    private readonly Label _lblSubtitle;
    private readonly Label _lblStatus;
    private readonly PictureBox _picFooter;
    private bool _manualMode;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string StatusText
    {
        get => _lblStatus.Text;
        set
        {
            if (_lblStatus.InvokeRequired)
            {
                _lblStatus.BeginInvoke(() => _lblStatus.Text = value);
                return;
            }
            _lblStatus.Text = value;
            _lblStatus.Refresh();
        }
    }

    public SplashScreenForm()
    {
        InitializeComponent();
        DoubleBuffered = true;
        KeyPreview = true;
        BackColor = Color.White;

        var appIcon = UiImageStore.GetAppIcon();
        if (appIcon != null)
            Icon = appIcon;

        ProgressBar1.Minimum = 0;
        ProgressBar1.Maximum = 100;
        AdvSmoothProgressBar1.Minimum = 0;
        AdvSmoothProgressBar1.Maximum = 100;

        // Style cxImage1 cleanly inside the 795x500 frameless splash surface without touching .Designer.cs
        cxImage1.Location = new Point(140, 128);
        cxImage1.Size = new Size(515, 70);
        cxImage1.SizeMode = PictureBoxSizeMode.Zoom;
        cxImage1.BackColor = Color.Transparent;
        cxImage1.Image = UiImageStore.Get("img_7ec419b61635.png");

        _lblSubtitle = new Label
        {
            AutoSize = false,
            Size = new Size(795, 34),
            Location = new Point(0, 212),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(30, 92, 148),
            Font = UiFontStore.GetFont("Montserrat", 13.5f, FontStyle.Bold),
            Text = "Gestion Commerciale & Stock — Édition Réseau"
        };
        Controls.Add(_lblSubtitle);

        _lblStatus = new Label
        {
            AutoSize = false,
            Size = new Size(755, 24),
            Location = new Point(20, 370),
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(75, 92, 112),
            Font = UiFontStore.GetFont("Segoe UI", 9.5f, FontStyle.Regular),
            Text = "Chargement de l'application..."
        };
        Controls.Add(_lblStatus);

        _picFooter = new PictureBox
        {
            Location = new Point(98, 444),
            Size = new Size(600, 46),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent,
            Image = UiImageStore.Get("img_f6ad84e3910b.png")
        };
        Controls.Add(_picFooter);

        AdvSmoothProgressBar1.BringToFront();

        Load += (_, _) =>
        {
            if (_manualMode) return;
            _timer.Tick += (_, _) =>
            {
                var next = Math.Min(100, ProgressBar1.Value + 5);
                ProgressBar1.Value = next;
                AdvSmoothProgressBar1.Value = next;
                if (next >= 100)
                {
                    _timer.Stop();
                    DialogResult = DialogResult.OK;
                    Close();
                }
            };
            _timer.Start();
        };

        FormClosed += (_, _) => _timer.Dispose();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    public void EnableManualProgress()
    {
        _manualMode = true;
        _timer.Stop();
    }

    public void SetProgress(int percent, string? status = null)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => SetProgress(percent, status));
            return;
        }

        int clamped = Math.Clamp(percent, 0, 100);
        ProgressBar1.Value = clamped;
        AdvSmoothProgressBar1.Value = clamped;
        if (!string.IsNullOrWhiteSpace(status))
            _lblStatus.Text = status;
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

        using var borderPen = new Pen(Color.FromArgb(30, 92, 148), 2f);
        g.DrawRectangle(borderPen, 1, 1, Width - 3, Height - 3);
    }
}
