#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class PriceModeSelectorForm
{
    private System.ComponentModel.IContainer? components = null;

    private GlowButton AdvMetroButton1 = null!;
    private GlowButton AdvGlowButton1 = null!;
    private GlowButton AdvGlowButton27 = null!;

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
        this.ClientSize = new Size(403, 255);
        AdvMetroButton1 = new GlowButton();
        AdvMetroButton1.Name = "AdvMetroButton1";
        AdvMetroButton1.Location = new Point(377, 0);
        AdvMetroButton1.Size = new Size(26, 26);
        AdvMetroButton1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        AdvMetroButton1.Text = "";
        AdvMetroButton1.ForeColor = SystemColors.WindowText;
        AdvMetroButton1.NormalImage = UiImageStore.Get("img_4db5b2bf06d9.png");
        AdvMetroButton1.GlyphLayout = ButtonGlyphLayout.Left;
        this.Controls.Add(AdvMetroButton1);
        AdvGlowButton1 = new GlowButton();
        AdvGlowButton1.Name = "AdvGlowButton1";
        AdvGlowButton1.Location = new Point(67, 151);
        AdvGlowButton1.Size = new Size(270, 80);
        AdvGlowButton1.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        AdvGlowButton1.Text = "Avec le prix de Détaille";
        AdvGlowButton1.ForeColor = SystemColors.WindowText;
        AdvGlowButton1.NormalImage = UiImageStore.Get("img_3897e497dbd6.png");
        AdvGlowButton1.DownImage = UiImageStore.Get("img_3897e497dbd6.png");
        AdvGlowButton1.GlyphLayout = ButtonGlyphLayout.Left;
        AdvGlowButton1.BackColorFrom = Color.FromArgb(190, 217, 238);
        AdvGlowButton1.BackColorTo = Color.FromArgb(160, 208, 238);
        AdvGlowButton1.HotColor = Color.FromArgb(45, 152, 218);
        AdvGlowButton1.DownColor = Color.FromArgb(69, 170, 242);
        AdvGlowButton1.BorderColor = Color.FromArgb(190, 217, 238);
        AdvGlowButton1.HotForeColor = Color.White;
        this.Controls.Add(AdvGlowButton1);
        AdvGlowButton27 = new GlowButton();
        AdvGlowButton27.Name = "AdvGlowButton27";
        AdvGlowButton27.Location = new Point(67, 39);
        AdvGlowButton27.Size = new Size(270, 80);
        AdvGlowButton27.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        AdvGlowButton27.Text = "Avec le prix de Gros";
        AdvGlowButton27.ForeColor = SystemColors.WindowText;
        AdvGlowButton27.NormalImage = UiImageStore.Get("img_3897e497dbd6.png");
        AdvGlowButton27.DownImage = UiImageStore.Get("img_3897e497dbd6.png");
        AdvGlowButton27.GlyphLayout = ButtonGlyphLayout.Left;
        AdvGlowButton27.BackColorFrom = Color.FromArgb(190, 217, 238);
        AdvGlowButton27.BackColorTo = Color.FromArgb(160, 208, 238);
        AdvGlowButton27.HotColor = Color.FromArgb(45, 152, 218);
        AdvGlowButton27.DownColor = Color.FromArgb(69, 170, 242);
        AdvGlowButton27.BorderColor = Color.FromArgb(190, 217, 238);
        AdvGlowButton27.HotForeColor = Color.White;
        this.Controls.Add(AdvGlowButton27);
        this.Text = "Form21";
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "PriceModeSelectorForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
