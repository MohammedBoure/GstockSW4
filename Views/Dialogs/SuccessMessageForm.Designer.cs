#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Dialogs;

partial class SuccessMessageForm
{
    private System.ComponentModel.IContainer? components = null;

    private GlowButton AdvGlowButton81 = null!;
    private PictureBox Image19 = null!;
    private GradientLabel GradientLabel1 = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();
        this.AutoScaleMode = AutoScaleMode.None;
        this.BackColor = SystemColors.Control;
        this.ClientSize = new Size(434, 156);
        AdvGlowButton81 = new GlowButton();
        AdvGlowButton81.Name = "AdvGlowButton81";
        AdvGlowButton81.Location = new Point(158, 103);
        AdvGlowButton81.Size = new Size(130, 40);
        AdvGlowButton81.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        AdvGlowButton81.Text = "Ok";
        AdvGlowButton81.ForeColor = Color.Black;
        AdvGlowButton81.NormalImage = UiImageStore.Get("img_a2c837be9fe3.png");
        AdvGlowButton81.HotImage = UiImageStore.Get("img_f2cf98afaa31.png");
        AdvGlowButton81.DownImage = UiImageStore.Get("img_f2cf98afaa31.png");
        AdvGlowButton81.DisabledImage = UiImageStore.Get("img_a2c837be9fe3.png");
        AdvGlowButton81.GlyphLayout = ButtonGlyphLayout.Left;
        AdvGlowButton81.BackColorFrom = Color.FromArgb(190, 217, 238);
        AdvGlowButton81.BackColorTo = Color.FromArgb(160, 208, 238);
        AdvGlowButton81.HotColor = Color.FromArgb(45, 152, 218);
        AdvGlowButton81.DownColor = Color.FromArgb(69, 170, 242);
        AdvGlowButton81.BorderColor = Color.FromArgb(190, 217, 238);
        AdvGlowButton81.HotForeColor = Color.White;
        this.Controls.Add(AdvGlowButton81);
        Image19 = new PictureBox();
        Image19.Name = "Image19";
        Image19.Location = new Point(24, 25);
        Image19.Size = new Size(55, 55);
        Image19.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Image19.Enabled = false;
        Image19.Image = UiImageStore.Get("img_796777c44ac1.png");
        Image19.SizeMode = PictureBoxSizeMode.Zoom;
        Image19.BackColor = Color.Transparent;
        this.Controls.Add(Image19);
        GradientLabel1 = new GradientLabel();
        GradientLabel1.Name = "GradientLabel1";
        GradientLabel1.Location = new Point(120, 48);
        GradientLabel1.Size = new Size(281, 32);
        GradientLabel1.Font = UiFontStore.GetFont("Arial", 9.8f, FontStyle.Bold);
        GradientLabel1.Text = "L'opération a été effectuée avec succès...";
        GradientLabel1.ColorFrom = Color.FromArgb(21, 98, 163);
        GradientLabel1.ColorTo = Color.FromArgb(21, 98, 163);
        GradientLabel1.ForeColor = Color.FromArgb(21, 98, 163);
        GradientLabel1.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel1.GradientStyle = GradientLabelStyle.FullVertical;
        GradientLabel1.IsTransparentBackground = true;
        this.Controls.Add(GradientLabel1);
        this.Text = "Infos - GStock";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "SuccessMessageForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
