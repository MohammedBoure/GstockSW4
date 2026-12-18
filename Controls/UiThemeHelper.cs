using System.Collections.Concurrent;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace GStockSW4.Controls;

/// <summary>
/// Shared GDI+ helpers for sibling transparency compositing over PictureBox backgrounds.
/// </summary>
public static class UiCompositeHelper
{
    public static void DrawSiblingPictureBackgrounds(Control ctrl, Graphics g)
    {
        var parent = ctrl.Parent;
        if (parent == null) return;

        int myIdx = parent.Controls.GetChildIndex(ctrl);
        // Controls with higher index are behind 'ctrl' in WinForms WM_PAINT Z-order
        for (int i = parent.Controls.Count - 1; i > myIdx; i--)
        {
            var sib = parent.Controls[i];
            if (!sib.Visible) continue;
            if (sib is PictureBox pb && pb.Image != null && pb.Bounds.IntersectsWith(ctrl.Bounds))
            {
                var state = g.Save();
                int dx = pb.Left - ctrl.Left;
                int dy = pb.Top - ctrl.Top;
                g.TranslateTransform(dx, dy);
                DrawPictureBoxImage(pb, g);
                g.Restore(state);
            }
        }
    }

    private static void DrawPictureBoxImage(PictureBox pb, Graphics g)
    {
        var img = pb.Image;
        if (img == null || pb.Width <= 0 || pb.Height <= 0) return;

        if (pb.SizeMode == PictureBoxSizeMode.StretchImage)
        {
            g.DrawImage(img, 0, 0, pb.Width, pb.Height);
        }
        else if (pb.SizeMode == PictureBoxSizeMode.Zoom)
        {
            float ratio = Math.Min((float)pb.Width / img.Width, (float)pb.Height / img.Height);
            int w = Math.Max(1, (int)(img.Width * ratio));
            int h = Math.Max(1, (int)(img.Height * ratio));
            int x = (pb.Width - w) / 2;
            int y = (pb.Height - h) / 2;
            g.DrawImage(img, x, y, w, h);
        }
        else if (pb.SizeMode == PictureBoxSizeMode.CenterImage)
        {
            int x = (pb.Width - img.Width) / 2;
            int y = (pb.Height - img.Height) / 2;
            g.DrawImage(img, x, y, img.Width, img.Height);
        }
        else
        {
            g.DrawImage(img, 0, 0, img.Width, img.Height);
        }
    }
}

/// <summary>
/// Thread-safe cached loader for extracted UI images stored under Assets/Images.
/// </summary>
public static class UiImageStore
{
    private static readonly ConcurrentDictionary<string, Image?> Cache = new(StringComparer.OrdinalIgnoreCase);

    private static Icon? _cachedAppIcon;
    private static bool _appIconTried;

    /// <summary>
    /// Loads the application icon from Assets/gstock.ico or the executable's embedded icon.
    /// </summary>
    public static Icon? GetAppIcon()
    {
        if (_appIconTried)
            return _cachedAppIcon;
        _appIconTried = true;

        try
        {
            var icoPath = Path.Combine(AppContext.BaseDirectory, "Assets", "gstock.ico");
            if (File.Exists(icoPath))
            {
                _cachedAppIcon = new Icon(icoPath);
                return _cachedAppIcon;
            }

            if (!string.IsNullOrWhiteSpace(Environment.ProcessPath) && File.Exists(Environment.ProcessPath))
            {
                _cachedAppIcon = Icon.ExtractAssociatedIcon(Environment.ProcessPath);
                return _cachedAppIcon;
            }
        }
        catch
        {
            // Ignore icon load failure
        }
        return null;
    }

    /// <summary>
    /// Loads an image relative to Assets/Images (or returns null if missing/invalid).
    /// </summary>
    public static Image? Get(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return null;

        return Cache.GetOrAdd(relativePath, static key =>
        {
            try
            {
                var baseDir = AppContext.BaseDirectory;
                var fullPath = Path.Combine(baseDir, "Assets", "Images", key);
                if (!File.Exists(fullPath))
                    return null;

                var bytes = File.ReadAllBytes(fullPath);
                if (bytes.Length == 0)
                    return null;

                using var ms = new MemoryStream(bytes);
                using var temp = Image.FromStream(ms, useEmbeddedColorManagement: false, validateImageData: true);
                return new Bitmap(temp);
            }
            catch
            {
                return null;
            }
        });
    }
}

/// <summary>
/// Loads bundled TTF fonts from Assets/Fonts with graceful fallback to system fonts.
/// </summary>
public static class UiFontStore
{
    private static readonly PrivateFontCollection FontCollection = new();
    private static readonly Dictionary<string, FontFamily> LoadedFamilies = new(StringComparer.OrdinalIgnoreCase);
    private static bool _initialized;
    private static readonly object SyncLock = new();

