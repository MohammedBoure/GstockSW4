using System.Drawing;
using System.Reflection;

namespace GStockSW4.Setup.UI;

/// <summary>
/// Loads embedded branding visuals (gstock.ico, logo.png, footer.png) once for installer windows.
/// </summary>
public static class EmbeddedAssetLoader
{
    public static Icon? LoadAppIcon()
    {
        try
        {
            using var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("GStockSW4.Setup.gstock.ico");
            return s != null ? new Icon(s) : null;
        }
        catch
        {
            return null;
        }
    }

    public static Image? LoadImage(string resourceName)
    {
        try
        {
            using var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
            if (s == null) return null;
            using var temp = Image.FromStream(s);
            return new Bitmap(temp);
        }
        catch
        {
            return null;
        }
    }
}
