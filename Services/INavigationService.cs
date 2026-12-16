using System.Windows.Forms;

namespace GStockSW4.Services;

/// <summary>
/// Abstraction for navigating between main shell pages and opening secondary modal forms.
/// </summary>
public interface INavigationService
{
    void RegisterPageSwitcher(Action<string> switchPage);
    void RegisterFormFactory(string formKey, Func<Form> factory);
    IReadOnlyCollection<string> RegisteredFormKeys { get; }
    void NavigateToPage(string pageKey);
    Form? CreateForm(string formKey);
    DialogResult ShowModalForm(string formKey, Form? owner = null, bool useBackdrop = false);
}