    private static void EnsureInitialized()
    {
        if (_initialized) return;
        lock (SyncLock)
        {
            if (_initialized) return;
            try
            {
                var fontsDir = Path.Combine(AppContext.BaseDirectory, "Assets", "Fonts");
                if (Directory.Exists(fontsDir))
                {
                    foreach (var file in Directory.EnumerateFiles(fontsDir, "*.ttf"))
                    {
                        try
                        {
                            FontCollection.AddFontFile(file);
                        }
                        catch
                        {
                            // Ignore individual malformed font files
                        }
                    }

                    foreach (var fam in FontCollection.Families)
                    {
                        LoadedFamilies.TryAdd(fam.Name, fam);
                    }
                }
            }
            catch
            {
                // Ignore font loading errors and use system fallback
            }
            _initialized = true;
        }
    }

    /// <summary>
    /// Resolves a Font by family name, size in points, and style.
    /// </summary>
    public static Font GetFont(string? familyName, float sizePt, FontStyle style = FontStyle.Regular)
    {
        EnsureInitialized();
        var clampedSize = Math.Max(6.5f, sizePt);

        if (!string.IsNullOrWhiteSpace(familyName))
        {
            if (LoadedFamilies.TryGetValue(familyName, out var bundledFamily))
            {
                try
                {
                    var actualStyle = bundledFamily.IsStyleAvailable(style) ? style : FontStyle.Regular;
                    return new Font(bundledFamily, clampedSize, actualStyle, GraphicsUnit.Point);
                }
                catch { }
            }

            try
            {
                return new Font(familyName, clampedSize, style, GraphicsUnit.Point);
            }
            catch { }
        }

        return new Font("Segoe UI", clampedSize, style, GraphicsUnit.Point);
    }
}

public enum GStockButtonTone
{
    Sky,
    PrimaryBlue,
    ConfirmGreen,
    DangerRed
}

/// <summary>
/// Shared builder helpers so custom dialogs and buttons follow GStockSW4's native Delphi/TMS design philosophy.
/// </summary>
public static class GStockDialogTheme
{
    private const int WmNclButtonDown = 0xA1;
    private const int HtCaption = 0x2;

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    public static GradientLabel ApplyDialogChrome(Form form, string title, int clientWidth, int clientHeight)
    {
        form.AutoScaleMode = AutoScaleMode.None;
        form.FormBorderStyle = FormBorderStyle.None;
        form.BackColor = SystemColors.Control;
        form.ClientSize = new Size(clientWidth, clientHeight);
        form.StartPosition = FormStartPosition.CenterParent;
        form.MaximizeBox = false;
        form.MinimizeBox = false;
        form.KeyPreview = true;
        form.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Regular);
        form.Text = title;

        var ico = UiImageStore.GetAppIcon();
        if (ico != null) form.Icon = ico;

