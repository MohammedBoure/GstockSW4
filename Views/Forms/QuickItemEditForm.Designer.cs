#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class QuickItemEditForm
{
    private System.ComponentModel.IContainer? components = null;

    private GlowButton pf = null!;
    private ToggleSwitchControl TS4 = null!;
    private ToggleSwitchControl TS3 = null!;
    private ToggleSwitchControl TS2 = null!;
    private ToggleSwitchControl TS1 = null!;
    private LookupComboBox LUCombo3 = null!;
    private LookupComboBox LUCombo2 = null!;
    private LookupComboBox LUCombo1 = null!;
    private LookupComboBox ComboBox3 = null!;
    private GradientLabel GradientLabel6 = null!;
    private GradientLabel GradientLabel224 = null!;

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
        this.ClientSize = new Size(640, 297);
        pf = new GlowButton();
        pf.Name = "pf";
        pf.Location = new Point(64, 239);
        pf.Size = new Size(429, 50);
        pf.Anchor = AnchorStyles.Left;
        pf.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        pf.Text = "Appliquer";
        pf.ForeColor = SystemColors.WindowText;
        pf.NormalImage = UiImageStore.Get("img_82a491c776bf.png");
        pf.HotImage = UiImageStore.Get("img_bcf7e76ab8c6.png");
        pf.DownImage = UiImageStore.Get("img_bcf7e76ab8c6.png");
        pf.GlyphLayout = ButtonGlyphLayout.Left;
        pf.BackColorFrom = Color.FromArgb(190, 217, 238);
        pf.BackColorTo = Color.FromArgb(160, 208, 238);
        pf.HotColor = Color.FromArgb(45, 152, 218);
        pf.DownColor = Color.FromArgb(69, 170, 242);
        pf.BorderColor = Color.FromArgb(190, 217, 238);
        pf.HotForeColor = Color.White;
        this.Controls.Add(pf);
        TS4 = new ToggleSwitchControl();
        TS4.Name = "TS4";
        TS4.Location = new Point(244, 148);
        TS4.Size = new Size(19, 19);
        TS4.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        this.Controls.Add(TS4);
        TS3 = new ToggleSwitchControl();
        TS3.Name = "TS3";
        TS3.Location = new Point(547, 149);
        TS3.Size = new Size(19, 19);
        TS3.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        this.Controls.Add(TS3);
        TS2 = new ToggleSwitchControl();
        TS2.Name = "TS2";
        TS2.Location = new Point(547, 97);
        TS2.Size = new Size(19, 19);
        TS2.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        this.Controls.Add(TS2);
        TS1 = new ToggleSwitchControl();
        TS1.Name = "TS1";
        TS1.Location = new Point(245, 96);
        TS1.Size = new Size(19, 19);
        TS1.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        this.Controls.Add(TS1);
        LUCombo3 = new LookupComboBox();
        LUCombo3.Name = "LUCombo3";
        LUCombo3.Location = new Point(48, 148);
        LUCombo3.Size = new Size(190, 24);
        LUCombo3.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        LUCombo3.BackColor = SystemColors.Control;
        LUCombo3.ForeColor = SystemColors.WindowText;
        this.Controls.Add(LUCombo3);
        LUCombo2 = new LookupComboBox();
        LUCombo2.Name = "LUCombo2";
        LUCombo2.Location = new Point(351, 148);
        LUCombo2.Size = new Size(190, 24);
        LUCombo2.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        LUCombo2.BackColor = SystemColors.Control;
        LUCombo2.ForeColor = SystemColors.WindowText;
        this.Controls.Add(LUCombo2);
        LUCombo1 = new LookupComboBox();
        LUCombo1.Name = "LUCombo1";
        LUCombo1.Location = new Point(351, 96);
        LUCombo1.Size = new Size(190, 24);
        LUCombo1.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        LUCombo1.BackColor = SystemColors.Control;
        LUCombo1.ForeColor = SystemColors.WindowText;
        this.Controls.Add(LUCombo1);
        ComboBox3 = new LookupComboBox();
        ComboBox3.Name = "ComboBox3";
        ComboBox3.Location = new Point(49, 96);
        ComboBox3.Size = new Size(190, 24);
        ComboBox3.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        ComboBox3.BackColor = SystemColors.Control;
        ComboBox3.ForeColor = SystemColors.WindowText;
        this.Controls.Add(ComboBox3);
        GradientLabel6 = new GradientLabel();
        GradientLabel6.Name = "GradientLabel6";
        GradientLabel6.Location = new Point(0, 15);
        GradientLabel6.Size = new Size(640, 30);
        GradientLabel6.Font = UiFontStore.GetFont("Arial", 15.8f, FontStyle.Bold);
        GradientLabel6.Text = "    Modification    ";
        GradientLabel6.ColorFrom = Color.FromArgb(21, 98, 163);
        GradientLabel6.ColorTo = Color.FromArgb(21, 98, 163);
        GradientLabel6.ForeColor = Color.FromArgb(21, 98, 163);
        GradientLabel6.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel6.GradientStyle = GradientLabelStyle.CenterLine;
        GradientLabel6.IsTransparentBackground = true;
        this.Controls.Add(GradientLabel6);
        GradientLabel224 = new GradientLabel();
        GradientLabel224.Name = "GradientLabel224";
        GradientLabel224.Location = new Point(0, 0);
        GradientLabel224.Size = new Size(640, 15);
        GradientLabel224.Dock = DockStyle.Top;
        GradientLabel224.Font = UiFontStore.GetFont("Century Gothic", 11.2f, FontStyle.Bold);
        GradientLabel224.Text = "";
        GradientLabel224.ColorFrom = Color.FromArgb(79, 144, 194);
        GradientLabel224.ColorTo = Color.FromArgb(21, 98, 163);
        GradientLabel224.ForeColor = Color.White;
        GradientLabel224.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel224.GradientStyle = GradientLabelStyle.FullVertical;
        this.Controls.Add(GradientLabel224);
        this.Text = "QuickItemEditForm";
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "QuickItemEditForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
