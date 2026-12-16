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