        var header = new GradientLabel
        {
            Name = "lblDialogHeader",
            Dock = DockStyle.Top,
            Height = 35,
            Text = title,
            ColorFrom = Color.FromArgb(79, 144, 194),
            ColorTo = Color.FromArgb(21, 98, 163),
            ForeColor = Color.White,
            GradientStyle = GradientLabelStyle.FullVertical,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = UiFontStore.GetFont("Century Gothic", 9.8f, FontStyle.Bold),
            Cursor = Cursors.SizeAll
        };
        header.MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Left && form.IsHandleCreated)
            {
                ReleaseCapture();
                SendMessage(form.Handle, WmNclButtonDown, HtCaption, 0);
            }
        };

        var btnCloseX = new GlowButton
        {
            Name = "btnDialogCloseX",
            Location = new Point(clientWidth - 29, 5),
            Size = new Size(24, 24),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Text = "",
            NormalImage = UiImageStore.Get("img_4db5b2bf06d9.png"),
            HotImage = UiImageStore.Get("img_4db5b2bf06d9.png"),
            DownImage = UiImageStore.Get("img_4db5b2bf06d9.png"),
            ImageOnlyMode = true,
            ShowBorder = false,
            BackColor = Color.FromArgb(21, 98, 163),
            Cursor = Cursors.Hand
        };
        btnCloseX.Click += (_, _) => { form.DialogResult = DialogResult.Cancel; form.Close(); };

        form.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(79, 144, 194), 1f);
            e.Graphics.DrawRectangle(pen, 0, 0, form.ClientSize.Width - 1, form.ClientSize.Height - 1);
        };
        form.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                form.DialogResult = DialogResult.Cancel;
                form.Close();
            }
        };

        form.Controls.Add(btnCloseX);
        form.Controls.Add(header);
        btnCloseX.BringToFront();
        return header;
    }

    public static GradientLabel CreateSectionHeader(string title, int x, int y, int width, int height = 24) => new()
    {
        Text = title,
        Location = new Point(x, y),
        Size = new Size(width, height),
        Font = UiFontStore.GetFont("Century Gothic", 9.5f, FontStyle.Bold),
        ColorFrom = Color.FromArgb(96, 175, 207),
        ColorTo = Color.FromArgb(53, 144, 194),
        ForeColor = Color.FromArgb(21, 98, 163),
        TextAlign = ContentAlignment.MiddleCenter,
        GradientStyle = GradientLabelStyle.CenterLine,
        IsTransparentBackground = true
    };

    public static GradientLabel CreateFieldLabel(string text, int x, int y, int width, int height = 24, ContentAlignment align = ContentAlignment.MiddleCenter) => new()
    {
        Text = text,
        Location = new Point(x, y),
        Size = new Size(width, height),
        Font = UiFontStore.GetFont("Century Gothic", 8.8f, FontStyle.Bold),
        ColorFrom = Color.FromArgb(96, 175, 207),
        ColorTo = Color.FromArgb(53, 144, 194),
        ForeColor = SystemColors.WindowText,
        TextAlign = align,
        GradientStyle = GradientLabelStyle.BottomLine,
        IsTransparentBackground = true
    };

    public static LookupTextBox CreateTextBox(string name, int x, int y, int width, int height = 26, bool readOnly = false, bool password = false) => new()
    {
        Name = name,
        Location = new Point(x, y),
        Size = new Size(width, height),
        BorderColor = Color.FromArgb(69, 170, 242),
        BackColor = Color.White,
        ForeColor = SystemColors.WindowText,
        ReadOnly = readOnly,
        UseSystemPasswordChar = password,
        Font = UiFontStore.GetFont("Arial", 9.5f, FontStyle.Bold)
    };

    public static (Panel Container, TextBox Box) CreateMultilineBox(string name, int x, int y, int width, int height, bool readOnly = false, Font? font = null)
    {
        var border = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(width, height),
            BackColor = Color.FromArgb(69, 170, 242),
            Padding = new Padding(1)
        };
        var box = new TextBox
        {
            Name = name,
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = readOnly,
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            ForeColor = SystemColors.WindowText,
            ScrollBars = ScrollBars.Vertical,
            Font = font ?? UiFontStore.GetFont("Consolas", 9.5f)
        };
        border.Controls.Add(box);
        return (border, box);
    }

    public static GlowButton CreateButton(string text, int x, int y, int width, int height, GStockButtonTone tone = GStockButtonTone.Sky, string? imageName = null, string? name = null)
    {
        var btn = new GlowButton
        {
            Location = new Point(x, y),
            Size = new Size(width, height),
            Text = text,
            Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold),
            BackColor = SystemColors.Control,
            Cursor = Cursors.Hand
        };
        if (!string.IsNullOrWhiteSpace(name))
            btn.Name = name;

        if (!string.IsNullOrWhiteSpace(imageName))
        {
            var img = UiImageStore.Get(imageName);
            btn.NormalImage = img;
            btn.HotImage = img;
            btn.DownImage = img;
            btn.GlyphLayout = ButtonGlyphLayout.Left;
        }

        switch (tone)
        {
            case GStockButtonTone.PrimaryBlue:
                btn.BackColorFrom = Color.FromArgb(79, 144, 194);
                btn.BackColorTo = Color.FromArgb(21, 98, 163);
                btn.HotColor = Color.FromArgb(45, 152, 218);
                btn.DownColor = Color.FromArgb(21, 98, 163);
                btn.BorderColor = Color.FromArgb(69, 170, 242);
                btn.ForeColor = Color.White;
                btn.HotForeColor = Color.White;
                break;
            case GStockButtonTone.ConfirmGreen:
                btn.BackColorFrom = Color.FromArgb(66, 184, 114);
                btn.BackColorTo = Color.FromArgb(34, 148, 82);
                btn.HotColor = Color.FromArgb(46, 204, 113);
                btn.DownColor = Color.FromArgb(28, 128, 70);
                btn.BorderColor = Color.FromArgb(34, 148, 82);
                btn.ForeColor = Color.White;
                btn.HotForeColor = Color.White;
                break;
            case GStockButtonTone.DangerRed:
                btn.BackColorFrom = Color.FromArgb(255, 124, 124);
                btn.BackColorTo = Color.FromArgb(255, 104, 104);
                btn.HotColor = Color.FromArgb(231, 76, 60);
                btn.DownColor = Color.FromArgb(192, 57, 43);
                btn.BorderColor = Color.FromArgb(190, 217, 238);
                btn.ForeColor = Color.White;
                btn.HotForeColor = Color.White;
                break;
            default:
                btn.BackColorFrom = Color.FromArgb(190, 217, 238);
                btn.BackColorTo = Color.FromArgb(160, 208, 238);
                btn.HotColor = Color.FromArgb(45, 152, 218);
                btn.DownColor = Color.FromArgb(69, 170, 242);
                btn.BorderColor = Color.FromArgb(190, 217, 238);
                btn.ForeColor = SystemColors.WindowText;
                btn.HotForeColor = Color.White;
                break;
        }
        return btn;
    }
}
