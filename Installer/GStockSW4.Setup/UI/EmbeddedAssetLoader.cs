using System.Drawing;
using System.Reflection;

namespace GStockSW4.Setup.UI;

/// <summary>
/// Loads embedded branding visuals (gstock.ico, logo.png, footer.png, close_x.png) for installer windows.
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

    /// <summary>
    /// Crops transparent margins around the G-STOCK logo so it centers crisply in installer cards.
    /// </summary>
    public static Image? LoadTrimmedLogo()
    {
        if (LoadImage("GStockSW4.Setup.logo.png") is not Bitmap bmp)
            return null;

        try
        {
            int minX = bmp.Width, minY = bmp.Height, maxX = -1, maxY = -1;
            for (int y = 0; y < bmp.Height; y++)
            {
                for (int x = 0; x < bmp.Width; x++)
                {
                    var px = bmp.GetPixel(x, y);
                    if (px.A > 15 && !(px.R > 245 && px.G > 245 && px.B > 245))
                    {
                        if (x < minX) minX = x;
                        if (y < minY) minY = y;
                        if (x > maxX) maxX = x;
                        if (y > maxY) maxY = y;
                    }
                }
            }
            if (maxX <= minX || maxY <= minY) return bmp;

            var cropRect = Rectangle.FromLTRB(minX, minY, maxX + 1, maxY + 1);
            var cropped = bmp.Clone(cropRect, bmp.PixelFormat);
            bmp.Dispose();
            return cropped;
        }
        catch
        {
            return bmp;
        }
    }
}
