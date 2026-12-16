using System.Windows.Forms;

namespace GStockSW4.Views.Dialogs;

public partial class SplashScreenForm : Form
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 25 };

    public SplashScreenForm()
    {
        InitializeComponent();
        KeyPreview = true;
        ProgressBar1.Minimum = 0;
        ProgressBar1.Maximum = 100;
        AdvSmoothProgressBar1.Minimum = 0;
        AdvSmoothProgressBar1.Maximum = 100;

        Load += (_, _) =>
        {
            _timer.Tick += (_, _) =>
            {
                var next = Math.Min(100, ProgressBar1.Value + 4);
                ProgressBar1.Value = next;
                AdvSmoothProgressBar1.Value = next;
                if (next >= 100)
                {
                    _timer.Stop();
                    DialogResult = DialogResult.OK;
                    Close();
                }
            };
            _timer.Start();
        };

        FormClosed += (_, _) => _timer.Dispose();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }
}
