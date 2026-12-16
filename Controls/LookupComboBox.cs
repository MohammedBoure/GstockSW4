using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GStockSW4.Controls;

/// <summary>
/// Styled ComboBox wrapper matching Delphi TMS TLUCombo and VCL TComboBox.
/// </summary>
public class LookupComboBox : ComboBox
{
    public LookupComboBox()
    {
        FlatStyle = FlatStyle.Flat;
        DropDownStyle = ComboBoxStyle.DropDown;
        BackColor = Color.White;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string EmptyText { get; set; } = string.Empty;
}
