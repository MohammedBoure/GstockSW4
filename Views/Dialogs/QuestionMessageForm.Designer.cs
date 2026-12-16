#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Dialogs;

partial class QuestionMessageForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel Panel1 = null!;
    private GlowButton BTNNON = null!;
    private GlowButton BTNOUI = null!;
    private GlowButton btn1 = null!;
    private GradientLabel TEXTCAP = null!;
    private PictureBox delt = null!;
    private PictureBox anul = null!;
    private PictureBox erro = null!;
    private PictureBox ques = null!;
    private PictureBox remv = null!;
    private PictureBox Image1 = null!;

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
        this.ClientSize = new Size(434, 163);
        Panel1 = new Panel();
        Panel1.Name = "Panel1";
        Panel1.Location = new Point(107, 103);
        Panel1.Size = new Size(233, 52);
        Panel1.Anchor = AnchorStyles.Top;
        BTNNON = new GlowButton();
        BTNNON.Name = "BTNNON";
        BTNNON.Location = new Point(119, 6);
        BTNNON.Size = new Size(110, 40);
        BTNNON.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        BTNNON.Text = "Non";
        BTNNON.ForeColor = Color.White;
        BTNNON.NormalImage = UiImageStore.Get("img_90f82b7af216.png");
        BTNNON.HotImage = UiImageStore.Get("img_90f82b7af216.png");
        BTNNON.DownImage = UiImageStore.Get("img_90f82b7af216.png");
        BTNNON.GlyphLayout = ButtonGlyphLayout.Left;
        BTNNON.BackColorFrom = Color.FromArgb(250, 177, 160);
        BTNNON.BackColorTo = Color.FromArgb(255, 118, 117);
        BTNNON.HotColor = Color.FromArgb(45, 152, 218);
        BTNNON.DownColor = Color.FromArgb(69, 170, 242);
        BTNNON.BorderColor = Color.FromArgb(190, 217, 238);
        BTNNON.HotForeColor = Color.White;
        Panel1.Controls.Add(BTNNON);
        BTNOUI = new GlowButton();
        BTNOUI.Name = "BTNOUI";
        BTNOUI.Location = new Point(6, 6);
        BTNOUI.Size = new Size(110, 40);
        BTNOUI.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        BTNOUI.Text = "Oui";
        BTNOUI.ForeColor = Color.White;
        BTNOUI.NormalImage = UiImageStore.Get("img_f2cf98afaa31.png");
        BTNOUI.HotImage = UiImageStore.Get("img_f2cf98afaa31.png");
        BTNOUI.DownImage = UiImageStore.Get("img_f2cf98afaa31.png");
        BTNOUI.GlyphLayout = ButtonGlyphLayout.Left;
        BTNOUI.BackColorFrom = Color.FromArgb(85, 239, 196);
        BTNOUI.BackColorTo = Color.FromArgb(0, 184, 148);
        BTNOUI.HotColor = Color.FromArgb(45, 152, 218);
        BTNOUI.DownColor = Color.FromArgb(69, 170, 242);
        BTNOUI.BorderColor = Color.FromArgb(190, 217, 238);
        BTNOUI.HotForeColor = Color.White;
        Panel1.Controls.Add(BTNOUI);
        btn1 = new GlowButton();
        btn1.Name = "btn1";
        btn1.Location = new Point(56, 24);
        btn1.Size = new Size(15, 17);
        btn1.Visible = false;
        btn1.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        btn1.Text = "Oui";
        btn1.ForeColor = Color.White;
        btn1.NormalImage = UiImageStore.Get("img_f2cf98afaa31.png");
        btn1.HotImage = UiImageStore.Get("img_f2cf98afaa31.png");
        btn1.DownImage = UiImageStore.Get("img_f2cf98afaa31.png");
        btn1.GlyphLayout = ButtonGlyphLayout.Left;
        btn1.BackColorFrom = Color.FromArgb(85, 239, 196);
        btn1.BackColorTo = Color.FromArgb(0, 184, 148);
        btn1.HotColor = Color.FromArgb(45, 152, 218);
        btn1.DownColor = Color.FromArgb(69, 170, 242);
        btn1.BorderColor = Color.FromArgb(190, 217, 238);
        btn1.HotForeColor = Color.White;
        Panel1.Controls.Add(btn1);
        this.Controls.Add(Panel1);
        TEXTCAP = new GradientLabel();
        TEXTCAP.Name = "TEXTCAP";
        TEXTCAP.Location = new Point(97, 40);
        TEXTCAP.Size = new Size(292, 16);
        TEXTCAP.Font = UiFontStore.GetFont("Arial", 9.8f, FontStyle.Bold);
        TEXTCAP.Text = "Êtes-vous sûr de vouloir modifier le produit?   ";
        TEXTCAP.ColorFrom = Color.FromArgb(21, 98, 163);
        TEXTCAP.ColorTo = Color.FromArgb(21, 98, 163);
        TEXTCAP.ForeColor = Color.FromArgb(21, 98, 163);
        TEXTCAP.TextAlign = ContentAlignment.MiddleCenter;
        TEXTCAP.GradientStyle = GradientLabelStyle.FullVertical;
        TEXTCAP.IsTransparentBackground = true;
        this.Controls.Add(TEXTCAP);
        delt = new PictureBox();
        delt.Name = "delt";
        delt.Location = new Point(25, 25);
        delt.Size = new Size(55, 55);
        delt.Visible = false;
        delt.Enabled = false;
        delt.Image = UiImageStore.Get("img_9c4ce4ab5655.png");
        delt.SizeMode = PictureBoxSizeMode.Zoom;
        delt.BackColor = Color.Transparent;
        this.Controls.Add(delt);
        anul = new PictureBox();
        anul.Name = "anul";
        anul.Location = new Point(25, 25);
        anul.Size = new Size(55, 55);
        anul.Enabled = false;
        anul.Image = UiImageStore.Get("img_5df66b5451e8.png");
        anul.SizeMode = PictureBoxSizeMode.Zoom;
        anul.BackColor = Color.Transparent;
        this.Controls.Add(anul);
        erro = new PictureBox();
        erro.Name = "erro";
        erro.Location = new Point(25, 25);
        erro.Size = new Size(55, 55);
        erro.Enabled = false;
        erro.Image = UiImageStore.Get("img_263e6711756a.png");
        erro.SizeMode = PictureBoxSizeMode.Zoom;
        erro.BackColor = Color.Transparent;
        this.Controls.Add(erro);
        ques = new PictureBox();
        ques.Name = "ques";
        ques.Location = new Point(25, 25);
        ques.Size = new Size(55, 55);
        ques.Enabled = false;
        ques.Image = UiImageStore.Get("img_8be6337416d0.png");
        ques.SizeMode = PictureBoxSizeMode.Zoom;
        ques.BackColor = Color.Transparent;
        this.Controls.Add(ques);
        remv = new PictureBox();
        remv.Name = "remv";
        remv.Location = new Point(25, 25);
        remv.Size = new Size(55, 55);
        remv.Enabled = false;
        remv.Image = UiImageStore.Get("img_31eaf72ad2a1.png");
        remv.SizeMode = PictureBoxSizeMode.Zoom;
        remv.BackColor = Color.Transparent;
        this.Controls.Add(remv);
        Image1 = new PictureBox();
        Image1.Name = "Image1";
        Image1.Location = new Point(0, 0);
        Image1.Size = new Size(433, 161);
        Image1.Enabled = false;
        Image1.SizeMode = PictureBoxSizeMode.Zoom;
        Image1.BackColor = Color.Transparent;
        this.Controls.Add(Image1);
        this.Text = "QUESMS";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "QuestionMessageForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
