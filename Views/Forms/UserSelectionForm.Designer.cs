#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class UserSelectionForm
{
    private System.ComponentModel.IContainer? components = null;

    private GlowButton BitBtn3 = null!;
    private StyledDataGridView DBGrid1 = null!;
    private GlowButton AdvMetroButton1 = null!;
    private GradientLabel GradientLabel2 = null!;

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
        this.ClientSize = new Size(537, 331);
        BitBtn3 = new GlowButton();
        BitBtn3.Name = "BitBtn3";
        BitBtn3.Location = new Point(0, 280);
        BitBtn3.Size = new Size(537, 50);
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
        DBGrid1 = new StyledDataGridView();
        DBGrid1.Name = "DBGrid1";
        DBGrid1.Location = new Point(0, 40);
        DBGrid1.Size = new Size(537, 238);
        DBGrid1.Font = UiFontStore.GetFont("Calibri", 12.0f, FontStyle.Regular);
        DBGrid1.AddColumn("", "Utilisateur", "nom", 383, DataGridViewContentAlignment.MiddleCenter);
        DBGrid1.AddColumn("", "Type", "Typ", 150, DataGridViewContentAlignment.MiddleCenter);
        this.Controls.Add(DBGrid1);
        AdvMetroButton1 = new GlowButton();
        AdvMetroButton1.Name = "AdvMetroButton1";
        AdvMetroButton1.Location = new Point(494, 2);
        AdvMetroButton1.Size = new Size(39, 34);
        AdvMetroButton1.Text = "";
        AdvMetroButton1.ForeColor = SystemColors.WindowText;
        AdvMetroButton1.NormalImage = UiImageStore.Get("img_4db5b2bf06d9.png");
        AdvMetroButton1.GlyphLayout = ButtonGlyphLayout.Left;
        this.Controls.Add(AdvMetroButton1);
        GradientLabel2 = new GradientLabel();
        GradientLabel2.Name = "GradientLabel2";
        GradientLabel2.Location = new Point(0, 0);
        GradientLabel2.Size = new Size(537, 40);
        GradientLabel2.Font = UiFontStore.GetFont("Century Gothic", 15.8f, FontStyle.Bold);
        GradientLabel2.Text = "Utilisateurs";
        GradientLabel2.ColorFrom = Color.FromArgb(79, 144, 194);
        GradientLabel2.ColorTo = Color.FromArgb(21, 98, 163);
        GradientLabel2.ForeColor = Color.White;
        GradientLabel2.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel2.GradientStyle = GradientLabelStyle.FullVertical;
        this.Controls.Add(GradientLabel2);
        this.Text = "Form14";
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "UserSelectionForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
