using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

public partial class UserPermissionsForm : Form
{
    public UserPermissionsForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        var toggleButtons = new[]
        {
            AdvMetroButton1, AdvMetroButton2, AdvMetroButton3, AdvMetroButton4,
            AdvMetroButton5, AdvMetroButton6, AdvMetroButton7, AdvMetroButton8,
            AdvMetroButton9, AdvMetroButton10, AdvMetroButton11, AdvMetroButton12
        };

        foreach (var btn in toggleButtons)
        {
            btn.Size = new Size(Math.Max(btn.Width, 56), Math.Max(btn.Height, 26));
            btn.Font = UiFontStore.GetFont("Segoe UI", 8.5f, FontStyle.Bold);
            btn.Tag = true;
            ApplyStateVisual(btn, true);
            btn.Click += (_, _) =>
            {
                var next = !(btn.Tag as bool? ?? true);
                btn.Tag = next;
                ApplyStateVisual(btn, next);
            };
        }

        AdvMetroButton13.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private static void ApplyStateVisual(GlowButton btn, bool enabled)
    {
        btn.Text = enabled ? "ON" : "OFF";
        btn.BackColorFrom = enabled ? Color.FromArgb(46, 204, 113) : Color.FromArgb(231, 76, 60);
        btn.BackColorTo = btn.BackColorFrom;
        btn.ForeColor = Color.White;
    }
}
