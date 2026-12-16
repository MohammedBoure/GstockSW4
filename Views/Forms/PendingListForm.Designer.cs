#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class PendingListForm
{
    private System.ComponentModel.IContainer? components = null;

    private GlowButton BitBtn3 = null!;
    private StyledDataGridView dbgrd1 = null!;
    private GlowButton AdvMetroButton22 = null!;
    private LookupTextBox Edit38 = null!;
    private GlowButton AdvShapeButton46 = null!;
    private LookupTextBox AdvLUEdit110 = null!;
    private GlowButton AdvMetroButton1 = null!;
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
        this.ClientSize = new Size(450, 497);
        BitBtn3 = new GlowButton();
        BitBtn3.Name = "BitBtn3";
        BitBtn3.Location = new Point(0, 447);
        BitBtn3.Size = new Size(450, 50);
        BitBtn3.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        BitBtn3.Text = "Selectionner";
        BitBtn3.ForeColor = SystemColors.WindowText;
        BitBtn3.NormalImage = UiImageStore.Get("img_a2c837be9fe3.png");
        BitBtn3.HotImage = UiImageStore.Get("img_f2cf98afaa31.png");
        BitBtn3.DownImage = UiImageStore.Get("img_f2cf98afaa31.png");
        BitBtn3.GlyphLayout = ButtonGlyphLayout.Left;
        BitBtn3.BackColorFrom = Color.FromArgb(190, 217, 238);
        BitBtn3.BackColorTo = Color.FromArgb(160, 208, 238);
        BitBtn3.HotColor = Color.FromArgb(45, 152, 218);
        BitBtn3.DownColor = Color.FromArgb(69, 170, 242);
        BitBtn3.BorderColor = Color.FromArgb(190, 217, 238);
        BitBtn3.HotForeColor = Color.White;
        this.Controls.Add(BitBtn3);
        dbgrd1 = new StyledDataGridView();
        dbgrd1.Name = "dbgrd1";
        dbgrd1.Location = new Point(0, 66);
        dbgrd1.Size = new Size(450, 382);
        dbgrd1.Font = UiFontStore.GetFont("Calibri", 12.0f, FontStyle.Regular);
        dbgrd1.AddColumn("", "", "", 100, DataGridViewContentAlignment.MiddleCenter);
        dbgrd1.AddColumn("", "Raison", "raison", 346, DataGridViewContentAlignment.MiddleCenter);
        this.Controls.Add(dbgrd1);
        AdvMetroButton22 = new GlowButton();
        AdvMetroButton22.Name = "AdvMetroButton22";
        AdvMetroButton22.Location = new Point(422, 38);
        AdvMetroButton22.Size = new Size(22, 22);
        AdvMetroButton22.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        AdvMetroButton22.Visible = false;
        AdvMetroButton22.Text = "";
        AdvMetroButton22.ForeColor = SystemColors.WindowText;
        AdvMetroButton22.NormalImage = UiImageStore.Get("img_4db5b2bf06d9.png");
        AdvMetroButton22.GlyphLayout = ButtonGlyphLayout.Left;
        this.Controls.Add(AdvMetroButton22);
        Edit38 = new LookupTextBox();
        Edit38.Name = "Edit38";
        Edit38.Location = new Point(39, 38);
        Edit38.Size = new Size(406, 26);
        Edit38.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        Edit38.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        Edit38.Text = "";
        Edit38.PlaceholderText = "RECHERCHE";
        Edit38.BorderColor = Color.FromArgb(21, 98, 163);
        Edit38.BackColor = SystemColors.Control;
        Edit38.ForeColor = SystemColors.WindowText;
        Edit38.CharacterCasing = CharacterCasing.Upper;
        this.Controls.Add(Edit38);
        AdvShapeButton46 = new GlowButton();
        AdvShapeButton46.Name = "AdvShapeButton46";
        AdvShapeButton46.Location = new Point(13, 38);
        AdvShapeButton46.Size = new Size(22, 22);
        AdvShapeButton46.Font = UiFontStore.GetFont("Montserrat Alternates Medium", 14.2f, FontStyle.Bold);
        AdvShapeButton46.Text = "";
        AdvShapeButton46.ForeColor = Color.Gray;
        AdvShapeButton46.NormalImage = UiImageStore.Get("img_e5d9cde473ed.png");
        AdvShapeButton46.HotImage = UiImageStore.Get("img_e5d9cde473ed.png");
        AdvShapeButton46.DownImage = UiImageStore.Get("img_e5d9cde473ed.png");
        AdvShapeButton46.DisabledImage = UiImageStore.Get("img_e5d9cde473ed.png");
        AdvShapeButton46.GlyphLayout = ButtonGlyphLayout.Left;
        AdvShapeButton46.ImageOnlyMode = true;
        AdvShapeButton46.ShowBorder = false;
        this.Controls.Add(AdvShapeButton46);
        AdvLUEdit110 = new LookupTextBox();
        AdvLUEdit110.Name = "AdvLUEdit110";
        AdvLUEdit110.Location = new Point(3, 38);
        AdvLUEdit110.Size = new Size(38, 26);
        AdvLUEdit110.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        AdvLUEdit110.Text = "";
        AdvLUEdit110.BorderColor = Color.FromArgb(21, 98, 163);
        AdvLUEdit110.BackColor = SystemColors.Control;
        AdvLUEdit110.ForeColor = Color.Black;
        AdvLUEdit110.TextAlign = HorizontalAlignment.Center;
        this.Controls.Add(AdvLUEdit110);
        AdvMetroButton1 = new GlowButton();
        AdvMetroButton1.Name = "AdvMetroButton1";
        AdvMetroButton1.Location = new Point(416, 1);
        AdvMetroButton1.Size = new Size(34, 33);
        AdvMetroButton1.Text = "";
        AdvMetroButton1.ForeColor = SystemColors.WindowText;
        AdvMetroButton1.NormalImage = UiImageStore.Get("img_4db5b2bf06d9.png");
        AdvMetroButton1.GlyphLayout = ButtonGlyphLayout.Left;
        this.Controls.Add(AdvMetroButton1);
        GradientLabel224 = new GradientLabel();
        GradientLabel224.Name = "GradientLabel224";
        GradientLabel224.Location = new Point(0, 0);
        GradientLabel224.Size = new Size(450, 35);
        GradientLabel224.Dock = DockStyle.Top;
        GradientLabel224.Font = UiFontStore.GetFont("Century Gothic", 11.2f, FontStyle.Bold);
        GradientLabel224.Text = "Liste en attente";
        GradientLabel224.ColorFrom = Color.FromArgb(79, 144, 194);
        GradientLabel224.ColorTo = Color.FromArgb(21, 98, 163);
        GradientLabel224.ForeColor = Color.White;
        GradientLabel224.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel224.GradientStyle = GradientLabelStyle.FullVertical;
        this.Controls.Add(GradientLabel224);
        this.Text = "Form51";
        this.FormBorderStyle = FormBorderStyle.None;
        this.Name = "PendingListForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
