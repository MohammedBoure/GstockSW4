#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class ReturnViewForm
{
    private System.ComponentModel.IContainer? components = null;

    private StyledDataGridView DBGrid1 = null!;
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
        this.ClientSize = new Size(975, 493);
        DBGrid1 = new StyledDataGridView();
        DBGrid1.Name = "DBGrid1";
        DBGrid1.Location = new Point(8, 91);
        DBGrid1.Size = new Size(737, 262);
        DBGrid1.Font = UiFontStore.GetFont("Calibri", 12.0f, FontStyle.Regular);
        DBGrid1.AddColumn("", "No. Bon", "nmr_fc", 100, DataGridViewContentAlignment.MiddleCenter);
        DBGrid1.AddColumn("", "Chauffeur", "driver", 194, DataGridViewContentAlignment.MiddleCenter);
        DBGrid1.AddColumn("", "Vendeur", "seller", 194, DataGridViewContentAlignment.MiddleCenter);
        DBGrid1.AddColumn("", "Date", "date_fc", 120, DataGridViewContentAlignment.MiddleCenter);
        DBGrid1.AddColumn("", "Heure", "tim", 120, DataGridViewContentAlignment.MiddleCenter);
        this.Controls.Add(DBGrid1);
        GradientLabel224 = new GradientLabel();
        GradientLabel224.Name = "GradientLabel224";
        GradientLabel224.Location = new Point(0, 0);
        GradientLabel224.Size = new Size(743, 35);
        GradientLabel224.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        GradientLabel224.Font = UiFontStore.GetFont("Century Gothic", 12.0f, FontStyle.Bold);
        GradientLabel224.Text = "Retour";
        GradientLabel224.ColorFrom = Color.FromArgb(79, 144, 194);
        GradientLabel224.ColorTo = Color.FromArgb(21, 98, 163);
        GradientLabel224.ForeColor = Color.White;
        GradientLabel224.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel224.GradientStyle = GradientLabelStyle.FullVertical;
        this.Controls.Add(GradientLabel224);
        this.Text = "Form49";
        this.FormBorderStyle = FormBorderStyle.None;
        this.Name = "ReturnViewForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
