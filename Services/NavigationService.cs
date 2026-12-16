using System.Windows.Forms;

namespace GStockSW4.Services;

/// <summary>
/// Default navigation service connecting Ribbon actions, pages, and secondary forms.
/// </summary>
public sealed class NavigationService : INavigationService
{
    private readonly Dictionary<string, Func<Form>> _formFactories = new(StringComparer.OrdinalIgnoreCase);
    private Action<string>? _switchPage;

    public static NavigationService Instance { get; } = new();

    public IReadOnlyCollection<string> RegisteredFormKeys => _formFactories.Keys;

    public void RegisterPageSwitcher(Action<string> switchPage)
    {
        _switchPage = switchPage;
    }

    public void RegisterFormFactory(string formKey, Func<Form> factory)
    {
        _formFactories[formKey] = factory;
    }

    public void NavigateToPage(string pageKey)
    {
        _switchPage?.Invoke(pageKey);
    }

    public Form? CreateForm(string formKey)
    {
        return _formFactories.TryGetValue(formKey, out var factory) ? factory() : null;
    }

    public DialogResult ShowModalForm(string formKey, Form? owner = null, bool useBackdrop = false)
    {
        using var form = CreateForm(formKey);
        if (form is null)
            return DialogResult.None;

        if (useBackdrop && owner != null && _formFactories.TryGetValue("ModalBackdropForm", out var backdropFactory))
        {
            using var backdrop = backdropFactory();
            backdrop.Bounds = owner.Bounds;
            backdrop.Show(owner);
            var res = form.ShowDialog(backdrop);
            backdrop.Close();
            return res;
        }

        return owner != null ? form.ShowDialog(owner) : form.ShowDialog();
    }
}
