using System.Collections.Concurrent;
using System.Drawing;
using System.Drawing.Text;
using System.IO;

namespace GStockSW4.Controls;

/// <summary>
/// Thread-safe cached loader for extracted UI images stored under Assets/Images.
/// </summary>
public static class UiImageStore
{
    private static readonly ConcurrentDictionary<string, Image?> Cache = new(StringComparer.OrdinalIgnoreCase);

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
