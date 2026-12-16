#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class TruckListForm
{
    private System.ComponentModel.IContainer? components = null;

    private GlowButton AdvGlowButton1 = null!;
    private LookupTextBox Edit1 = null!;
    private GlowButton AdvMetroButton1 = null!;
    private StyledDataGridView dbgrd1 = null!;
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
        this.ClientSize = new Size(494, 651);
        AdvGlowButton1 = new GlowButton();
        AdvGlowButton1.Name = "AdvGlowButton1";
        AdvGlowButton1.Location = new Point(3, 599);
        AdvGlowButton1.Size = new Size(489, 50);
        AdvGlowButton1.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        AdvGlowButton1.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        AdvGlowButton1.Text = "Selectioner";
        AdvGlowButton1.ForeColor = SystemColors.WindowText;
        AdvGlowButton1.NormalImage = UiImageStore.Get("img_556046610292.png");
        AdvGlowButton1.GlyphLayout = ButtonGlyphLayout.Left;
        AdvGlowButton1.BackColorFrom = Color.FromArgb(190, 217, 238);
        AdvGlowButton1.BackColorTo = Color.FromArgb(160, 208, 238);
        AdvGlowButton1.HotColor = Color.FromArgb(45, 152, 218);
        AdvGlowButton1.DownColor = Color.FromArgb(69, 170, 242);
        AdvGlowButton1.BorderColor = Color.FromArgb(190, 217, 238);
        AdvGlowButton1.HotForeColor = Color.White;
        this.Controls.Add(AdvGlowButton1);
        Edit1 = new LookupTextBox();
        Edit1.Name = "Edit1";
        Edit1.Location = new Point(2, 37);
        Edit1.Size = new Size(490, 26);
        Edit1.Anchor = AnchorStyles.Left;
        Edit1.Font = UiFontStore.GetFont("Century Gothic", 9.8f, FontStyle.Bold);
        Edit1.Text = "";
        Edit1.PlaceholderText = "RAISON";
        Edit1.BorderColor = Color.FromArgb(21, 98, 163);
        Edit1.BackColor = SystemColors.Control;
        Edit1.ForeColor = SystemColors.WindowText;
        Edit1.CharacterCasing = CharacterCasing.Upper;
        Edit1.TextAlign = HorizontalAlignment.Center;
        this.Controls.Add(Edit1);
        AdvMetroButton1 = new GlowButton();
        AdvMetroButton1.Name = "AdvMetroButton1";
        AdvMetroButton1.Location = new Point(465, 2);
        AdvMetroButton1.Size = new Size(26, 26);
        AdvMetroButton1.Text = "";
        AdvMetroButton1.ForeColor = SystemColors.WindowText;
        AdvMetroButton1.NormalImage = UiImageStore.Get("img_4db5b2bf06d9.png");
        AdvMetroButton1.GlyphLayout = ButtonGlyphLayout.Left;
        this.Controls.Add(AdvMetroButton1);
        dbgrd1 = new StyledDataGridView();
        dbgrd1.Name = "dbgrd1";
        dbgrd1.Location = new Point(0, 64);
        dbgrd1.Size = new Size(493, 534);
        dbgrd1.Font = UiFontStore.GetFont("Calibri", 12.0f, FontStyle.Regular);
        dbgrd1.AddColumn("", "Raison", "driver", 489, DataGridViewContentAlignment.MiddleCenter);
        this.Controls.Add(dbgrd1);
        GradientLabel224 = new GradientLabel();
        GradientLabel224.Name = "GradientLabel224";
        GradientLabel224.Location = new Point(0, 0);
        GradientLabel224.Size = new Size(494, 35);
        GradientLabel224.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        GradientLabel224.Font = UiFontStore.GetFont("Century Gothic", 11.2f, FontStyle.Bold);
        GradientLabel224.Text = "Selection du Camion";
        GradientLabel224.ColorFrom = Color.FromArgb(79, 144, 194);
        GradientLabel224.ColorTo = Color.FromArgb(21, 98, 163);
        GradientLabel224.ForeColor = Color.White;
        GradientLabel224.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel224.GradientStyle = GradientLabelStyle.FullVertical;
        this.Controls.Add(GradientLabel224);
        this.Text = "Liste des camion";
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "TruckListForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
