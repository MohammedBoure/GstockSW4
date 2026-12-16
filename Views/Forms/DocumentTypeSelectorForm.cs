using System.Windows.Forms;

namespace GStockSW4.Views.Forms;

public partial class DocumentTypeSelectorForm : Form
{
    public string SelectedType { get; private set; } = "bon";

    public DocumentTypeSelectorForm()
    {
        InitializeComponent();
        KeyPreview = true;
        pf.Click += (_, _) => SelectType("Facture");
        pb.Click += (_, _) => SelectType("bon");
        pp.Click += (_, _) => SelectType("Proforma");
        pa.Click += (_, _) => SelectType("Avoire");
        AdvShapeButton4.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        };
    }

    private void SelectType(string type)
    {
        SelectedType = type;
        DialogResult = DialogResult.OK;
        Close();
    }
}
