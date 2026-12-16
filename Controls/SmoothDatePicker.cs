using System.Windows.Forms;

namespace GStockSW4.Controls;

/// <summary>
/// Styled DateTimePicker matching Delphi TMS TAdvSmoothDatePicker and VCL TDateTimePicker.
/// </summary>
public class SmoothDatePicker : DateTimePicker
{
    public SmoothDatePicker()
    {
        Format = DateTimePickerFormat.Short;
    }
}
