#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class FloatingOverlayForm
{
    private System.ComponentModel.IContainer? components = null;

    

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
        this.BackColor = Color.FromArgb(231, 239, 245);
        this.ClientSize = new Size(905, 340);
        
        this.Text = "Form57";
        this.FormBorderStyle = FormBorderStyle.None;
        this.Name = "FloatingOverlayForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
